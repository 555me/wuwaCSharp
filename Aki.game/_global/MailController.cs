using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Functional;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Ui;
using Google.Protobuf;

[Controller(0)]
public class MailController : UiControllerBase
{
	private static MailController? _Instance;

	public static MailController Instance => _Instance;

	public static void ShowMailFloatTipsByTextKey(string textKey)
	{
		string multiTextByKey = TextConfig.Instance.GetMultiTextByKey(textKey, "");
		if (!StringUtils.IsEmpty(multiTextByKey))
		{
			ScrollingTipsController.Instance.ShowTipsByText(multiTextByKey);
		}
	}

	public static bool CanOpenView(EUiViewName viewName, object param)
	{
		return FunctionModel.Instance.IsOpen(10020);
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.MailBoxView, CanOpenView, "MailController.CanOpenView");
	}

	protected override void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.Formation2DView, CanOpenView);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)20632, (Action<IMessage, CallbackStatus>)OnMailInfosNotify);
		Net.Instance.Register((ENotifyMessageId)29079, (Action<IMessage, CallbackStatus>)OnMailDeleteNotify);
		Net.Instance.Register((ENotifyMessageId)21273, (Action<IMessage, CallbackStatus>)OnMailAddNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)20632);
		Net.Instance.UnRegister((ENotifyMessageId)29079);
		Net.Instance.UnRegister((ENotifyMessageId)21273);
	}

	private static void OnMailInfosNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MailInfosNotify val = (MailInfosNotify)msg;
		Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件控制器：OnMailInfosNotify [Mail]6100 Mails response, length: ", new ReadOnlySpan<(string, object)>(("response.MailInfos.length", (object)val.MailInfos.Count)));
		foreach (PbMailInfo mailInfo in val.MailInfos)
		{
			if (MailModel.Instance.GetMailListLength() >= MailModel.Instance.GetMailCapacity())
			{
				Log.Instance.Error((ELogModule)56, (ELogAuthor)28, "[MailError]MailBox is fulfilled", default(ReadOnlySpan<(string, object)>));
			}
			MailModel.Instance.AddMail(mailInfo, reloadList: false);
		}
		MailModel.Instance.ReloadMailList();
		MailModel.Instance.RefreshLocalNewMailMap();
		TryShowNewMailTips();
	}

	private static void OnMailDeleteNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		MailDeleteNotify val = (MailDeleteNotify)msg;
		string id = val.Id;
		MailModel.Instance.DeleteMail(id);
		Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件控制器：OnMailDeleteNotify A mail was deleted, id: ", new ReadOnlySpan<(string, object)>(("deletingMailId", (object)id)));
		if (UiManager.Instance.IsViewShow(EUiViewName.MailContentView))
		{
			UiManager.Instance.CloseView(EUiViewName.MailContentView);
		}
		if ((int)val.Reason == 3)
		{
			GenericPromptController.Instance.ShowPromptByCode("MailRecall");
		}
		else
		{
			GenericPromptController.Instance.ShowPromptByCode("MailDelete");
		}
		MailModel.Instance.RefreshLocalNewMailMap();
		EventSystem.Instance.Emit(EEventName.DeletingMailPassively);
	}

	private static void OnMailAddNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected I4, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Invalid comparison between Unknown and I4
		MailAddNotify val = (MailAddNotify)msg;
		if (val.NewMail == null)
		{
			return;
		}
		if (MailModel.Instance.GetMailListLength() >= MailModel.Instance.GetMailCapacity())
		{
			Log.Instance.Error((ELogModule)56, (ELogAuthor)28, "邮件控制器：MailBox is fulfilled!", default(ReadOnlySpan<(string, object)>));
		}
		PbMailInfo newMail = val.NewMail;
		if (MailModel.Instance.GetMailInstanceById(newMail.Id) != null)
		{
			Log.Instance.Error((ELogModule)56, (ELogAuthor)28, "邮件控制器：This mail exist! id: ", new ReadOnlySpan<(string, object)>(("newMailInfo.Id", (object)newMail.Id)));
			return;
		}
		Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件控制器：OnMailAddNotify New mail added, id: ", new ReadOnlySpan<(string, object)>(("newMailInfo.Id", (object)newMail.Id)));
		MailModel.Instance.AddMail(newMail);
		MailModel.Instance.GetMailInstanceById(newMail.Id)?.SetAddReason((int)val.Reason);
		MailModel.Instance.RefreshLocalNewMailMap();
		if ((int)val.Reason == 1)
		{
			TryShowNewMailTips("BagOverLimit");
		}
		else
		{
			TryShowNewMailTips();
		}
		EventSystem.Instance.Emit(EEventName.AddingNewMail);
	}

	private static void OnWorldDoneAndCloseLoading()
	{
		TryShowNewMailTips();
	}

	private static void TryShowNewMailTips(string promptId = "NewMail")
	{
		if (GameModeModel.Instance.WorldDoneAndLoadingClosed)
		{
			bool flag = Time.Instance.NowSeconds - MailModel.Instance.LastTimeShowNewMailTipsTime > (double?)CommonConfig.Instance.GetNewMailGap();
			if (flag && MailModel.Instance.IfNeedShowNewMail())
			{
				GenericPromptController.Instance.ShowPromptByCode(promptId);
				MailModel.Instance.SaveShowNewMailMap();
				MailModel.Instance.LastTimeShowNewMailTipsTime = Time.Instance.NowSeconds;
			}
			else if (!flag && MailModel.Instance.IfNeedShowNewMail())
			{
				MailModel.Instance.SaveShowNewMailMap();
			}
		}
	}

	public static void SelectedMail(MailData selectedMail)
	{
		if (selectedMail != null)
		{
			if (selectedMail.GetWasScanned())
			{
				EventSystem.Instance.Emit(EEventName.SelectedMail, selectedMail.Id, selectedMail.ConfigId);
				EventSystem.Instance.Emit(EEventName.SwitchUnfinishedFlag);
			}
			else
			{
				RequestReadMail(selectedMail.Id, selectedMail.ConfigId);
			}
		}
	}

	public static void RequestReadMail(string mailId, int configId)
	{
		MailReadRequest val = MailReadRequest.Create();
		val.Id = mailId;
		Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件控制器：RequestReadMail 未阅读邮件，申请阅读", new ReadOnlySpan<(string, object)>(("mailId", (object)mailId)));
		Net.Instance.Call((ERequestMessageId)20227, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			OnReadMailResponse((MailReadResponse)msg, configId);
		}), 0);
	}

	private static void OnReadMailResponse(MailReadResponse response, int configId)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (response == null)
		{
			return;
		}
		if ((int)response.ErrorCode != 0)
		{
			ErrorCodeController.Instance.OpenErrorCodeTipView(response.ErrorCode, 23666);
			return;
		}
		MailData mailInstanceById = MailModel.Instance.GetMailInstanceById(response.Id);
		if (mailInstanceById != null)
		{
			mailInstanceById.ReadTime = MathUtils.Instance.LongToNumber(response.ReadTime);
			mailInstanceById.ExpiryTime = MathUtils.Instance.LongToNumber(response.ExpiryTime);
			if (mailInstanceById.IsIntervalMail)
			{
				mailInstanceById.IntervalExpiryTime = mailInstanceById.ExpiryTime;
			}
			MailModel.Instance.SetMailStatusByStatusCode(response.State, mailInstanceById);
			Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件控制器：OnReadMailResponse 阅读选中，状态码", new ReadOnlySpan<(string, object)>(("response.State", (object)response.State)));
			EventSystem.Instance.Emit(EEventName.SelectedMail, response.Id, configId);
			EventSystem.Instance.Emit(EEventName.SwitchUnfinishedFlag);
		}
	}

	public static void RequestPickAttachment(List<string> attachmentIds, EMailAttachmentPickType pickType)
	{
		MailGetAttachmentRequest val = MailGetAttachmentRequest.Create();
		int value = ConfigCommonParamById.GetIntConfig("mail_take_limit").Value;
		int num = Math.Min(attachmentIds.Count, value);
		for (int i = 0; i < num; i++)
		{
			val.MailIds.Add(attachmentIds[i]);
		}
		Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件控制器：RequestPickAttachment 申请领取附件", new ReadOnlySpan<(string, object)>(("attachmentIds", (object)val.MailIds)));
		Net.Instance.Call((ERequestMessageId)15409, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			OnPickMailAttachmentResponse((MailGetAttachmentResponse)msg, pickType);
		}), 0);
	}

	private static void OnPickMailAttachmentResponse(MailGetAttachmentResponse response, EMailAttachmentPickType pickType)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected I4, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (response == null)
		{
			return;
		}
		if ((int)response.ErrorCode != 0)
		{
			ErrorCode value = ConfigErrorCodeById.GetConfig((int)response.ErrorCode, true).Value;
			int id = value.Id;
			string text = "";
			switch (id)
			{
			case 10008:
				text = "MailOverLimit";
				break;
			case 400012:
				text = "MailOverLimit";
				break;
			case 10000:
				text = "MailOutOfDate";
				break;
			}
			if (text != "")
			{
				GenericPromptController.Instance.ShowPromptByCode(text);
			}
			else
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(response.ErrorCode, 26747);
			}
		}
		else
		{
			Dictionary<string, int> successIdMap = new Dictionary<string, int>((IDictionary<string, int>)response.SuccessIdMap);
			MailModel.Instance.SetLastPickedAttachments(successIdMap, pickType);
		}
	}

	public static void RequestMailFavorite(string mailId, bool isFavorite, Action onFailed = null, Action onSuccess = null)
	{
		if (!MailModel.Instance.CanRequestMailFavorite(mailId, isFavorite))
		{
			onFailed?.Invoke();
			return;
		}
		MailFavoriteRequest val = MailFavoriteRequest.Create();
		val.Id = mailId;
		val.IsFavorite = isFavorite;
		Net.Instance.Call((ERequestMessageId)20816, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			MailFavoriteResponse val2 = (MailFavoriteResponse)msg;
			if (val2 == null)
			{
				onFailed?.Invoke();
			}
			else
			{
				long expiryTime = MathUtils.Instance.LongToNumber(val2.ExpiryTime);
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 17919);
					onFailed?.Invoke();
				}
				else
				{
					MailModel.Instance.ApplyMailFavoriteResponse(val2.Id, isFavorite, val2.State, expiryTime);
					onSuccess?.Invoke();
				}
			}
		}), 0);
	}

	public static void RequestDeleteFavoriteMail(string mailId)
	{
		MailData mailInstanceById = MailModel.Instance.GetMailInstanceById(mailId);
		if (mailInstanceById == null)
		{
			return;
		}
		if (!mailInstanceById.IsFavorite)
		{
			RequestDeleteMail(new List<string> { mailId });
			return;
		}
		RequestMailFavorite(mailId, isFavorite: false, null, () =>
		{
			RequestDeleteMail(new List<string> { mailId });
		});
	}

	public static void RequestDeleteMail(List<string> mailIds)
	{
		MailDeleteRequest val = MailDeleteRequest.Create();
		val.MailIds.AddRange((IEnumerable<string>)mailIds);
		Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件控制器：RequestDeleteMail请求删除邮件", new ReadOnlySpan<(string, object)>(("mailId", (object)mailIds)));
		Net.Instance.Call((ERequestMessageId)23960, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			MailDeleteResponse val2 = (MailDeleteResponse)msg;
			if (val2 != null)
			{
				OnDeleteMailResponse(val2);
			}
		}), 0);
	}

	private static void OnDeleteMailResponse(MailDeleteResponse response)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)response.ErrorCode != 0)
		{
			ErrorCodeController.Instance.OpenErrorCodeTipView(response.ErrorCode, 22089);
		}
		else
		{
			if (response.SuccessIds.Count <= 0)
			{
				return;
			}
			foreach (string successId in response.SuccessIds)
			{
				MailModel.Instance.DeleteMail(successId);
			}
			Log.Instance.Info((ELogModule)56, (ELogAuthor)28, "邮件控制器：删除邮件", new ReadOnlySpan<(string, object)>(("邮件id", (object)response.SuccessIds)));
			GenericPromptController.Instance.ShowPromptByCode("MailDelete");
			EventSystem.Instance.Emit(EEventName.DeletingMail, (IReadOnlyList<string>)response.SuccessIds);
		}
	}

	public static void OpenMailJumpView(MailData mailData)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		int subContentJumpId = mailData.GetSubContentJumpId();
		int subContentJumpParam = mailData.GetSubContentJumpParam();
		int subContentJumpParam2 = mailData.GetSubContentJumpParam2();
		Nullable mailToConfigById = MailConfig.Instance.GetMailToConfigById(subContentJumpId);
		if (mailToConfigById.HasValue)
		{
			MailTo value = mailToConfigById.Value;
			if (!TryOpenMailToInventoryJump(value.JumpId, subContentJumpParam, subContentJumpParam2))
			{
				value = mailToConfigById.Value;
				SkipTaskManager.RunByConfigId(value.JumpId);
			}
		}
		else if (!TryMailJump((EFunctionType)subContentJumpId, subContentJumpParam, subContentJumpParam2))
		{
			FunctionController.Instance.OpenFunctionRelateView((EFunctionType)subContentJumpId);
		}
	}

	private static bool TryOpenMailToInventoryJump(int accessPathId, int jumpParam, int jumpParam2)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		Nullable accessPathConfig = SkipInterfaceConfig.Instance.GetAccessPathConfig(accessPathId);
		if (!accessPathConfig.HasValue)
		{
			return false;
		}
		AccessPath value = accessPathConfig.Value;
		if (value.SkipName != 38)
		{
			return false;
		}
		value = accessPathConfig.Value;
		if (value.Val1 != EUiViewName.InventoryView)
		{
			return false;
		}
		FunctionModel instance = FunctionModel.Instance;
		value = accessPathConfig.Value;
		foreach (KeyValuePair<int, string> item in value.FunctionOpenCheckMap())
		{
			if (!instance.IsOpen(item.Key))
			{
				GenericPromptController.Instance.ShowPromptByCode(item.Value);
				return true;
			}
		}
		value = accessPathConfig.Value;
		int num = (int.TryParse(value.Val2, out var result) ? result : 0);
		int num2 = ((jumpParam > 0) ? jumpParam : num);
		int num3 = ((jumpParam2 > 0) ? jumpParam2 : 0);
		if (num2 <= 0 && num3 <= 0)
		{
			UiManager.Instance.OpenView(EUiViewName.InventoryView);
			return true;
		}
		return OpenMailBagJump(num2, num3);
	}

	private static bool TryMailJump(EFunctionType jumpId, int jumpParam, int jumpParam2)
	{
		if (jumpParam <= 0 && jumpParam2 <= 0)
		{
			return false;
		}
		switch (jumpId)
		{
		case EFunctionType.Gacha:
			if (jumpParam > 0)
			{
				GachaController.Instance.OpenGachaView(jumpParam);
				return true;
			}
			return false;
		case EFunctionType.Activity:
			if (jumpParam > 0)
			{
				ActivityController.Instance.OpenActivityById(jumpParam);
				return true;
			}
			return false;
		case EFunctionType.Shop:
			if (jumpParam > 0)
			{
				OpenMailShopJump(jumpParam, jumpParam2);
				return true;
			}
			return false;
		case EFunctionType.Tutorial:
			if (jumpParam > 0)
			{
				UiManager.Instance.OpenView(EUiViewName.TutorialView, new TutorialViewParam
				{
					TutorialId = jumpParam
				});
				return true;
			}
			return false;
		case EFunctionType.HandBookSystem:
			if (jumpParam > 0)
			{
				UiManager.Instance.OpenView(EUiViewName.HandBookEntranceView, new HandBookEntranceViewParam
				{
					SelectedTabType = (EHandBookTabType)jumpParam
				});
				return true;
			}
			return false;
		case EFunctionType.Bag:
			return OpenMailBagJump(jumpParam, jumpParam2);
		case EFunctionType.Role:
		case EFunctionType.Calabash:
		case EFunctionType.AdventureGuide:
			return OpenMailJumpSubTab(jumpId, jumpParam, jumpParam2);
		default:
			return false;
		}
	}

	private static bool OpenMailJumpSubTab(EFunctionType jumpId, int jumpParam, int jumpParam2)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (jumpParam <= 0)
		{
			return false;
		}
		EUiViewName? eUiViewName = null;
		switch (jumpId)
		{
		case EFunctionType.AdventureGuide:
			eUiViewName = EUiViewName.AdventureGuideView;
			break;
		case EFunctionType.Calabash:
			eUiViewName = EUiViewName.CalabashRootView;
			break;
		case EFunctionType.Role:
			eUiViewName = EUiViewName.RoleRootView;
			break;
		default:
			return false;
		}
		List<UiDynamicTab> tabList = ((jumpId != EFunctionType.AdventureGuide) ? DynamicTabConfig.Instance.GetViewTabList(eUiViewName.Value) : new List<UiDynamicTab>(AdventureGuideModel.Instance.GetAdventureGuideTabList()));
		Nullable val = FindMailJumpTab(tabList, jumpParam);
		if (!val.HasValue)
		{
			return false;
		}
		UiDynamicTab value = val.Value;
		EUiTabViewName eUiTabViewName = (EUiTabViewName)value.ChildViewName;
		int? num = ((jumpParam2 > 0) ? new int?(jumpParam2) : ((int?)null));
		if (eUiViewName == EUiViewName.AdventureGuideView)
		{
			AdventureGuideController.Instance.OpenGuideView(eUiTabViewName, num);
			return true;
		}
		if (eUiViewName == EUiViewName.CalabashRootView)
		{
			CalabashController.Instance.JumpToCalabashRootView(eUiTabViewName, num);
			return true;
		}
		if (eUiViewName == EUiViewName.RoleRootView)
		{
			RoleController.Instance.OpenRoleMainView(ERoleAgentType.Normal, 0, null, eUiTabViewName);
			return true;
		}
		return false;
	}

	private static Nullable FindMailJumpTab(List<UiDynamicTab> tabList, int jumpParam)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		foreach (UiDynamicTab tab in tabList)
		{
			UiDynamicTab current = tab;
			if (current.Id == jumpParam)
			{
				return current;
			}
		}
		foreach (UiDynamicTab tab2 in tabList)
		{
			UiDynamicTab current2 = tab2;
			if (current2.TabIndex == jumpParam)
			{
				return current2;
			}
		}
		if (jumpParam >= 0 && jumpParam < tabList.Count)
		{
			return tabList[jumpParam];
		}
		return null;
	}

	private static void OpenMailShopJump(int shopId, int subTabId)
	{
		if (!FunctionModel.Instance.IsOpen(10010))
		{
			GenericPromptController.Instance.ShowPromptByCode("FunctionDisable");
		}
		else if (shopId == 1 && subTabId > 0)
		{
			PayShopViewData data = new PayShopViewData
			{
				PayShopId = PayShopDefine.EPayShopTabType.Recommend,
				RecommendId = subTabId
			};
			if (UiManager.Instance.IsViewOpen(EUiViewName.PayShopRootView))
			{
				UiManager.Instance.CloseView(EUiViewName.PayShopRootView);
			}
			PayShopController.Instance.OpenPayShopView(data);
		}
		else
		{
			PayShopController.Instance.OpenPayShopViewWithTab((PayShopDefine.EPayShopTabType)shopId, subTabId);
		}
	}

	private static bool OpenMailBagJump(int mainTypeId, int uniqueId)
	{
		if (mainTypeId <= 0 && uniqueId <= 0)
		{
			return false;
		}
		if (mainTypeId > 0)
		{
			int num = InventoryModel.Instance.GetOpenIdMainTypeConfig().FindIndex((ItemMainType item) => item.Id == mainTypeId);
			if (num >= 0)
			{
				InventoryModel.Instance.SetSelectedTypeIndex(num);
			}
		}
		if (uniqueId > 0)
		{
			UiManager.Instance.OpenView(EUiViewName.InventoryView, uniqueId);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.InventoryView);
		}
		return true;
	}

	public static void RecordMailJumpLog(MailData mailData)
	{
		MailJumpLogEvent logData = new MailJumpLogEvent
		{
			s_mail_id = mailData.Id,
			i_level = mailData.GetMailLevel(),
			l_received_time = mailData.GetReceiveTime(),
			i_reason = mailData.GetAddReason(),
			l_take_time = (long)TimeUtil.Instance.GetServerTimeStamp()
		};
		LogReportController.Instance.LogReport(logData);
	}

	public static MailController GetOrCreateInstance()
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
		_Instance = new MailController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MailController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
