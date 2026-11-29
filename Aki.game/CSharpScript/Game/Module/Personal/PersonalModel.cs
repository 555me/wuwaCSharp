using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.LinkedItem;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

namespace CSharpScript.Game.Module.Personal;

[Model(0)]
public class PersonalModel : ModelBase
{
	public PersonalInfoData? UiCachePersonalData;

	private PersonalInfoData? PersonalInfoData;

	private readonly Dictionary<int, PlayerHeadData> PlayerHeadDataMap = new Dictionary<int, PlayerHeadData>();

	private readonly Dictionary<int, int> HeadDataToMainRoleSkinMap = new Dictionary<int, int>();

	private readonly Dictionary<int, PersonalPlayerTitleData> PlayerTitleDataMap = new Dictionary<int, PersonalPlayerTitleData>();

	public List<PersonalPlayerTitleData> CurrentNewUnLockTitleArray = new List<PersonalPlayerTitleData>();

	private static PersonalModel? _Instance;

	public static PersonalModel Instance => _Instance;

	protected override bool OnInit()
	{
		if (PersonalInfoData == null)
		{
			PersonalInfoData = new PersonalInfoData();
		}
		return true;
	}

	public void InitPlayerHeadData(int[] playerHeadIds)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		PlayerHeadDataMap.Clear();
		IReadOnlyList<PlayerHeadRe> allPlayerHeadConfig = PersonalConfig.Instance.GetAllPlayerHeadConfig();
		if (allPlayerHeadConfig == null)
		{
			return;
		}
		foreach (PlayerHeadRe item in allPlayerHeadConfig)
		{
			PlayerHeadData playerHeadData = new PlayerHeadData(item);
			PlayerHeadDataMap[playerHeadData.Id] = playerHeadData;
		}
		InitMainRoleSkinToHeadDataMap();
		UpdatePlayerHeadData(playerHeadIds);
	}

	private void InitMainRoleSkinToHeadDataMap()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		HeadDataToMainRoleSkinMap.Clear();
		foreach (KeyValuePair<int, PlayerHeadData> item in PlayerHeadDataMap)
		{
			PlayerHeadData value = item.Value;
			PlayerHeadRe config = value.Config;
			int roleSkinId = config.RoleSkinId;
			if (roleSkinId > 0)
			{
				RoleSkinData roleSkinData = RoleSkinModel.Instance.GetRoleSkinData(roleSkinId);
				if (roleSkinData != null && RoleModel.Instance.IsMainRole(roleSkinData.GetRoleId()))
				{
					HeadDataToMainRoleSkinMap[value.Id] = roleSkinData.GetRoleId();
				}
			}
		}
	}

	public void UpdatePlayerHeadData(int[] playerHeadIds)
	{
		foreach (int playerHeadId in playerHeadIds)
		{
			UnLockPlayerHeadData(playerHeadId);
		}
	}

	public void UnLockPlayerHeadData(int playerHeadId)
	{
		PlayerHeadData playerHeadData = GetPlayerHeadData(playerHeadId);
		if (playerHeadData != null)
		{
			playerHeadData.Lock = false;
		}
	}

	protected override bool OnClear()
	{
		PersonalInfoData = null;
		NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.PersonalDataItem);
		return true;
	}

	public PersonalInfoData? GetPersonalInfoData()
	{
		return PersonalInfoData;
	}

	public void SetRoleShowList(IReadOnlyList<RoleShowEntry> roleShowEntry)
	{
		PersonalInfoData.RoleShowList = new List<RoleShowEntry>();
		int count = roleShowEntry.Count;
		for (int i = 0; i < count; i++)
		{
			RoleShowEntry val = roleShowEntry[i];
			PersonalInfoData.RoleShowList.Add(new RoleShowEntry(val.RoleId, val.Level));
		}
	}

	public void UpdateRoleShowList(int[] roleIdList)
	{
		PersonalInfoData.RoleShowList = new List<RoleShowEntry>();
		int num = roleIdList.Length;
		for (int i = 0; i < num; i++)
		{
			int num2 = roleIdList[i];
			RoleLevelData roleLevelData = RoleModel.Instance.GetRoleDataById(num2)?.GetLevelData();
			if (roleLevelData != null)
			{
				PersonalInfoData.RoleShowList.Add(new RoleShowEntry(num2, roleLevelData.GetLevel()));
			}
		}
		EventSystem.Instance.Emit(EEventName.OnRoleShowListChange);
	}

	public List<RoleShowEntry> GetRoleShowList()
	{
		return PersonalInfoData.RoleShowList;
	}

	public void SetCardShowList(List<int> cardShowList)
	{
		PersonalInfoData.CardShowList = cardShowList;
	}

	public List<int> GetCardShowList()
	{
		return PersonalInfoData.CardShowList;
	}

	public void SetCurCardId(int cardId)
	{
		PersonalInfoData.CurCardId = cardId;
		EventSystem.Instance.Emit(EEventName.OnCardChange);
	}

	public int GetCurCardId()
	{
		if (PersonalInfoData.CurCardId.HasValue && PersonalInfoData.CurCardId > 0)
		{
			return PersonalInfoData.CurCardId.Value;
		}
		return FriendConfig.Instance.GetDefaultBackgroundCardId();
	}

	public void SetBirthday(int birthday)
	{
		PersonalInfoData.Birthday = birthday;
		EventSystem.Instance.Emit(EEventName.OnBirthChange);
	}

	public void SetBirthdayDisplay(bool display)
	{
		PersonalInfoData.IsBirthdayDisplay = display;
		EventSystem.Instance.Emit(EEventName.OnBirthDisplayChange);
	}

	public void SetName(string name)
	{
		PersonalInfoData.Name = name;
	}

	public void SetPlayerId(int uid)
	{
		PersonalInfoData.PlayerId = uid;
	}

	public void SetModifyNameInfo(long lastModifyNameTime, string modifyName)
	{
		PersonalInfoData.LastModifyNameTime = (int)MathUtils.Instance.LongToBigInt(lastModifyNameTime);
		PersonalInfoData.ModifyName = modifyName;
		EventSystem.Instance.Emit(EEventName.OnModifyNameStateChange);
	}

	public int GetBirthday()
	{
		return PersonalInfoData.Birthday;
	}

	public bool GetBirthdayDisplay()
	{
		return PersonalInfoData.IsBirthdayDisplay;
	}

	public void SetSignature(string sign)
	{
		PersonalInfoData.Signature = sign;
		PlayerInfoModel.Instance.ChangeStringProp(8, sign);
		EventSystem.Instance.Emit(EEventName.OnSignChange);
	}

	public string GetSignature()
	{
		return PersonalInfoData.Signature;
	}

	public void SetHeadPhotoId(int headPhotoId)
	{
		PersonalInfoData.HeadPhotoId = headPhotoId;
		PlayerInfoModel.Instance.ChangeNumberProp(4, headPhotoId);
		EventSystem.Instance.Emit(EEventName.OnHeadIconChange, headPhotoId);
	}

	public int GetHeadPhotoId()
	{
		if (!PersonalInfoData.HeadPhotoId.HasValue)
		{
			int? numberPropById = PlayerInfoModel.Instance.GetNumberPropById(EPlayerInfoNumber.HeadPhoto);
			PersonalInfoData.HeadPhotoId = numberPropById;
		}
		return PersonalInfoData.HeadPhotoId.Value;
	}

	public string? GetThirdUserId()
	{
		return PersonalInfoData.ThirdUserId;
	}

	public void SetCardUnlockList(CardShowEntry[] cardShowEntryList)
	{
		InitCardDataList();
		int num = cardShowEntryList.Length;
		for (int i = 0; i < num; i++)
		{
			CardShowEntry val = cardShowEntryList[i];
			PersonalCardData cardDataById = GetCardDataById(val.CardId);
			if (cardDataById == null)
			{
				Log.Instance.Error((ELogModule)66, (ELogAuthor)59, "初始化卡牌,无效CardId", new ReadOnlySpan<(string, object)>(("cardId", (object)val.CardId)));
			}
			else
			{
				cardDataById.RefreshData(val.IsRead, isUnLock: true);
			}
		}
	}

	private void InitCardDataList()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		PersonalInfoData.CardDataList = new List<PersonalCardData>();
		foreach (BackgroundCard config in ConfigBackgroundCardAll.GetConfigList(true))
		{
			BackgroundCard current = config;
			PersonalInfoData.CardDataList.Add(new PersonalCardData(current.Id, isRead: false, isUnLock: false));
		}
	}

	private PersonalCardData? GetCardDataById(int cardId)
	{
		foreach (PersonalCardData cardData in PersonalInfoData.CardDataList)
		{
			if (cardData.CardId == cardId)
			{
				return cardData;
			}
		}
		return null;
	}

	public void UpdateCardUnlockList(int cardId, bool isRead)
	{
		int count = PersonalInfoData.CardDataList.Count;
		for (int i = 0; i < count; i++)
		{
			PersonalCardData personalCardData = PersonalInfoData.CardDataList[i];
			if (personalCardData.CardId == cardId)
			{
				personalCardData.IsRead = isRead;
				EventSystem.Instance.Emit(EEventName.OnPersonalCardRead, cardId);
				EventSystem.Instance.Emit(EEventName.OnPersonalCardRefreshRedDot);
				break;
			}
		}
	}

	public void AddCardUnlockList(int cardId, bool isRead)
	{
		PersonalCardData cardDataById = GetCardDataById(cardId);
		if (cardDataById == null)
		{
			Log.Instance.Error((ELogModule)66, (ELogAuthor)59, "新解锁卡牌,无效CardId", new ReadOnlySpan<(string, object)>(("cardId", (object)cardId)));
			return;
		}
		cardDataById.RefreshData(isRead, isUnLock: true);
		EventSystem.Instance.Emit(EEventName.OnPersonalCardRefreshRedDot);
	}

	public List<PersonalCardData> GetCardDataList()
	{
		return PersonalInfoData.CardDataList;
	}

	public bool GetPersonalCardRedDotState()
	{
		foreach (PersonalCardData cardData in PersonalInfoData.CardDataList)
		{
			if (cardData.IsUnLock && !cardData.IsRead)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetPersonalTitleRedDotState()
	{
		if (!FunctionModel.Instance.IsOpen(10082))
		{
			return false;
		}
		ServerStorageUtil.OverrideLocalBooleanToServerBoolean(ELocalStoragePlayerKey.PlayerTitleUnlockRedDot, (EClientStorageSystemIdType)76);
		if ((ServerStorageModel.Instance.Get((EClientStorageSystemIdType)76) as ServerStorageBoolean).Get() ?? true)
		{
			return true;
		}
		Dictionary<int, bool> player = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.PlayerTitleRecord);
		if (player != null)
		{
			foreach (KeyValuePair<int, bool> item in player)
			{
				if (item.Value)
				{
					PersonalPlayerTitleData personalPlayerTitleData = (PlayerTitleDataMap.ContainsKey(item.Key) ? PlayerTitleDataMap[item.Key] : null);
					if (personalPlayerTitleData == null || !personalPlayerTitleData.IsExpired())
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public EModifyNameState GetPersonalModifyNameState()
	{
		if (PersonalInfoData.ModifyName != "")
		{
			return EModifyNameState.UnderModification;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		int? intConfig = ConfigCommonParamById.GetIntConfig("NameModifyCd");
		if (serverTime > (double?)(PersonalInfoData.LastModifyNameTime + intConfig))
		{
			return EModifyNameState.CanBeModified;
		}
		return EModifyNameState.UnModifiable;
	}

	public void SetLevel(int level)
	{
		PersonalInfoData.Level = level;
	}

	public void SetWorldLevel(int worldLevel)
	{
		PersonalInfoData.WorldLevel = worldLevel;
	}

	public bool CheckCanShowPersonalTip()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("IndividualizationReddotConditionGroup");
		if (!LevelGeneralController.Instance.CheckCondition(intConfig.ToString(), null, true))
		{
			return false;
		}
		ServerStorageUtil.OverrideLocalBooleanToServerBoolean(ELocalStoragePlayerKey.ShowPersonalTip, (EClientStorageSystemIdType)73);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)73) as ServerStorageBoolean).Get() ?? true;
	}

	public void SetPersonalTipState(bool state)
	{
		if (CheckCanShowPersonalTip() != state)
		{
			(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)73) as ServerStorageBoolean).Set(state);
			EventSystem.Instance.Emit(EEventName.OnPersonalTipStateSet);
		}
	}

	public PlayerHeadData? GetPlayerHeadData(int playerHeadId, bool needLog = true)
	{
		PlayerHeadDataMap.TryGetValue(playerHeadId, out PlayerHeadData value);
		if ((value == null) & needLog)
		{
			Log.Instance.Error((ELogModule)66, (ELogAuthor)59, "获取玩家头像数据失败", new ReadOnlySpan<(string, object)>(("playerHeadId", (object)playerHeadId)));
		}
		return value;
	}

	public List<PlayerHeadData> GetPlayerShowHeadDataList()
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		List<PlayerHeadData> list = new List<PlayerHeadData>();
		int? curSelectMainRoleId = RoleModel.Instance.GetCurSelectMainRoleId();
		int sex = GetSex();
		foreach (KeyValuePair<int, PlayerHeadData> item in PlayerHeadDataMap)
		{
			PlayerHeadData value = item.Value;
			if (!LinkedItemConfig.Instance.ShouldHide(value.Id, !value.Lock) && (!HeadDataToMainRoleSkinMap.TryGetValue(value.Id, out var value2) || (curSelectMainRoleId.HasValue && curSelectMainRoleId.Value == value2)))
			{
				PlayerHeadRe config = value.Config;
				int gender = config.Gender;
				if (gender == -1 || gender == sex)
				{
					list.Add(value);
				}
			}
		}
		list.Sort(SortPlayerHeadList);
		return list;
	}

	private int SortPlayerHeadList(PlayerHeadData playerHeadA, PlayerHeadData playerHeadB)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		int num = (playerHeadA.Lock ? 1 : 0);
		int num2 = (playerHeadB.Lock ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		PlayerHeadRe config = playerHeadB.Config;
		int sortIndex = config.SortIndex;
		config = playerHeadA.Config;
		if (sortIndex != config.SortIndex)
		{
			config = playerHeadB.Config;
			int sortIndex2 = config.SortIndex;
			config = playerHeadA.Config;
			return sortIndex2 - config.SortIndex;
		}
		config = playerHeadB.Config;
		int id = config.Id;
		config = playerHeadA.Config;
		return id - config.Id;
	}

	public int GetUnlockHeadNum()
	{
		int num = 0;
		foreach (PlayerHeadData playerShowHeadData in GetPlayerShowHeadDataList())
		{
			if (!playerShowHeadData.Lock)
			{
				num++;
			}
		}
		return num;
	}

	public void SetSex(int sex)
	{
		PersonalInfoData.Sex = sex;
	}

	public int GetSex()
	{
		return PersonalInfoData.Sex;
	}

	public void InitPlayerTitleData(PlayerTitleInfo[] playerTitleInfoList, PlayerTitleLimitInfo[] playerTitleLimitInfoList = null)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		PlayerTitleDataMap.Clear();
		foreach (PlayerTitleInfo val in playerTitleInfoList)
		{
			PersonalPlayerTitleData personalPlayerTitleData = new PersonalPlayerTitleData(val.PlayerTitleId, val.IsUnlock);
			if (val.ConditionTask != null)
			{
				if ((int)val.ConditionTask.Status == 1)
				{
					personalPlayerTitleData.SetUnLockProgress(val.ConditionTask.Target, val.ConditionTask.Target);
				}
				else
				{
					personalPlayerTitleData.SetUnLockProgress(val.ConditionTask.Current, val.ConditionTask.Target);
				}
			}
			if (val.ExtraInfo != 0)
			{
				personalPlayerTitleData.SetStarLevel(val.ExtraInfo);
			}
			if (val.UnlockTime != 0L)
			{
				long num = MathUtils.Instance.LongToNumber(val.UnlockTime);
				personalPlayerTitleData.SetUnlockTime(num);
			}
			PlayerTitleDataMap[val.PlayerTitleId] = personalPlayerTitleData;
		}
		if (playerTitleLimitInfoList != null)
		{
			foreach (PlayerTitleLimitInfo val2 in playerTitleLimitInfoList)
			{
				if (PlayerTitleDataMap.ContainsKey(val2.PlayerTitleId))
				{
					PersonalPlayerTitleData personalPlayerTitleData2 = PlayerTitleDataMap[val2.PlayerTitleId];
					if (val2.BeginTime != 0L && val2.EndTime != 0L)
					{
						double startTime = MathUtils.Instance.LongToNumber(val2.BeginTime);
						double endTime = MathUtils.Instance.LongToNumber(val2.EndTime);
						personalPlayerTitleData2.SetTimeLimit(startTime, endTime);
					}
				}
			}
		}
		PersonalInfoData.PlayerTitleDataList = new List<PersonalPlayerTitleData>(PlayerTitleDataMap.Values);
		EventSystem.Instance.Emit(EEventName.OnPlayerTitleRefreshRedDot);
	}

	public void SetDressedPlayerTitle(int playerTitleId, int? starLevel = null)
	{
		PersonalInfoData.CurPlayerTitleId = playerTitleId;
		PersonalInfoData.CurPlayerTitleLevel = starLevel;
		PlayerTitleDataMap.TryGetValue(playerTitleId, out PersonalPlayerTitleData value);
		if (value != null && starLevel.HasValue)
		{
			value.StarLevel = starLevel;
		}
		if (playerTitleId > 0 && value != null && value.IsExpired())
		{
			PersonalInfoData.CurPlayerTitleId = 0;
			PersonalInfoData.CurPlayerTitleLevel = 0;
			PlayerInfoModel.Instance.ChangeNumberProp(15, 0);
		}
		else
		{
			PlayerInfoModel.Instance.ChangeNumberProp(15, playerTitleId);
		}
		EventSystem.Instance.Emit(EEventName.OnPlayerTitleChange);
	}

	public void UpdateUnDressedPlayerTitleList(PlayerTitleInfo[] playerTitleInfoList)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		foreach (PlayerTitleInfo val in playerTitleInfoList)
		{
			PlayerTitleDataMap.TryGetValue(val.PlayerTitleId, out PersonalPlayerTitleData value);
			if (value == null)
			{
				break;
			}
			if (val.ExtraInfo != 0)
			{
				value.SetStarLevel(val.ExtraInfo);
			}
			if (val.ConditionTask != null)
			{
				if ((int)val.ConditionTask.Status == 1)
				{
					value.SetUnLockProgress(val.ConditionTask.Target, val.ConditionTask.Target);
				}
				else
				{
					value.SetUnLockProgress(val.ConditionTask.Current, val.ConditionTask.Target);
				}
			}
			if (val.IsUnlock != value.IsUnLock)
			{
				CurrentNewUnLockTitleArray.Add(value);
				long num = MathUtils.Instance.LongToNumber(val.UnlockTime);
				value.UnLock(num);
				Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.PlayerTitleRecord) ?? new Dictionary<int, bool>();
				dictionary[val.PlayerTitleId] = true;
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.PlayerTitleRecord, dictionary);
				EventSystem.Instance.Emit(EEventName.OnPlayerTitleRefreshRedDot);
				EventSystem.Instance.Emit(EEventName.OnPlayerTitleUnlock);
			}
		}
	}

	public PersonalPlayerTitleData? GetDressedPlayerTitleData()
	{
		int key = 0;
		if (PersonalInfoData.CurPlayerTitleId.HasValue && PersonalInfoData.CurPlayerTitleId > 0)
		{
			key = PersonalInfoData.CurPlayerTitleId.Value;
		}
		PlayerTitleDataMap.TryGetValue(key, out PersonalPlayerTitleData value);
		return value;
	}

	public int GetDressedPlayerTitleId()
	{
		if (PersonalInfoData.CurPlayerTitleId.HasValue && PersonalInfoData.CurPlayerTitleId > 0)
		{
			PlayerTitleDataMap.TryGetValue(PersonalInfoData.CurPlayerTitleId.Value, out PersonalPlayerTitleData value);
			if (value != null && value.IsExpired())
			{
				return 0;
			}
			return PersonalInfoData.CurPlayerTitleId.Value;
		}
		return 0;
	}

	public int GetDressedPlayerTitleLevel()
	{
		if (PersonalInfoData.CurPlayerTitleLevel.HasValue && PersonalInfoData.CurPlayerTitleLevel > 0)
		{
			return PersonalInfoData.CurPlayerTitleLevel.Value;
		}
		return 0;
	}

	public PersonalPlayerTitleData? GetPlayerTitleData(int playerTitleId)
	{
		PlayerTitleDataMap.TryGetValue(playerTitleId, out PersonalPlayerTitleData value);
		return value;
	}

	public int GetPlayerTitleStarLevel(int playerTitleId)
	{
		PlayerTitleDataMap.TryGetValue(playerTitleId, out PersonalPlayerTitleData value);
		if (value == null)
		{
			Log.Instance.Error((ELogModule)66, (ELogAuthor)72, "称号id无效", new ReadOnlySpan<(string, object)>(("playerTitleId", (object)playerTitleId)));
			return 0;
		}
		return value.StarLevel.GetValueOrDefault();
	}

	public List<PersonalPlayerTitleData> GetPlayerTitleList()
	{
		List<PersonalPlayerTitleData> list = new List<PersonalPlayerTitleData>();
		foreach (PersonalPlayerTitleData value2 in PlayerTitleDataMap.Values)
		{
			if (!value2.IsExpired())
			{
				list.Add(value2);
			}
		}
		list.Sort((PersonalPlayerTitleData playerTitleDataA, PersonalPlayerTitleData playerTitleDataB) =>
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			bool flag = playerTitleDataA.IsEffective();
			bool flag2 = playerTitleDataB.IsEffective();
			if (flag != flag2)
			{
				return (flag2 ? 1 : 0) - (flag ? 1 : 0);
			}
			Nullable config = ConfigPlayerTitleById.GetConfig(playerTitleDataA.PlayerTitleId, true);
			Nullable config2 = ConfigPlayerTitleById.GetConfig(playerTitleDataB.PlayerTitleId, true);
			if (!config.HasValue || !config2.HasValue)
			{
				return 0;
			}
			if (config.HasValue && config2.HasValue)
			{
				PlayerTitle value = config.Value;
				int sortIndex = value.SortIndex;
				value = config2.Value;
				if (sortIndex != value.SortIndex)
				{
					value = config2.Value;
					int sortIndex2 = value.SortIndex;
					value = config.Value;
					return sortIndex2 - value.SortIndex;
				}
			}
			return playerTitleDataB.PlayerTitleId - playerTitleDataA.PlayerTitleId;
		});
		return list;
	}

	public int GetUnlockTitleDataCount()
	{
		int num = 0;
		foreach (PersonalPlayerTitleData playerTitle in GetPlayerTitleList())
		{
			if (playerTitle.IsEffective())
			{
				num++;
			}
		}
		return num;
	}

	public string GetPlayerTitleInfoString(int playerTitleId, int playerTitleStarLevel, bool isNeedLineBreaks = false)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPlayerTitleById.GetConfig(playerTitleId, true);
		string text = null;
		object value;
		PlayerTitle val;
		if (!config.HasValue)
		{
			value = null;
		}
		else
		{
			val = config.GetValueOrDefault();
			value = val.ActvityName;
		}
		if (!string.IsNullOrEmpty((string?)value))
		{
			val = config.Value;
			text = ConfigMultiTextLang.GetLocalTextNew(val.ActvityName, (string)null);
		}
		string text2 = null;
		object value2;
		if (!config.HasValue)
		{
			value2 = null;
		}
		else
		{
			val = config.GetValueOrDefault();
			value2 = val.SeasonName;
		}
		if (!string.IsNullOrEmpty((string?)value2))
		{
			val = config.Value;
			text2 = ConfigMultiTextLang.GetLocalTextNew(val.SeasonName, (string)null);
		}
		val = config.Value;
		string text3 = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(val.HonorDescription, (string)null), new string[1] { playerTitleStarLevel.ToString() });
		if (string.IsNullOrEmpty(text) && string.IsNullOrEmpty(text2))
		{
			return text3;
		}
		string text4 = (isNeedLineBreaks ? "\n" : "");
		string text5 = "";
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
		{
			return $"{text}·{text2}——{text4}{text3}";
		}
		return ((!string.IsNullOrEmpty(text)) ? text : text2) + "——" + text4 + text3;
	}

	public static PersonalModel GetOrCreateInstance()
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
		_Instance = new PersonalModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PersonalModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
