using System;
using System.Text.Json;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;

public class PlatformCloudSdkAndroid : PlatformCloudSdkBase
{
	protected override void BindSpecialEvent()
	{
		CloudGameManager.Instance.BindFunction(ECloudGameReceiveDataKey.OnPostRedDotRefresh, AnnounceRedPointCallBack);
		CloudGameManager.Instance.BindFunction(ECloudGameReceiveDataKey.OnCustomerRedDotRefresh, CustomerServiceResultCallBack);
	}

	public override void AnnounceRedPointCallBack(string result)
	{
		AndroidSdkRePointSt androidSdkRePointSt = Json.Parse<AndroidSdkRePointSt>(result, (JsonSerializerOptions)null);
		Log.Instance.Info((ELogModule)228, (ELogAuthor)59, "公告红点", new ReadOnlySpan<(string, object)>(("data", (object)androidSdkRePointSt)));
		KuroSdkController.Instance.SetPostWebViewRedPointState(androidSdkRePointSt.showRed);
		EventSystem.Instance.Emit(EEventName.SdkPostWebViewRedPointRefresh);
	}

	public override void OpenCustomerService(EKuroSdkOpenCustomerServerType fromType)
	{
		LoginModel instance = LoginModel.Instance;
		OpenCustomerServiceParamAndroid openCustomerServiceParamAndroid = new OpenCustomerServiceParamAndroid
		{
			IsLogin = (instance.IsSdkLoggedIn() ? "1" : "0")
		};
		int num = (int)fromType;
		openCustomerServiceParamAndroid.FromLogin = num.ToString();
		openCustomerServiceParamAndroid.RoleId = GetCustomServerRoleId();
		openCustomerServiceParamAndroid.ServerId = instance.GetServerId() ?? "";
		openCustomerServiceParamAndroid.IsLandscape = "0";
		openCustomerServiceParamAndroid.ExtendsInfo = GetCustomServerExtendsInfo();
		string text = JsonSerializer.Serialize(openCustomerServiceParamAndroid, KuroSdkJsonOptions.Unescaped);
		Log.Instance.Info((ELogModule)228, (ELogAuthor)59, "AndroidCustomerService", new ReadOnlySpan<(string, object)>(("json", (object)text)));
		CloudGameManager.Instance.SendDataByKey(ECloudGameSendData.OpenCustomerService, text ?? "");
	}

	public override void SdkPay(ISDKPayment paymentInfo)
	{
		AndroidSdkPayRole sdkPayRoleInfo = GetSdkPayRoleInfo();
		string androidPaymentInfo = GetAndroidPaymentInfo(paymentInfo, sdkPayRoleInfo);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("json", androidPaymentInfo);
		buffer[1] = ("paymentInfo", paymentInfo);
		instance.Info((ELogModule)228, (ELogAuthor)59, "AndroidPayment", (ReadOnlySpan<(string, object)>)buffer);
		CloudGameManager.Instance.SendDataByKey(ECloudGameSendData.SDKPay, androidPaymentInfo);
	}

	private AndroidSdkPayRole GetSdkPayRoleInfo()
	{
		FunctionModel instance = FunctionModel.Instance;
		LoginModel instance2 = LoginModel.Instance;
		AndroidSdkPayRole androidSdkPayRole = new AndroidSdkPayRole
		{
			roleId = GetRoleId(),
			roleName = (instance.GetPlayerName() ?? "")
		};
		int? playerLevel = instance.GetPlayerLevel();
		androidSdkPayRole.roleLevel = ((playerLevel.HasValue && playerLevel.Value != 0) ? playerLevel.Value.ToString() : "1");
		androidSdkPayRole.serverId = instance2.GetServerId() ?? "";
		androidSdkPayRole.serverName = instance2.GetServerName() ?? "";
		androidSdkPayRole.vipLevel = "0";
		androidSdkPayRole.partyName = " ";
		androidSdkPayRole.setBalanceLevelOne = "0";
		androidSdkPayRole.setBalanceLevelTwo = "0";
		return androidSdkPayRole;
	}

	private string GetAndroidPaymentInfo(ISDKPayment payment, AndroidSdkPayRole roleInfo)
	{
		string text = JsonSerializer.Serialize(new PayInfoAndroid
		{
			cpOrderId = payment.cpOrderId.ToString(),
			callbackUrl = payment.callbackUrl.ToString(),
			product_id = payment.product_id.ToString(),
			goodsName = payment.goodsName.ToString(),
			goodsDesc = payment.goodsDesc.ToString(),
			currency = payment.currency.ToString(),
			extraParams = payment.extraParams?.ToString()
		}, KuroSdkJsonOptions.Unescaped);
		text = text.Replace("}", ",");
		text += StringUtils.Format("\"price\":{0}", new string[1] { payment.price.ToString() });
		text += "}";
		string text2 = JsonSerializer.Serialize(roleInfo, KuroSdkJsonOptions.Unescaped);
		string text3 = StringUtils.Format("{\"RoleInfo\":{0},\"OrderInfo\":{1}}", new string[2] { text2, text });
		Log.Instance.Info((ELogModule)228, (ELogAuthor)59, "SdkJson", new ReadOnlySpan<(string, object)>(("sdkJson", (object)text3)));
		return text3 ?? "";
	}

	public override void InitializePostWebView()
	{
		string currentSelectServerId = GetCurrentSelectServerId();
		InitializePostWebViewParam initializePostWebViewParam = new InitializePostWebViewParam();
		initializePostWebViewParam.language = LanguageSystem.Instance.PackageLanguage;
		initializePostWebViewParam.serverId = currentSelectServerId;
		initializePostWebViewParam.cdn = new string[1] { PublicUtil.Instance.GetNoticeBaseUrl() + "/gamenotice/" + PublicUtil.Instance.GetGameId() };
		string text = Json.Stringify((object)initializePostWebViewParam, (JsonSerializerOptions)null);
		Log.Instance.Info((ELogModule)228, (ELogAuthor)59, "初始化公告", new ReadOnlySpan<(string, object)>(("json", (object)text)));
		CloudGameManager.Instance.SendDataByKey(ECloudGameSendData.InitPostWebView, text);
	}
}
