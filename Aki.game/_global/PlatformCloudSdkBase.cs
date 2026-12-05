using System;
using System.Text.Json;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Launcher.Platform;

public class PlatformCloudSdkBase : PlatformSdkWindows
{
	private const int WEBVIEWCD = 5000;

	public override void BindProtocolListener()
	{
	}

	public override void BindShareResultListener()
	{
		CloudGameManager.Instance.BindFunction(ECloudGameReceiveDataKey.OnShareResult, OnCloudShareResult);
		CloudGameManager.Instance.BindFunction(ECloudGameReceiveDataKey.OnSDKPayResult, OnSdkPayResult);
	}

	public override void KuroSdkBindRedPointFunction(Action<int> callBack)
	{
	}

	public override void KuroSdkExitBindFunction()
	{
	}

	public override void KuroSdkQueryProductBindFunction()
	{
	}

	public override void KuroDeepLinkBindFunction()
	{
	}

	public override void KuroGameWinStateBindFunction()
	{
	}

	public override void SdkLogout()
	{
	}

	public override void SdkLogin()
	{
		if (CloudGameManagerLauncher.Instance.IsPreLaunch)
		{
			Log.Instance.Info((ELogModule)225, (ELogAuthor)16, "请求下发缓存的SDK登录信息 预启动跳过重复流程", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CloudGameManager.Instance.SendData(ECloudGameSendData.RequestLogin);
		Log.Instance.Info((ELogModule)225, (ELogAuthor)59, "请求下发缓存的SDK登录信息", default(ReadOnlySpan<(string, object)>));
	}

	public override void SdkCreateRole()
	{
		Log.Instance.Info((ELogModule)113, (ELogAuthor)16, "云游戏上报创建新角色", default(ReadOnlySpan<(string, object)>));
		if (KuroSdkController.Instance.CanUseSdk())
		{
			string createRoleInfo = KuroSdkControllerTool.GetCreateRoleInfo();
			CloudGameManager.Instance.SendDataByKey(ECloudGameSendData.SDKCreateRole, createRoleInfo);
		}
	}

	public override void SdkSelectRole()
	{
		Log.Instance.Info((ELogModule)113, (ELogAuthor)16, "云游戏上报选择新角色", default(ReadOnlySpan<(string, object)>));
		if (KuroSdkController.Instance.CanUseSdk())
		{
			string roleInfo = KuroSdkControllerTool.GetRoleInfo();
			CloudGameManager.Instance.SendDataByKey(ECloudGameSendData.SDKSelectRole, roleInfo);
		}
	}

	public override void SdkLevelUpRole()
	{
		Log.Instance.Info((ELogModule)113, (ELogAuthor)16, "云游戏上报角色升级", default(ReadOnlySpan<(string, object)>));
		if (KuroSdkController.Instance.CanUseSdk())
		{
			string roleInfo = KuroSdkControllerTool.GetRoleInfo();
			CloudGameManager.Instance.SendDataByKey(ECloudGameSendData.SDKLevelUpRole, roleInfo);
		}
	}

	public override void SdkOpenLoginWnd()
	{
		CloudGameManager.Instance.SendData(ECloudGameSendData.RequestLogin);
		Log.Instance.Info((ELogModule)225, (ELogAuthor)59, "请求重新下发缓存的SDK登录信息", default(ReadOnlySpan<(string, object)>));
	}

	public override void OpenUserCenter()
	{
		CloudGameManager.Instance.SendData(ECloudGameSendData.OpenUserCenter);
	}

	public override void ShowAgreement()
	{
		CloudGameManager.Instance.SendData(ECloudGameSendData.OpenAgreement);
	}

	public override void KuroOpenPrivacyClauseWnd()
	{
		CloudGameManager.Instance.SendData(ECloudGameSendData.OpenPrivacyClause);
	}

	public override void OpenPostWebView()
	{
		if (LastOpenPostViewTime != 0.0 && Time.Instance.Now - LastOpenPostViewTime <= 5000.0)
		{
			GenericPromptController.Instance.ShowPromptByCode("InDisplayCd");
			return;
		}
		LastOpenPostViewTime = Time.Instance.Now;
		Log.Instance.Info((ELogModule)225, (ELogAuthor)59, "打开公告", default(ReadOnlySpan<(string, object)>));
		FunctionModel instance = FunctionModel.Instance;
		PlayerInfoModel instance2 = PlayerInfoModel.Instance;
		string type = (KuroSdkController.Instance.GetIfGlobalSdk() ? "global" : "cn");
		OpenPostWebViewParam openPostWebViewParam = new OpenPostWebViewParam
		{
			playerId = ((!instance2.GetId().HasValue) ? "0" : instance2.GetId().ToString())
		};
		int? playerLevel = instance.GetPlayerLevel();
		openPostWebViewParam.playerLevel = ((playerLevel.HasValue && playerLevel.Value != 0) ? playerLevel.Value.ToString() : "1");
		openPostWebViewParam.language = LanguageSystem.Instance.PackageLanguage;
		openPostWebViewParam.extend = "extend";
		openPostWebViewParam.gameOrientation = "2";
		openPostWebViewParam.type = type;
		string text = Json.Stringify((object)openPostWebViewParam, (JsonSerializerOptions)null);
		Log.Instance.Info((ELogModule)225, (ELogAuthor)59, "云游戏OpenPostWebView", new ReadOnlySpan<(string, object)>(("data", (object)text)));
		CloudGameManager.Instance.SendDataByKey(ECloudGameSendData.OpenPostWebView, text);
	}

	public override void CustomerServiceResultCallBack(string result)
	{
		PlatformSdkIos.ISdkCustomerService sdkCustomerService = Json.Parse<PlatformSdkIos.ISdkCustomerService>(result, (JsonSerializerOptions)null);
		Log.Instance.Info((ELogModule)225, (ELogAuthor)59, "当前客服红点数量", new ReadOnlySpan<(string, object)>(("num", (object)result)));
		if (sdkCustomerService != null)
		{
			Log.Instance.Info((ELogModule)225, (ELogAuthor)59, "当前客服红点数量", new ReadOnlySpan<(string, object)>(("num", (object)sdkCustomerService.isredot)));
			CurrentCustomerShowState = sdkCustomerService.isredot > 0;
		}
		EventSystem.Instance.Emit(EEventName.SdkCustomerRedPointRefresh);
	}

	public override void OpenWebView(string title, string url, bool isLandscape, bool transparent, bool webAccelerated, string identifier)
	{
		if (LastOpenTime != 0.0 && Time.Instance.Now - LastOpenTime <= 5000.0)
		{
			GenericPromptController.Instance.ShowPromptByCode("InDisplayCd");
			return;
		}
		LastOpenTime = Time.Instance.Now;
		string text = Json.Stringify((object)new OpenWebViewParamCloudGame
		{
			title = title,
			url = url,
			transparent = transparent,
			webAccelerated = webAccelerated,
			isLandscape = isLandscape,
			identifier = identifier
		}, KuroSdkJsonOptions.Unescaped);
		Log instance = Log.Instance;
		(string, object) reference = ("sdkJson", text ?? "");
		instance.Info((ELogModule)225, (ELogAuthor)59, "OpenWebView", new ReadOnlySpan<(string, object)>(in reference));
		CloudGameManager.Instance.SendDataByKey(ECloudGameSendData.OpenWebView, text);
	}

	public override void SdkOpenUrlWnd(string title, string url, bool isLandscape, bool transparent, bool webAccelerated = true)
	{
		OpenWebView(title, url, isLandscape, transparent, webAccelerated, string.Empty);
	}

	private void OnCloudShareResult(string resultJson)
	{
		if (Json.Decode<ShareResult>(resultJson, (JsonSerializerOptions)null).ErrorCode == 0)
		{
			EventSystem.Instance.Emit(EEventName.OnShareResult, p1: true);
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.OnShareResult, p1: false);
		}
	}

	private void OnSdkPayResult(string resultJson)
	{
		CloudSDKPayResult cloudSDKPayResult = Json.Decode<CloudSDKPayResult>(resultJson, (JsonSerializerOptions)null);
		KuroSdkController.Instance.OnSdkPayEnd(cloudSDKPayResult.paymentType == 1, "");
		if (cloudSDKPayResult.paymentType == 1)
		{
			SuccessSdkPayEvent successSdkPayEvent = new SuccessSdkPayEvent();
			successSdkPayEvent.s_sdk_pay_order = KuroSdkModel.Instance.CurrentPayingOrderId;
			LogReportController.Instance.LogReport(successSdkPayEvent);
		}
		else
		{
			FailSdkPayEvent failSdkPayEvent = new FailSdkPayEvent();
			failSdkPayEvent.s_sdk_pay_order = KuroSdkModel.Instance.CurrentPayingOrderId;
			failSdkPayEvent.s_reason = ((cloudSDKPayResult.paymentType == 3) ? "cancel" : "fail");
			LogReportController.Instance.LogReport(failSdkPayEvent);
		}
		KuroSdkReport.Instance.OnSdkPay();
	}

	public override void RecoverSdkData()
	{
		Log.Instance.Info((ELogModule)225, (ELogAuthor)59, "PlatformCloudSdkBase.RecoverSdkData", default(ReadOnlySpan<(string, object)>));
		CloudGameManager.Instance.TryRequestGamePadDevice();
	}
}
