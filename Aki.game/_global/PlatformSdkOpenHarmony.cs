using System;
using System.Collections.Generic;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.HotPatchKuroSdk;
using CSharpScript.Typing;
using UnrealEngine;

public class PlatformSdkOpenHarmony : PlatformSdkBase
{
	private const int WEBVIEWCD = 5000;

	private const int GETINFODELAY = 10000;

	private OpenHarmonySdkParam? SdkParamCache;

	protected override string? ParseGameWindowStateStatusJson(string result)
	{
		return JsonSerializer.Deserialize<OpenHarmonyGameWindowStateData>(result, new JsonSerializerOptions
		{
			IncludeFields = true,
			NumberHandling = JsonNumberHandling.AllowReadingFromString
		})?.status?.ToString();
	}

	protected override void BindSpecialEvent()
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().AnnounceRedPointDelegate).Clear();
		UKuroSDKManager.Get().AnnounceRedPointDelegate.Add((Action<string>)AnnounceRedPointCallBack);
		((FMulticastScriptDelegate)UKuroSDKManager.Get().CustomerServiceResultDelegate).Clear();
		UKuroSDKManager.Get().CustomerServiceResultDelegate.Add((Action<string>)CustomerServiceResultCallBack);
	}

	protected override void OnInit()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		UKuroSDKManager.GetBasicInfo().bIsValid = false;
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			CurrentDid = UKuroSDKManager.GetBasicInfo().DeviceId;
			FCrashSightProxy.SetCustomData("SdkDeviceId", CurrentDid);
			FCrashSightProxy.SetCustomData("SdkOaid", GetOaid());
			FCrashSightProxy.SetCustomData("SdkJyId", GetJyDid());
			FCrashSightProxy.SetCustomData("SdkChannelId", GetChannelId());
		}), 10000f, (Stat)null, (string)null, true, 1f);
	}

	public void AnnounceRedPointCallBack(string result)
	{
		AndroidSdkRePointSt androidSdkRePointSt = Json.Parse<AndroidSdkRePointSt>(result, (JsonSerializerOptions)null);
		KuroSdkController.Instance.SetPostWebViewRedPointState(androidSdkRePointSt.showRed);
		EventSystem.Instance.Emit(EEventName.SdkPostWebViewRedPointRefresh);
	}

	public void CustomerServiceResultCallBack(string result)
	{
		string[] array = result.Split(',');
		if (array != null && array.Length > 1)
		{
			CurrentCustomerShowState = int.Parse(array[1]) > 0;
		}
		EventSystem.Instance.Emit(EEventName.SdkCustomerRedPointRefresh);
	}

	public override void SdkOpenUrlWnd(string title, string url, bool isLandscape, bool transparent, bool webAccelerated = true)
	{
		if (LastOpenTime != 0.0 && Time.Instance.Now - LastOpenTime <= 5000.0)
		{
			GenericPromptController.Instance.ShowPromptByCode("InDisplayCd");
			return;
		}
		LastOpenTime = Time.Instance.Now;
		OpenWebViewParamAndroid value = new OpenWebViewParamAndroid
		{
			title = title,
			url = url,
			isLandscape = isLandscape,
			transparent = transparent,
			webAccelerated = webAccelerated,
			identifier = "Default",
			showInDialog = false
		};
		JsonSerializerOptions options = new JsonSerializerOptions
		{
			IncludeFields = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
		string text = JsonSerializer.Serialize(value, options);
		UKuroSDKManager.OpenWebView(title, url, isLandscape, transparent, webAccelerated, "Default", text);
	}

	public override void OpenFeedback()
	{
		IFeedBackData feedBackUrl = BaseConfigController.Instance.GetFeedBackUrl();
		if (feedBackUrl != null)
		{
			string feedBackOpenUrl = GetFeedBackOpenUrl();
			if (!KuroSdkController.Instance.CanUseSdk())
			{
				UKismetSystemLibrary.LaunchURL(feedBackOpenUrl);
			}
			else
			{
				OpenWebView(feedBackUrl.title, feedBackOpenUrl, isLandscape: true, transparent: false, webAccelerated: true, "Default");
			}
		}
	}

	public override void OpenWebView(string title, string url, bool isLandscape, bool transparent, bool webAccelerated, string identifier)
	{
		if (LastOpenTime != 0.0 && Time.Instance.Now - LastOpenTime <= 5000.0)
		{
			GenericPromptController.Instance.ShowPromptByCode("InDisplayCd");
			return;
		}
		LastOpenTime = Time.Instance.Now;
		OpenWebViewParamAndroid value = new OpenWebViewParamAndroid
		{
			title = title,
			url = url,
			isLandscape = isLandscape,
			transparent = transparent,
			webAccelerated = webAccelerated,
			identifier = identifier,
			showInDialog = false
		};
		JsonSerializerOptions options = new JsonSerializerOptions
		{
			IncludeFields = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
		string text = JsonSerializer.Serialize(value, options);
		UKuroSDKManager.OpenWebView(title, url, isLandscape, transparent, webAccelerated, identifier, text);
	}

	public override void CloseWebView(string identifier)
	{
		UKuroSDKManager.CloseWebView(JsonSerializer.Serialize(new Dictionary<string, string> { { "identifier", identifier } }));
	}

	private OpenHarmonySdkParam? GetSdkParamCache()
	{
		if (SdkParamCache == null)
		{
			string sdkParams = UKuroSDKManager.GetSdkParams("");
			SdkParamCache = Json.Parse<OpenHarmonySdkParam>(sdkParams, (JsonSerializerOptions)null);
			if (SdkParamCache == null)
			{
				Log.Instance.Error((ELogModule)116, (ELogAuthor)28, "GetSdkParamData parse failed", new ReadOnlySpan<(string, object)>(("data", (object)sdkParams)));
			}
		}
		return SdkParamCache;
	}

	public override string GetChannelId()
	{
		return GetSdkParamCache()?.channelId ?? "";
	}

	public override string GetGameId()
	{
		return GetSdkParamCache()?.gameId ?? "";
	}

	public override string GetChannelName()
	{
		return GetSdkParamCache()?.channelName ?? "";
	}

	public override string GetDid()
	{
		return GetSdkParamCache()?.did ?? "";
	}

	public override string GetAppChannelId()
	{
		return GetSdkParamCache()?.appChannelId ?? "";
	}

	public override string GetOaid()
	{
		return GetSdkParamCache()?.oaid ?? "";
	}

	public override string GetJyDid()
	{
		return GetSdkParamCache()?.jyDid ?? "";
	}

	public override string GetAccessToken()
	{
		return GetSdkParamCache()?.accessToken ?? "";
	}

	public override void SetFont()
	{
		SetFontParamOpenHarmony setFontParamOpenHarmony = new SetFontParamOpenHarmony();
		string currentFontName = KuroSdkModel.Instance.GetCurrentFontName();
		string fontPath = "Font/" + KuroSdkModel.Instance.GetDeviceFontAsset();
		setFontParamOpenHarmony.fontName = currentFontName;
		setFontParamOpenHarmony.fontPath = fontPath;
		string text = JsonSerializer.Serialize(setFontParamOpenHarmony, KuroSdkJsonOptions.Unescaped);
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "SetFont", new ReadOnlySpan<(string, object)>(("json", (object)text)));
		UKuroSDKManager.SetFont(text);
	}

	protected override string GetCustomServerExtendsInfo()
	{
		OpenCustomerServiceExtendsInfoData openCustomerServiceExtendsInfoData = new OpenCustomerServiceExtendsInfoData();
		openCustomerServiceExtendsInfoData.key = "version";
		openCustomerServiceExtendsInfoData.label = "version";
		openCustomerServiceExtendsInfoData.value = BaseConfigController.Instance.GetP4Version();
		return JsonSerializer.Serialize(new OpenCustomerServiceExtendsInfoData[2]
		{
			openCustomerServiceExtendsInfoData,
			GetCustomServerDeviceInfo()
		}, KuroSdkJsonOptions.Unescaped);
	}

	public override void OpenCustomerService(EKuroSdkOpenCustomerServerType fromType)
	{
		LoginModel instance = LoginModel.Instance;
		OpenCustomerServiceParamOpenHarmony openCustomerServiceParamOpenHarmony = new OpenCustomerServiceParamOpenHarmony
		{
			IsLogin = (instance.IsSdkLoggedIn() ? "1" : "0")
		};
		int num = (int)fromType;
		openCustomerServiceParamOpenHarmony.FromLogin = num.ToString();
		openCustomerServiceParamOpenHarmony.RoleId = GetCustomServerRoleId();
		openCustomerServiceParamOpenHarmony.ServerId = instance.GetServerId() ?? "";
		openCustomerServiceParamOpenHarmony.IsLandscape = "1";
		openCustomerServiceParamOpenHarmony.ExtendsInfo = Json.Parse<OpenCustomerServiceExtendsInfoData[]>(GetCustomServerExtendsInfo(), (JsonSerializerOptions)null) ?? Array.Empty<OpenCustomerServiceExtendsInfoData>();
		UKuroSDKManager.OpenCustomerService(JsonSerializer.Serialize(openCustomerServiceParamOpenHarmony, KuroSdkJsonOptions.Unescaped));
	}

	public override void SdkPay(ISDKPayment paymentInfo)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (KuroSdkController.Instance.CanUseSdk())
		{
			AndroidSdkPayRole sdkPayRoleInfo = GetSdkPayRoleInfo();
			string paymentInfo2 = GetPaymentInfo(paymentInfo, sdkPayRoleInfo);
			UKuroSDKEventType val = (UKuroSDKEventType)8;
			UKuroSDKManager.KuroSDKEvent(ref val, paymentInfo2);
		}
	}

	public override void SdkCreateRole()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "上报创建新角色", default(ReadOnlySpan<(string, object)>));
		if (KuroSdkController.Instance.CanUseSdk())
		{
			string createRoleInfo = GetCreateRoleInfo();
			UKuroSDKEventType val = (UKuroSDKEventType)3;
			UKuroSDKManager.KuroSDKEvent(ref val, createRoleInfo);
		}
	}

	public string GetCreateRoleInfo()
	{
		LoginModel instance = LoginModel.Instance;
		RoleInfoSdk roleInfoSdk = new RoleInfoSdk
		{
			RoleId = GetRoleId(),
			RoleName = (instance.GetPlayerName() ?? ""),
			ServerId = (instance.GetServerId() ?? ""),
			ServerName = (instance.GetServerName() ?? ""),
			RoleLevel = "1",
			VipLevel = "0",
			PartyName = " "
		};
		double createPlayerTime = instance.GetCreatePlayerTime();
		roleInfoSdk.RoleCreateTime = ((createPlayerTime != 0.0) ? createPlayerTime.ToString() : "0");
		roleInfoSdk.BalanceLevelOne = "0";
		roleInfoSdk.BalanceLevelTwo = "0";
		roleInfoSdk.SumPay = "0";
		roleInfoSdk.gameName = "AKI";
		roleInfoSdk.gameVersion = "0.0.0";
		roleInfoSdk.RoleAvatar = "";
		roleInfoSdk.ChannelUserId = instance.GetSdkLoginConfig()?.Uid.ToString() ?? "0";
		roleInfoSdk.GameUserId = instance.GetSdkLoginConfig()?.UserName.ToString() ?? "0";
		return JsonSerializer.Serialize(roleInfoSdk, KuroSdkJsonOptions.Unescaped) ?? "";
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

	private string GetPaymentInfo(ISDKPayment payment, AndroidSdkPayRole roleInfo)
	{
		string text = JsonSerializer.Serialize(new PayInfoAndroid
		{
			cpOrderId = payment.cpOrderId.ToString(),
			callbackUrl = (payment.callbackUrl?.ToString() ?? ""),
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
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "SdkJson", new ReadOnlySpan<(string, object)>(("sdkJson", (object)text3)));
		return text3 ?? "";
	}

	public override void Share(ShareData shareData, string imagePath)
	{
		string text = Json.Stringify((object)shareData, (JsonSerializerOptions)null);
		UKuroSDKStaticLibrary.Share(imagePath, text);
	}

	public override void ShareTexture(ShareData shareData, string texturePath)
	{
		string text = Json.Stringify((object)shareData, (JsonSerializerOptions)null);
		UKuroSDKStaticLibrary.Share(texturePath, text);
	}

	protected override void OnShareResult(int code, string platform, string msg)
	{
		if (code == 0)
		{
			EventSystem.Instance.Emit(EEventName.OnShareResult, p1: true);
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.OnShareResult, p1: false);
		}
	}
}
