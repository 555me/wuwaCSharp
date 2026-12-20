using System;
using System.Collections.Generic;
using System.Text.Encodings.Web;
using System.Text.Json;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Typing;
using UnrealEngine;

public class PlatformSdkAndroid : PlatformSdkBase
{
	private const int WEBVIEWCD = 5000;

	private const int GETINFODELAY = 10000;

	private readonly Dictionary<string, string> SdkParamCacheMap = new Dictionary<string, string>();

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

	private string GetSdkParamData(string needParam)
	{
		if (SdkParamCacheMap.Count == 0)
		{
			string[] array = UKuroSDKManager.GetSdkParams("").Split(',');
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				string[] array2 = array[i].Split('=');
				if (array2.Length == 2)
				{
					SdkParamCacheMap[array2[0]] = array2[1];
				}
			}
		}
		if (SdkParamCacheMap.TryGetValue(needParam, out string value) && value != null && !StringUtils.IsEmpty(value))
		{
			return value;
		}
		return "";
	}

	public override string GetChannelId()
	{
		return GetSdkParamData("channelId");
	}

	public override string GetGameId()
	{
		return GetSdkParamData("gameId");
	}

	public override string GetChannelName()
	{
		return GetSdkParamData("channelName");
	}

	public override string GetDid()
	{
		return GetSdkParamData("did");
	}

	public override string GetAppChannelId()
	{
		return GetSdkParamData("appChannelId");
	}

	public override string GetOaid()
	{
		return GetSdkParamData("oaid");
	}

	public override string GetJyDid()
	{
		return GetSdkParamData("jyDid");
	}

	public override string GetAccessToken()
	{
		return GetSdkParamData("accessToken");
	}

	public override void SetFont()
	{
		SetFontParamAndroid setFontParamAndroid = new SetFontParamAndroid
		{
			fontType = "1"
		};
		string deviceFontAsset = KuroSdkModel.Instance.GetDeviceFontAsset();
		setFontParamAndroid.fontPath = deviceFontAsset;
		string text = JsonSerializer.Serialize(setFontParamAndroid, KuroSdkJsonOptions.Unescaped);
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "SetFont", new ReadOnlySpan<(string, object)>(("json", (object)text)));
		UKuroSDKManager.SetFont(text);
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
		UKuroSDKManager.OpenCustomerService(JsonSerializer.Serialize(openCustomerServiceParamAndroid, KuroSdkJsonOptions.Unescaped));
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
		return JsonSerializer.Serialize(new RoleInfoSdk
		{
			RoleId = GetRoleId(),
			RoleName = ((instance.GetPlayerName() != null) ? instance.GetPlayerName() : ""),
			ServerId = ((instance.GetServerId() != null) ? instance.GetServerId() : ""),
			ServerName = ((instance.GetServerName() != null) ? instance.GetServerName() : ""),
			RoleLevel = "1",
			VipLevel = "0",
			PartyName = " ",
			RoleCreateTime = instance.GetCreatePlayerTime().ToString(),
			BalanceLevelOne = "0",
			BalanceLevelTwo = "0",
			SumPay = "0",
			gameName = "AKI",
			gameVersion = "0.0.0",
			RoleAvatar = "",
			ChannelUserId = ((instance.GetSdkLoginConfig()?.Uid != null) ? instance.GetSdkLoginConfig().Uid.ToString() : "0"),
			GameUserId = ((instance.GetSdkLoginConfig()?.UserName != null) ? instance.GetSdkLoginConfig().UserName.ToString() : "0")
		}, KuroSdkJsonOptions.Unescaped) ?? "";
	}

	private AndroidSdkPayRole GetSdkPayRoleInfo()
	{
		FunctionModel instance = FunctionModel.Instance;
		LoginModel instance2 = LoginModel.Instance;
		AndroidSdkPayRole androidSdkPayRole = new AndroidSdkPayRole
		{
			roleId = GetRoleId(),
			roleName = ((instance.GetPlayerName() != null) ? instance.GetPlayerName() : "")
		};
		int? playerLevel = instance.GetPlayerLevel();
		androidSdkPayRole.roleLevel = ((playerLevel.HasValue && playerLevel.Value != 0) ? playerLevel.Value.ToString() : "1");
		androidSdkPayRole.serverId = ((instance2.GetServerId() != null) ? instance2.GetServerId() : "");
		androidSdkPayRole.serverName = ((instance2.GetServerName() != null) ? instance2.GetServerName() : "");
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
