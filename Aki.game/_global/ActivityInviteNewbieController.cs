using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class ActivityInviteNewbieController : ActivityControllerBase
{
	private static ActivityInviteNewbieController? _Instance;

	public static ActivityInviteNewbieController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ReferralCampaignMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new InviteNewbieSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return InviteNewbieModel.Instance.ActivityData;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)24097, (Action<IMessage, CallbackStatus>)HandleActivityDataNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)24097);
	}

	private void HandleActivityDataNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		H5CircumFluenceActivityDataNotify notify = (H5CircumFluenceActivityDataNotify)msg;
		InviteNewbieModel.Instance.SyncActivityNotify(notify);
	}

	public void HandleOnRewardClick(InviteNewbieProtocolContext activityData)
	{
		activityData?.SetCurrentLoginClickState(state: true);
		OpenUrl();
	}

	public void HandleOnEnterClick(InviteNewbieProtocolContext activityData)
	{
		activityData?.SetCurrentLoginClickState(state: true);
		OpenUrl();
	}

	public void HandleOnCopyInviteCodeClick()
	{
		string inviteCode = InviteNewbieModel.Instance.InviteCode;
		ScrollingTipsController.Instance.ShowTipsByTextId("Activity_104600001_CopyTips");
		ULGUIBPLibrary.ClipBoardCopy(inviteCode);
	}

	private void RequestSaveReadState()
	{
		H5CircumFluenceActivityReadRequest val = H5CircumFluenceActivityReadRequest.Create();
		Net.Instance.Call((ERequestMessageId)28238, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? _) =>
		{
		}), 0);
	}

	private void OpenUrl()
	{
		string text = null;
		string rootUrl = InviteNewbieModel.Instance.RootUrl;
		if (StringUtils.IsEmpty(rootUrl))
		{
			Log.Instance.Info((ELogModule)241, (ELogAuthor)65, "无法获取根链接", default(ReadOnlySpan<(string, object)>));
			return;
		}
		text = PublicUtil.Instance.GetExternalUrl(rootUrl, PublicUtil.EExternalUrlReason.InviteNewbie);
		Log.Instance.Info((ELogModule)241, (ELogAuthor)65, "打开外部链接", new ReadOnlySpan<(string, object)>(("url", (object)text)));
		if (text == null)
		{
			return;
		}
		InviteNewbieModel.Instance.SaveClickState();
		RequestSaveReadState();
		EventSystem.Instance.Emit(EEventName.InviteNewbieEntered);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, InviteNewbieModel.Instance.CurrentActivityId);
		if (InviteNewbieModel.Instance.IsInternalBrowser)
		{
			if (KuroSdkController.Instance.CanUseSdk())
			{
				text = PublicUtil.Instance.GetExtendExternalUrl(text);
				KuroSdkController.Instance.OpenWebView("", text, isLandscape: true, WebViewOpenSource.InviteNewbie);
			}
			else
			{
				text = PublicUtil.Instance.GetExtendExternalUrl(text, isInternal: false);
				KuroSdkController.Instance.OpenExternalUrl(text);
			}
		}
		else
		{
			text = PublicUtil.Instance.GetExtendExternalUrl(text, isInternal: false);
			KuroSdkController.Instance.OpenExternalUrl(text);
		}
	}

	public static ActivityInviteNewbieController GetOrCreateInstance()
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
		_Instance = new ActivityInviteNewbieController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityInviteNewbieController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
