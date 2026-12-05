using System;
using System.Text.Json;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;

public class PlatformCloudSdkWeb : PlatformCloudSdkBase
{
	protected override void BindSpecialEvent()
	{
		CloudGameManager.Instance.BindFunction(ECloudGameReceiveDataKey.OnPostRedDotRefresh, AnnounceRedPointCallBack);
		CloudGameManager.Instance.BindFunction(ECloudGameReceiveDataKey.OnCustomerRedDotRefresh, CustomerServiceResultCallBack);
	}

	public override void AnnounceRedPointCallBack(string result)
	{
		if (result.Contains("showRed") && (result.Contains("1") || result.Contains("YES")))
		{
			KuroSdkController.Instance.SetPostWebViewRedPointState(state: true);
			EventSystem.Instance.Emit(EEventName.SdkPostWebViewRedPointRefresh);
		}
		else
		{
			KuroSdkController.Instance.SetPostWebViewRedPointState(state: false);
			EventSystem.Instance.Emit(EEventName.SdkPostWebViewRedPointRefresh);
		}
	}

	public override void OpenCustomerService(EKuroSdkOpenCustomerServerType fromType)
	{
		LoginModel instance = LoginModel.Instance;
		PlayerInfoModel instance2 = PlayerInfoModel.Instance;
		string text = JsonSerializer.Serialize(new OpenCustomerServiceParamIos
		{
			islogin = (instance.IsSdkLoggedIn() ? 1 : 0),
			from = fromType,
			RoleId = GetCustomServerRoleId(),
			RoleName = instance2.GetAccountName(),
			ServerId = instance.GetServerId(),
			ServerName = instance.GetServerName(),
			RoleLevel = instance2.GetPlayerLevel().GetValueOrDefault(),
			ExtendsInfo = GetCustomServerExtendsInfo()
		}, KuroSdkJsonOptions.Unescaped);
		CloudGameManager.Instance.SendDataByKey(ECloudGameSendData.OpenCustomerService, text ?? "");
	}

	public override void SdkPay(ISDKPayment paymentInfo)
	{
		ISDKPayRole sdkPayRoleInfo = KuroSdkControllerTool.GetSdkPayRoleInfo();
		string paymentInfo2 = KuroSdkControllerTool.GetPaymentInfo(paymentInfo, sdkPayRoleInfo);
		Log.Instance.Info((ELogModule)225, (ELogAuthor)59, "WebPayment", new ReadOnlySpan<(string, object)>(("json", (object)paymentInfo2)));
		CloudGameManager.Instance.SendDataByKey(ECloudGameSendData.SDKPay, paymentInfo2);
	}

	public override void InitializePostWebView()
	{
		string currentSelectServerId = GetCurrentSelectServerId();
		InitializePostWebViewParam initializePostWebViewParam = new InitializePostWebViewParam();
		initializePostWebViewParam.language = LanguageSystem.Instance.PackageLanguage;
		initializePostWebViewParam.serverId = currentSelectServerId;
		initializePostWebViewParam.cdn = new string[1] { PublicUtil.Instance.GetNoticeBaseUrl() + "/gamenotice/" + PublicUtil.Instance.GetGameId() + "/" };
		string text = Json.Stringify((object)initializePostWebViewParam, (JsonSerializerOptions)null);
		Log.Instance.Info((ELogModule)225, (ELogAuthor)59, "初始化公告", new ReadOnlySpan<(string, object)>(("json", (object)text)));
		CloudGameManager.Instance.SendDataByKey(ECloudGameSendData.InitPostWebView, text);
	}
}
