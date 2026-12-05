using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using Google.Protobuf.Collections;

[Model(0)]
public class MailModel : ModelBase
{
	private const int ID_SHOW_LENGTH = 3;

	private Dictionary<string, MailData> MailMap = new Dictionary<string, MailData>();

	private List<MailData> MailList = new List<MailData>();

	private string CurrentSelectMailId = "";

	private HashSet<string> UnFinishedMailSet = new HashSet<string>();

	private Dictionary<string, int> DayToSpecialMailCount = new Dictionary<string, int>();

	public double LastTimeShowNewMailTipsTime;

	private int? MailCapacity;

	private List<MailAttachmentData> LastPickedAttachments = new List<MailAttachmentData>();

	private static MailModel? _Instance;

	public static MailModel Instance => _Instance;

	public int GetFavoriteMailCount()
	{
		int num = 0;
		foreach (MailData value in MailMap.Values)
		{
			if (value.IsFavorite)
			{
				num++;
			}
		}
		return num;
	}

	public int GetFavoriteMailCapacity()
	{
		return MailConfig.Instance.GetFavoriteMailSize().GetValueOrDefault();
	}

	public bool IsFavoriteMailFull()
	{
		return GetFavoriteMailCount() >= GetFavoriteMailCapacity();
	}

	public bool IsFavoriteMailSpaceNearFull()
	{
		int favoriteMailCapacity = GetFavoriteMailCapacity();
		int mailSpaceWarningThresholdRate = MailConfig.Instance.GetMailSpaceWarningThresholdRate();
		int num = (int)Math.Floor((double)(favoriteMailCapacity * mailSpaceWarningThresholdRate) / 100.0);
		return GetFavoriteMailCount() >= num;
	}

	public bool IsMailFavorite(string mailId)
	{
		return GetMailInstanceById(mailId)?.IsFavorite ?? false;
	}

	public int GetMailSpaceWarningThreshold()
	{
		return MailConfig.Instance.GetMailSpaceWarningThreshold();
	}

	public bool IsMailSpaceNearFull()
	{
		return GetMailListLength() >= GetMailSpaceWarningThreshold();
	}

	public bool CanRequestMailFavorite(string mailId, bool isFavorite)
	{
		if (GetMailInstanceById(mailId) == null)
		{
			return false;
		}
		if (isFavorite)
		{
			if (IsMailFavorite(mailId))
			{
				return false;
			}
			if (IsFavoriteMailFull())
			{
				return false;
			}
		}
		else if (!IsMailFavorite(mailId))
		{
			return false;
		}
		return true;
	}

	public void ApplyMailFavoriteResponse(string mailId, bool isFavorite, int state, long expiryTime)
	{
		MailData mailInstanceById = GetMailInstanceById(mailId);
		if (mailInstanceById != null)
		{
			if (isFavorite && mailInstanceById.IsIntervalMail)
			{
				mailInstanceById.IntervalExpiryTime = mailInstanceById.ExpiryTime;
			}
			mailInstanceById.ExpiryTime = expiryTime;
			SetMailStatusByStatusCode(state, mailInstanceById);
			EventSystem.Instance.Emit(EEventName.MailFavoriteChanged, mailId, isFavorite);
		}
	}

	private void UpdateUnFinishedMailCountByMail(MailData mail)
	{
		if (!mail.GetWasScanned() || mail.GetAttachmentStatus() == EMailAttachment.AttachmentRemained)
		{
			if (UnFinishedMailSet.Contains(mail.Id))
			{
				EventSystem.Instance.Emit(EEventName.SwitchUnfinishedFlag);
				return;
			}
			UnFinishedMailSet.Add(mail.Id);
		}
		else
		{
			if (!UnFinishedMailSet.Contains(mail.Id))
			{
				EventSystem.Instance.Emit(EEventName.SwitchUnfinishedFlag);
				return;
			}
			UnFinishedMailSet.Remove(mail.Id);
		}
		EventSystem.Instance.Emit(EEventName.SwitchUnfinishedFlag);
	}

	public bool GetRedDotCouldLightOn()
	{
		if (UnFinishedMailSet.Count > 0)
		{
			return CheckOpenCondition();
		}
		return false;
	}

	public bool UnScannedRedPoint()
	{
		if (!CheckOpenCondition())
		{
			return false;
		}
		bool result = false;
		if (MailMap.Count > 0)
		{
			foreach (MailData value in MailMap.Values)
			{
				if (!value.GetWasScanned())
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public bool GetRedDotImportant()
	{
		if (!CheckOpenCondition())
		{
			return false;
		}
		bool result = false;
		if (UnFinishedMailSet.Count > 0)
		{
			foreach (string item in UnFinishedMailSet)
			{
				if (GetMailInstanceById(item).GetMailLevel() == 2)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public List<TItem> GetLastPickedAttachments()
	{
		List<TItem> list = new List<TItem>();
		foreach (MailAttachmentData lastPickedAttachment in LastPickedAttachments)
		{
			InventoryDefine.IGetItemData itemData = new InventoryDefine.GetItemData(lastPickedAttachment.GetItemId(), 0);
			TItem item = new TItem(itemData, lastPickedAttachment.GetCount());
			list.Add(item);
		}
		return list;
	}

	public void SetLastPickedAttachments(Dictionary<string, int> successIdMap, EMailAttachmentPickType pickType)
	{
		ClearLastPickedAttachments();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (string key in successIdMap.Keys)
		{
			MailData mailInstanceById = GetMailInstanceById(key);
			PbMailAttachment[] attachmentInfo = mailInstanceById.GetAttachmentInfo();
			foreach (PbMailAttachment val in attachmentInfo)
			{
				int? num = (dictionary.ContainsKey(val.Id) ? new int?(dictionary[val.Id]) : ((int?)null));
				int value = val.Count + num.GetValueOrDefault();
				dictionary[val.Id] = value;
			}
			Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件数据：领取邮件奖励", new ReadOnlySpan<(string, object)>(("key", (object)key)));
			SetMailStatusByStatusCode(successIdMap[key], mailInstanceById);
		}
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			LastPickedAttachments.Add(new MailAttachmentData(item.Key, item.Value, picked: true));
		}
		EventSystem.Instance.Emit(EEventName.PickingAttachment, pickType);
	}

	public void ClearLastPickedAttachments()
	{
		LastPickedAttachments.Clear();
	}

	public string GetCurrentSelectMailId()
	{
		return CurrentSelectMailId;
	}

	public void SetCurrentSelectMailId(string newMailId)
	{
		CurrentSelectMailId = newMailId;
	}

	public void OpenWebBrowser(string url)
	{
		if (!string.IsNullOrEmpty(url))
		{
			KuroSdkController.Instance.OpenExternalUrl(url);
		}
	}

	private int MailSort(MailData mailDataA, MailData mailDataB)
	{
		if (mailDataA.GetWasScanned() != mailDataB.GetWasScanned())
		{
			if (!mailDataA.GetWasScanned())
			{
				return -1;
			}
			return 1;
		}
		if (mailDataA.GetAttachmentStatus() != mailDataB.GetAttachmentStatus())
		{
			if (mailDataA.GetAttachmentStatus() >= mailDataB.GetAttachmentStatus())
			{
				return -1;
			}
			return 1;
		}
		if (mailDataA.GetMailLevel() != mailDataB.GetMailLevel())
		{
			if (mailDataA.GetMailLevel() >= mailDataB.GetMailLevel())
			{
				return -1;
			}
			return 1;
		}
		if (mailDataA.GetReceiveTime() != mailDataB.GetReceiveTime())
		{
			if (mailDataA.GetReceiveTime() >= mailDataB.GetReceiveTime())
			{
				return -1;
			}
			return 1;
		}
		return 1;
	}

	public void ReloadMailList()
	{
		MailList.Clear();
		foreach (MailData value in MailMap.Values)
		{
			MailList.Add(value);
		}
		List<MailData> list = new List<MailData>(MailList);
		NoLinq.SortStable<MailData>(list, (Comparison<MailData>)MailSort);
		MailList.Clear();
		MailList.AddRange(list);
	}

	public List<MailData> GetMailList()
	{
		return MailList;
	}

	private void SetValueOfMailList(MailData mail)
	{
		MailMap[mail.Id] = mail;
	}

	public void DeleteMail(string mailId)
	{
		if (GetMailInstanceById(mailId) != null)
		{
			if (UnFinishedMailSet.Contains(mailId))
			{
				UnFinishedMailSet.Remove(mailId);
				EventSystem.Instance.Emit(EEventName.SwitchUnfinishedFlag);
			}
			MailMap.Remove(mailId);
			ReloadMailList();
		}
	}

	public int GetMailListLength()
	{
		return MailMap.Count;
	}

	public MailData GetMailInstanceById(string id)
	{
		MailMap.TryGetValue(id, out MailData value);
		return value;
	}

	public void AddMail(PbMailInfo mailInfo, bool reloadList = true)
	{
		if (MailMap.Count >= GetMailCapacity())
		{
			Log.Instance.Error((ELogModule)56, (ELogAuthor)28, "后端新增邮件时超出容量！", default(ReadOnlySpan<(string, object)>));
		}
		MakeMailInstance(mailInfo);
		if (reloadList)
		{
			ReloadMailList();
		}
	}

	public void OnMailInfoSynced(MailInfosNotify response)
	{
		foreach (PbMailInfo mailInfo in response.MailInfos)
		{
			if (Instance.GetMailListLength() >= Instance.GetMailCapacity())
			{
				Log.Instance.Error((ELogModule)56, (ELogAuthor)28, "[MailError]MailBox is fulfilled", default(ReadOnlySpan<(string, object)>));
			}
			PbMailInfo val = PbMailInfo.Create();
			val.MergeFrom(mailInfo);
			AddMail(val, reloadList: false);
		}
		ReloadMailList();
	}

	public int GetMailCapacity()
	{
		if (MailCapacity.HasValue)
		{
			return MailCapacity.Value;
		}
		int? mailSize = MailConfig.Instance.GetMailSize();
		if (mailSize > 0)
		{
			MailCapacity = mailSize;
			return MailCapacity.Value;
		}
		return 0;
	}

	private string GenerateOverLimitMailIdSuffix(long timeStamp)
	{
		DateTime localDateTime = DateTimeOffset.FromUnixTimeMilliseconds(timeStamp * TimeUtil.Instance.InverseMillisecond).LocalDateTime;
		string text = TimeUtil.Instance.DateFormat4(localDateTime);
		int num = 1;
		if (DayToSpecialMailCount.ContainsKey(text))
		{
			num = DayToSpecialMailCount[text];
			num++;
		}
		DayToSpecialMailCount[text] = num;
		string text2 = FormatIdStringByLength(num, 3);
		return " " + text + " " + text2;
	}

	private string FormatIdStringByLength(int id, int length)
	{
		return (new string('0', length) + (double)id % Math.Pow(10.0, length)).Substring(Math.Max(0, (new string('0', length) + (double)id % Math.Pow(10.0, length)).Length - length));
	}

	private void MakeMailInstance(PbMailInfo mailInformation)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected I4, but got Unknown
		Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件数据：创建邮件 ", new ReadOnlySpan<(string, object)>(("mailInformation.Id", (object)mailInformation.Id)));
		int state = mailInformation.State;
		MailData mailData = new MailData();
		ObjectUtils.CopyValue((object)mailInformation, (object)mailData);
		mailData.Id = mailInformation.Id;
		mailData.ConfigId = mailInformation.ConfigId;
		long receivedTime = mailInformation.ReceivedTime;
		mailData.Time = (int)(receivedTime & 0xFFFFFFFFu);
		mailData.Level = (int)mailInformation.Level;
		mailData.Title = mailInformation.Title;
		mailData.SetText(mailInformation.Content);
		MailConfig.Instance.ApplyTemplateJumpId(mailData);
		mailData.Sender = mailInformation.Sender;
		mailData.ExpiryTime = MathUtils.Instance.LongToBigInt(mailInformation.ExpiryTime);
		mailData.IsIntervalMail = mailInformation.IsIntervalMail;
		RepeatedField<PbMailAttachment> attachments = mailInformation.Attachments;
		PbMailAttachment[] array = new PbMailAttachment[attachments.Count];
		attachments.CopyTo(array, 0);
		mailData.AttachmentInfos = array;
		mailData.ReadTime = MathUtils.Instance.LongToNumber(mailInformation.ReadTime);
		AddSpecialMail(mailData);
		SetValueOfMailList(mailData);
		SetMailStatusByStatusCode(state, mailData);
		if (mailData.IsIntervalMail && !mailData.IsFavorite)
		{
			mailData.IntervalExpiryTime = mailData.ExpiryTime;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("newMail.Id", mailData.Id);
		buffer[1] = ("title", mailData.Title);
		instance.Info((ELogModule)56, (ELogAuthor)28, "邮件数据：创建邮件成功： ", (ReadOnlySpan<(string, object)>)buffer);
	}

	public bool IfNeedShowNewMail()
	{
		Dictionary<string, bool> dictionary = LocalStorage.GetPlayer<Dictionary<string, bool>>(ELocalStoragePlayerKey.HasShowNewMailTipsMap) ?? new Dictionary<string, bool>();
		foreach (KeyValuePair<string, MailData> item in MailMap)
		{
			if (item.Value.GetIfShowNewMail() && !(dictionary.TryGetValue(item.Key, out var value) & value))
			{
				return true;
			}
		}
		return false;
	}

	public void SaveShowNewMailMap()
	{
		Dictionary<string, bool> dictionary = LocalStorage.GetPlayer<Dictionary<string, bool>>(ELocalStoragePlayerKey.HasShowNewMailTipsMap) ?? new Dictionary<string, bool>();
		foreach (KeyValuePair<string, MailData> item in MailMap)
		{
			dictionary[item.Key] = true;
		}
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.HasShowNewMailTipsMap, dictionary);
	}

	public void RefreshLocalNewMailMap()
	{
		Dictionary<string, bool> dictionary = LocalStorage.GetPlayer<Dictionary<string, bool>>(ELocalStoragePlayerKey.HasShowNewMailTipsMap) ?? new Dictionary<string, bool>();
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, bool> item in dictionary)
		{
			if (!MailMap.ContainsKey(item.Key))
			{
				list.Add(item.Key);
			}
		}
		foreach (string item2 in list)
		{
			dictionary.Remove(item2);
		}
		foreach (KeyValuePair<string, MailData> item3 in MailMap)
		{
			if (item3.Value.GetIfShowNewMail() && !(dictionary.TryGetValue(item3.Key, out var value) & value))
			{
				dictionary[item3.Key] = false;
			}
		}
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.HasShowNewMailTipsMap, dictionary);
	}

	private void AddSpecialMail(MailData mailData)
	{
		EMailConfigType configId = (EMailConfigType)mailData.ConfigId;
		if (configId == EMailConfigType.BackpackOverLimitMail || configId == EMailConfigType.BackpackOverLimitWithCurrencyMail)
		{
			string text = GenerateOverLimitMailIdSuffix(mailData.Time);
			mailData.Title += text;
		}
	}

	public void SetMailStatusByStatusCode(int state, MailData mailInstance)
	{
		bool flag = (state & 1) != 0;
		bool flag2 = (state & 2) != 0;
		bool favorite = (state & 4) != 0;
		EMailAttachment eMailAttachment = EMailAttachment.NoneAttachment;
		if (mailInstance.AttachmentInfos.Length == 0)
		{
			eMailAttachment = EMailAttachment.NoneAttachment;
		}
		else if (mailInstance.AttachmentInfos.Length != 0)
		{
			eMailAttachment = (flag2 ? EMailAttachment.AttachmentPicked : EMailAttachment.AttachmentRemained);
		}
		mailInstance.SetWasScanned(flag ? 1 : 0);
		mailInstance.SetAttachmentStatus(eMailAttachment);
		mailInstance.SetFavorite(favorite);
		UpdateUnFinishedMailCountByMail(mailInstance);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("SetMailStatusByStatusCode:", eMailAttachment);
		buffer[1] = ("id:", mailInstance.Id);
		buffer[2] = ("scanned:", flag);
		buffer[3] = ("taken:", flag2);
		buffer[4] = ("this.UnFinishedMailSet.length", UnFinishedMailSet?.Count);
		instance.Info((ELogModule)56, (ELogAuthor)28, "邮件数据：邮件状态改变", (ReadOnlySpan<(string, object)>)buffer);
	}

	public bool CheckOpenCondition()
	{
		return FunctionModel.Instance.IsOpen(10020);
	}

	public MailFilter GetMailFilterConfigData(EMailFilter type)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return MailConfig.Instance.GetMailFilterConfigById((int)type);
	}

	public List<MailData> GetImportantMails(List<MailData> totalSortedMails = null)
	{
		List<MailData> list = totalSortedMails ?? GetMailList();
		List<MailData> list2 = new List<MailData>();
		for (int i = 0; i < list.Count; i++)
		{
			MailData mailData = list[i];
			if (mailData.GetMailLevel() == 2)
			{
				list2.Add(mailData);
			}
		}
		return list2;
	}

	public List<MailData> GetUnScanMails(List<MailData> totalSortedMails = null)
	{
		List<MailData> list = totalSortedMails ?? GetMailList();
		List<MailData> list2 = new List<MailData>();
		for (int i = 0; i < list.Count; i++)
		{
			MailData mailData = list[i];
			if (!mailData.GetWasScanned())
			{
				list2.Add(mailData);
			}
		}
		return list2;
	}

	public List<MailData> GetFavoriteMails(List<MailData> totalSortedMails = null)
	{
		List<MailData> list = totalSortedMails ?? GetMailList();
		List<MailData> list2 = new List<MailData>();
		for (int i = 0; i < list.Count; i++)
		{
			MailData mailData = list[i];
			if (mailData.IsFavorite)
			{
				list2.Add(mailData);
			}
		}
		return list2;
	}

	public static MailModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new MailModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MailModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
