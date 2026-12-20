using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CommonH5;

public class CommonH5Controller : ActivityControllerBase
{
	public int ActivityId;

	private static CommonH5Controller? _Instance;

	public static CommonH5Controller Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_H5Main";
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		return new CommonH5Data();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new CommonH5SubView();
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)29757, (Action<IMessage, CallbackStatus>)HandleActivityDataNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)29757);
	}

	private void HandleActivityDataNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		H5ViewActivityDataNotify data = (H5ViewActivityDataNotify)msg;
		CommonH5Model.Instance.OnActivityDataNotify(data);
	}

	private void RequestSaveReadState()
	{
		H5ViewActivityReadRequest val = H5ViewActivityReadRequest.Create();
		Net.Instance.Call((ERequestMessageId)26720, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? _) =>
		{
		}), 0);
	}

	public void HandleOnEnterClick(CommonH5Data? activityData)
	{
		activityData?.SetCurrentLoginClickState(state: true);
		OpenUrl(activityData);
	}

	private void OpenUrl(CommonH5Data? data)
	{
		if (data == null)
		{
			return;
		}
		string rootUrl = data.GetRootUrl();
		if (rootUrl == null)
		{
			Log.Instance.Info((ELogModule)202, (ELogAuthor)28, "无法获取根链接", default(ReadOnlySpan<(string, object)>));
			return;
		}
		rootUrl = PublicUtil.Instance.GetExternalUrl(rootUrl, PublicUtil.EExternalUrlReason.CommonH5);
		Log.Instance.Info((ELogModule)202, (ELogAuthor)28, "打开外部链接", new ReadOnlySpan<(string, object)>(("url", (object)rootUrl)));
		if (rootUrl != null)
		{
			CommonH5Model.Instance.SaveClickRedDotState();
			RequestSaveReadState();
			EventSystem.Instance.Emit(EEventName.RefreshCommonH5ActivityRedDot);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, data.Id);
			if (KuroSdkController.Instance.CanUseSdk())
			{
				rootUrl = PublicUtil.Instance.GetExtendExternalUrl(rootUrl);
				KuroSdkController.Instance.OpenWebView("", rootUrl, isLandscape: true, WebViewOpenSource.H5Activity(data.Id));
			}
			else
			{
				rootUrl = PublicUtil.Instance.GetExtendExternalUrl(rootUrl, isInternal: false);
				KuroSdkController.Instance.OpenExternalUrl(rootUrl);
			}
		}
	}

	public static CommonH5Controller GetOrCreateInstance()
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
		_Instance = new CommonH5Controller();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CommonH5Controller()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
