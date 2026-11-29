using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class ChannelController : UiControllerBase
{
	private static ChannelController? _Instance;

	public static ChannelController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)24596, (Action<IMessage, CallbackStatus>)OnGetThirdPartySharedNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)24596);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnShareResult, (Delegate)new Action<bool>(OnShareResultBack));
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnShareResult, (Delegate)new Action<bool>(OnShareResultBack));
	}

	private void OnGetThirdPartySharedNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ThirdPartySharedNotify val = (ThirdPartySharedNotify)msg;
		if (val == null)
		{
			return;
		}
		foreach (int sharedId in val.SharedIds)
		{
			ChannelModel.Instance.MarkActionShared((EShareActionId)sharedId);
		}
	}

	public bool CheckShareChannelOpen(EChannelShare type)
	{
		return ChannelModel.Instance.CheckShareChannelOpen(type);
	}

	public bool CheckKuroStreetOpen()
	{
		return ChannelModel.Instance.CheckKuroStreetOpen();
	}

	public bool CheckAccountSettingOpen(EChannelAccountSetting type)
	{
		return ChannelModel.Instance.CheckAccountSettingOpen(type);
	}

	public bool CheckCustomerServiceOpen()
	{
		return ChannelModel.Instance.CheckCustomerServiceOpen();
	}

	public void OpenKuroStreet()
	{
		ChannelModel.Instance.OpenKuroStreet();
	}

	public void ProcessAccountSetting(EChannelAccountSetting type)
	{
		ChannelModel.Instance.ProcessAccountSetting(type);
	}

	public void OpenGameIntroduction()
	{
		string text = ChannelModel.Instance.GameIntroductionUrl;
		if (string.IsNullOrEmpty(text))
		{
			text = ((!KuroSdkController.Instance.GetIfGlobalSdk()) ? CommonConfig.Instance.GetGameIntroductionUrl() : CommonConfig.Instance.GetGameIntroductionGlobalUrl());
		}
		string url = PublicUtil.Instance.GetExternalUrl(text, PublicUtil.EExternalUrlReason.GameIntroduction) ?? "";
		GameInformationClickLogEvent logData = new GameInformationClickLogEvent();
		LogReportController.Instance.LogReport(logData);
		KuroSdkController.Instance.OpenWebView("", url, isLandscape: true, WebViewOpenSource.GameIntroduction);
	}

	public void OpenGameIntroductionByRoleId(int roleId)
	{
		string text = ChannelModel.Instance.GameIntroductionUrl;
		if (string.IsNullOrEmpty(text))
		{
			text = ((!KuroSdkController.Instance.GetIfGlobalSdk()) ? CommonConfig.Instance.GetGameIntroductionUrl() : CommonConfig.Instance.GetGameIntroductionGlobalUrl());
		}
		string url = PublicUtil.Instance.GetExternalUrl(text, PublicUtil.EExternalUrlReason.GameIntroduction) + $"&role_id={roleId}";
		GameInformationClickLogEvent logData = new GameInformationClickLogEvent();
		LogReportController.Instance.LogReport(logData);
		KuroSdkController.Instance.OpenWebView("", url, isLandscape: true, WebViewOpenSource.GameIntroduction);
	}

	public void RequestFirstShareReward(EShareActionId id)
	{
		ThirdPartyShareRequest val = ThirdPartyShareRequest.Create();
		val.SharedId = (int)id;
		Net.Instance.Call((ERequestMessageId)20084, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)TempResponse, 0);
		void TempResponse(IMessage? msg, CallbackStatus? status)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			ThirdPartyShareResponse val2 = (ThirdPartyShareResponse)msg;
			if (val2 != null && (int)val2.ErrorCode == 0)
			{
				ChannelModel.Instance.MarkActionShared(id);
				EventSystem.Instance.Emit(EEventName.OnFirstShare);
			}
		}
	}

	public List<EChannelShare> GetOpenedShareIds()
	{
		return ChannelModel.Instance.GetOpenedShareIds();
	}

	public bool CouldShare()
	{
		return ChannelModel.Instance.GetOpenedShareIds().Count > 0;
	}

	public void ShareChannel(EChannelShare channel, TArray<byte>? data, EShareActionId actionId, int shareConfigId, EShareReportExtraType reportExtraType)
	{
		if (data != null)
		{
			ChannelModel.Instance.SharingActionId = actionId;
			ChannelModel.Instance.SharingConfigId = shareConfigId;
			ChannelModel.Instance.ShareReportExtraType = reportExtraType;
			ShareData shareData = new ShareData();
			shareData.platform = GetSharePlatform(channel, shareConfigId);
			KuroSdkController.Instance.ShareByteData(shareData, data);
		}
		else
		{
			Log.Instance.Error((ELogModule)116, (ELogAuthor)54, "分享图片数据为空", default(ReadOnlySpan<(string, object)>));
		}
	}

	private string GetSharePlatform(EChannelShare channel, int shareConfigId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsOpenHarmonyPlatform())
		{
			Nullable config = ConfigSharePlatformById.GetConfig(shareConfigId, true);
			if (config.HasValue)
			{
				SharePlatform value = config.Value;
				return value.ShareName;
			}
			Log.Instance.Error((ELogModule)116, (ELogAuthor)28, "GetSharePlatform Empty", new ReadOnlySpan<(string, object)>(("shareConfigId", (object)shareConfigId)));
		}
		int num = (int)channel;
		return num.ToString();
	}

	private void OnShareResultBack(bool success)
	{
		EShareActionId sharingActionId = ChannelModel.Instance.SharingActionId;
		int sharingConfigId = ChannelModel.Instance.SharingConfigId;
		EShareReportExtraType shareReportExtraType = ChannelModel.Instance.ShareReportExtraType;
		if (success && ChannelModel.Instance.CouldGetShareReward(sharingActionId))
		{
			RequestFirstShareReward(sharingActionId);
		}
		RecordShare(sharingActionId, sharingConfigId, shareReportExtraType, success);
	}

	private void RecordShare(EShareActionId actionId, int shareConfigId, EShareReportExtraType reportExtraType, bool success)
	{
		ShareEvent shareEvent = new ShareEvent();
		shareEvent.i_share_channel = shareConfigId;
		shareEvent.i_share_result = (success ? 1 : 0);
		shareEvent.i_share_scene = (int)actionId;
		shareEvent.i_extra_choose = (int)reportExtraType;
		LogReportController.Instance.LogReport(shareEvent);
	}

	public void ShareGacha(IReadOnlyList<GachaResult> result)
	{
		EShareActionId shareId = EShareActionId.TenGacha;
		if (result.Count == 1)
		{
			shareId = ((GachaConfig.Instance.GetItemIdType(result[0].Proto_GachaReward.ItemId) == InventoryDefine.EItemDataType.WeaponItem) ? EShareActionId.Weapon : EShareActionId.Character);
		}
		PhotoSaveViewParam param = new PhotoSaveViewParam
		{
			ScreenShot = false,
			IsHiddenBattleView = false,
			HandBookPhotoData = null,
			GachaData = result,
			ShareId = (int)shareId
		};
		UiManager.Instance.OpenView(EUiViewName.PhotoSaveView, param);
	}

	public static ChannelController GetOrCreateInstance()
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
		_Instance = new ChannelController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ChannelController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
