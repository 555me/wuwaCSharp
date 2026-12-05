using System;
using System.Collections.Generic;
using System.Text.Encodings.Web;
using System.Text.Json;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Typing;
using UnrealEngine;

public class PlatformSdkWindowsGlobal : PlatformSdkBase
{
	private const int WEBVIEWCD = 5000;

	public readonly Action<string> OnAnnounceInitCallBack = (string result) =>
	{
	};

	public readonly Action<string> AnnounceRedPointCallBack = (string result) =>
	{
		WindowsSdkRedPointContentSt windowsSdkRedPointContentSt = Json.Parse<WindowsSdkRedPointContentSt>(Json.Parse<WindowsSdkRedPointSt>(result, (JsonSerializerOptions)null).data, (JsonSerializerOptions)null);
		KuroSdkController.Instance.SetPostWebViewRedPointState(windowsSdkRedPointContentSt.showRed);
		EventSystem.Instance.Emit(EEventName.SdkPostWebViewRedPointRefresh);
	};

	public readonly Action<string> OnLoginCallBack = (string result) =>
	{
	};

	protected override void OnInit()
	{
		CurrentDid = UKuroSDKManager.GetBasicInfo().DeviceId;
		FCrashSightProxy.SetCustomData("SdkDeviceId", CurrentDid);
		FCrashSightProxy.SetCustomData("SdkChannelId", GetChannelId());
	}

	protected override void BindSpecialEvent()
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().AnnounceInitDelegate).Clear();
		UKuroSDKManager.Get().AnnounceInitDelegate.Add(OnAnnounceInitCallBack);
		((FMulticastScriptDelegate)UKuroSDKManager.Get().AnnounceRedPointDelegate).Clear();
		UKuroSDKManager.Get().AnnounceRedPointDelegate.Add(AnnounceRedPointCallBack);
		((FMulticastScriptDelegate)UKuroSDKManager.Get().CustomerServiceResultDelegate).Clear();
		UKuroSDKManager.Get().CustomerServiceResultDelegate.Add((Action<string>)CustomerServiceResultCallBack);
		((FMulticastScriptDelegate)UKuroSDKManager.Get().OnLoginDelegate).Clear();
		UKuroSDKManager.Get().OnLoginDelegate.Add(OnLoginCallBack);
	}

	public void CustomerServiceResultCallBack(string result)
	{
		WindowsSdkCustomerServiceSt windowsSdkCustomerServiceSt = Json.Parse<WindowsSdkCustomerServiceSt>(result, (JsonSerializerOptions)null);
		WindowsSdkCustomerServiceContentSt windowsSdkCustomerServiceContentSt = Json.Parse<WindowsSdkCustomerServiceContentSt>(windowsSdkCustomerServiceSt.data, (JsonSerializerOptions)null);
		if (windowsSdkCustomerServiceSt != null)
		{
			CurrentCustomerShowState = windowsSdkCustomerServiceContentSt.isreddot > 0;
		}
		EventSystem.Instance.Emit(EEventName.SdkCustomerRedPointRefresh);
	}

	public override void OpenWebView(string title, string url, bool isLandscape, bool transparent, bool webAccelerated, string identifier)
	{
		bool titlebar = transparent;
		OpenWebViewParamWindows value = new OpenWebViewParamWindows
		{
			title = title,
			url = url,
			transparent = transparent,
			titlebar = titlebar,
			innerbrowser = true,
			webAccelerated = webAccelerated,
			identifier = identifier
		};
		JsonSerializerOptions options = new JsonSerializerOptions
		{
			IncludeFields = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
		string text = JsonSerializer.Serialize(value, options);
		Log instance = Log.Instance;
		(string, object) reference = ("sdkJson", text ?? "");
		instance.Info((ELogModule)113, (ELogAuthor)28, "OpenWebView", new ReadOnlySpan<(string, object)>(in reference));
		UKuroSDKManager.OpenWebView(title, url, isLandscape, transparent, webAccelerated, identifier, text ?? "");
	}

	public override string? GetSdkOpenUrlWndInfo(string title, string url)
	{
		OpenSdkUrlWndParamWindows value = new OpenSdkUrlWndParamWindows
		{
			title = title,
			url = url
		};
		JsonSerializerOptions options = new JsonSerializerOptions
		{
			IncludeFields = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
		string text = JsonSerializer.Serialize(value, options);
		Log instance = Log.Instance;
		(string, object) reference = ("sdkJson", text ?? "");
		instance.Info((ELogModule)113, (ELogAuthor)28, "SdkJson", new ReadOnlySpan<(string, object)>(in reference));
		return text;
	}

	public override void SdkExit()
	{
		KuroApplication.ExitWithReason(false, "SdkExit");
	}

	public override void InitializePostWebView()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		string currentSelectServerId = GetCurrentSelectServerId();
		InitializePostWebViewParam initializePostWebViewParam = new InitializePostWebViewParam();
		initializePostWebViewParam.language = LanguageSystem.Instance.PackageLanguage;
		initializePostWebViewParam.cdn = new string[1] { PublicUtil.Instance.GetNoticeBaseUrl() + "/gamenotice/" + PublicUtil.Instance.GetGameId() + "/" };
		initializePostWebViewParam.serverId = currentSelectServerId;
		string text = Json.Stringify((object)initializePostWebViewParam, (JsonSerializerOptions)null);
		Log.Instance.Info((ELogModule)113, (ELogAuthor)28, "初始化公告", new ReadOnlySpan<(string, object)>(("json", (object)text)));
		UKuroSDKEventType val = (UKuroSDKEventType)10;
		UKuroSDKManager.KuroSDKEvent(ref val, text);
	}

	public override void SdkPay(ISDKPayment paymentInfo)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (KuroSdkController.Instance.CanUseSdk())
		{
			ISDKPayRole sdkPayRoleInfo = KuroSdkControllerTool.GetSdkPayRoleInfo();
			string paymentInfo2 = GetPaymentInfo(paymentInfo, sdkPayRoleInfo);
			UKuroSDKEventType val = (UKuroSDKEventType)8;
			UKuroSDKManager.KuroSDKEvent(ref val, paymentInfo2);
		}
	}

	private string GetPaymentInfo(ISDKPayment payment, ISDKPayRole roleInfo)
	{
		return JsonSerializer.Serialize(new PayInfoWindowsGlobal
		{
			roleId = roleInfo.roleId.ToString(),
			roleName = roleInfo.roleName.ToString(),
			serverId = roleInfo.serverId.ToString(),
			serverName = roleInfo.serverName.ToString(),
			cpOrder = payment.cpOrderId.ToString(),
			callbackUrl = payment.callbackUrl.ToString(),
			goodsId = payment.product_id.ToString(),
			productName = payment.goodsName.ToString(),
			goodsDesc = payment.goodsDesc.ToString(),
			currencyType = "USD",
			customMsg = roleInfo.roleId.ToString(),
			price = payment.price.ToString()
		}, KuroSdkJsonOptions.Unescaped);
	}

	public override void OpenCustomerService(EKuroSdkOpenCustomerServerType fromType)
	{
		LoginModel instance = LoginModel.Instance;
		UKuroSDKManager.OpenCustomerService(JsonSerializer.Serialize(new OpenCustomerServiceParamWindows
		{
			islogin = instance.IsSdkLoggedIn(),
			from = fromType,
			roleId = GetCustomServerRoleId(),
			extendsInfo = GetCustomServerExtendsInfo()
		}, KuroSdkJsonOptions.Unescaped));
	}

	public override void SdkSelectRole()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)113, (ELogAuthor)28, "上报选择角色", default(ReadOnlySpan<(string, object)>));
		if (KuroSdkController.Instance.CanUseSdk())
		{
			string roleInfo = GetRoleInfo();
			UKuroSDKEventType val = (UKuroSDKEventType)2;
			UKuroSDKManager.KuroSDKEvent(ref val, roleInfo);
		}
	}

	public override void SdkCreateRole()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)113, (ELogAuthor)28, "上报创建新角色", default(ReadOnlySpan<(string, object)>));
		if (KuroSdkController.Instance.CanUseSdk())
		{
			string createRoleInfo = GetCreateRoleInfo();
			UKuroSDKEventType val = (UKuroSDKEventType)3;
			UKuroSDKManager.KuroSDKEvent(ref val, createRoleInfo);
		}
	}

	public override void SdkLevelUpRole()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)113, (ELogAuthor)28, "上报角色升级", default(ReadOnlySpan<(string, object)>));
		if (KuroSdkController.Instance.CanUseSdk())
		{
			string roleInfo = GetRoleInfo();
			UKuroSDKEventType val = (UKuroSDKEventType)4;
			UKuroSDKManager.KuroSDKEvent(ref val, roleInfo);
		}
	}

	private string GetCreateRoleInfo()
	{
		LoginModel instance = LoginModel.Instance;
		RoleInfoWindows value = new RoleInfoWindows
		{
			roleId = GetRoleId(),
			roleName = (instance.GetPlayerName() ?? ""),
			serverId = (instance.GetServerId() ?? ""),
			serverName = (instance.GetServerName() ?? ""),
			roleLevel = "1",
			vipLevel = "0",
			partyName = " ",
			roleCreateTime = ((instance.GetCreatePlayerTime() != 0.0) ? instance.GetCreatePlayerTime().ToString() : ""),
			setBalanceLevelOne = "0",
			setBalanceLevelTwo = "0",
			setSumPay = "0"
		};
		JsonSerializerOptions options = new JsonSerializerOptions
		{
			IncludeFields = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
		return JsonSerializer.Serialize(value, options);
	}

	private string GetRoleInfo()
	{
		FunctionModel instance = FunctionModel.Instance;
		LoginModel instance2 = LoginModel.Instance;
		RoleInfoWindows roleInfoWindows = new RoleInfoWindows
		{
			roleId = GetRoleId(),
			roleName = (instance.GetPlayerName() ?? ""),
			serverId = (instance2.GetServerId() ?? ""),
			serverName = (instance2.GetServerName() ?? "")
		};
		int? playerLevel = instance.GetPlayerLevel();
		roleInfoWindows.roleLevel = ((playerLevel.HasValue && playerLevel.Value != 0) ? playerLevel.Value.ToString() : "1");
		roleInfoWindows.vipLevel = "0";
		roleInfoWindows.partyName = " ";
		roleInfoWindows.roleCreateTime = "";
		roleInfoWindows.setBalanceLevelOne = instance.GetPlayerCashCoin();
		roleInfoWindows.setBalanceLevelTwo = "0";
		roleInfoWindows.setSumPay = "0";
		JsonSerializerOptions options = new JsonSerializerOptions
		{
			IncludeFields = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
		return JsonSerializer.Serialize(roleInfoWindows, options);
	}

	public override void OpenUserCenter()
	{
		UKuroSDKManager.BindAccount();
	}

	public override void QueryProduct(string[] productList, string channelId)
	{
		string text = "";
		int num = productList.Length;
		for (int i = 0; i < num; i++)
		{
			text += productList[i];
			if (i != num - 1)
			{
				text += ",";
			}
		}
		UKuroSDKManager.QueryProductInfo(Json.Stringify((object)new QueryProductInfoParamWindows
		{
			goodsIds = text,
			payChannel = channelId
		}, (JsonSerializerOptions)null) ?? "");
	}

	protected override QueryProductSt[]? OnQueryProduct(string str)
	{
		WindowsSdkQueryProductSt windowsSdkQueryProductSt = Json.Parse<WindowsSdkQueryProductSt>(str, (JsonSerializerOptions)null);
		List<QueryProductSt> list = new List<QueryProductSt>();
		if (windowsSdkQueryProductSt?.data != null)
		{
			WindowsSdkProductContentSt[] data = windowsSdkQueryProductSt.data;
			foreach (WindowsSdkProductContentSt windowsSdkProductContentSt in data)
			{
				QueryProductSt queryProductSt = new QueryProductSt();
				queryProductSt.ChannelGoodId = windowsSdkProductContentSt.channelGoodsId;
				queryProductSt.Currency = windowsSdkProductContentSt.currency;
				queryProductSt.CurrencyCode = windowsSdkProductContentSt.currencyCode;
				queryProductSt.GoodId = windowsSdkProductContentSt.goodsId;
				queryProductSt.Name = windowsSdkProductContentSt.name;
				queryProductSt.Price = windowsSdkProductContentSt.price;
				list.Add(queryProductSt);
			}
		}
		return list.ToArray();
	}

	public override void SetFont()
	{
		SetFontParamWindows setFontParamWindows = new SetFontParamWindows();
		string currentFontName = KuroSdkModel.Instance.GetCurrentFontName();
		setFontParamWindows.name = currentFontName;
		setFontParamWindows.path = string.Concat(str2: KuroSdkModel.Instance.GetDeviceFontAsset(), str0: UBlueprintPathsLibrary.RootDir(), str1: "Client/Binaries/Win64/ThirdParty/KrPcSdk_Global/");
		JsonSerializerOptions options = new JsonSerializerOptions
		{
			IncludeFields = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};
		string text = JsonSerializer.Serialize(setFontParamWindows, options);
		Log.Instance.Info((ELogModule)113, (ELogAuthor)28, "SetFont", new ReadOnlySpan<(string, object)>(("data", (object)text)));
		UKuroSDKManager.SetFont(text);
	}

	public override string GetChannelId()
	{
		return UKuroSDKManager.GetSdkParams("channel_id");
	}

	public override string GetChannelName()
	{
		return UKuroSDKManager.GetSdkParams("channel_name");
	}

	public override string GetGameId()
	{
		return UKuroSDKManager.GetSdkParams("project_id");
	}

	public override string GetDid()
	{
		return UKuroSDKManager.GetSdkParams("did");
	}

	public override string GetAccessToken()
	{
		return UKuroSDKManager.GetSdkParams("token");
	}

	public override void SdkOpenUrlWnd(string title, string url, bool isLandscape, bool transparent, bool webAccelerated = true)
	{
		if (LastOpenTime != 0.0 && Time.Instance.Now - LastOpenTime <= 5000.0)
		{
			GenericPromptController.Instance.ShowPromptByCode("InDisplayCd");
			return;
		}
		LastOpenTime = Time.Instance.Now;
		OpenWebView(title, url, isLandscape, transparent, webAccelerated, string.Empty);
	}

	public override bool GetProtocolState()
	{
		return true;
	}

	protected override void OnPaymentCallBack(FPaymentStruct payment, string strResult, Action<bool, string> paymentFunction)
	{
		WindowsPaymentSt windowsPaymentSt = Json.Parse<WindowsPaymentSt>(strResult, (JsonSerializerOptions)null);
		bool arg = false;
		if (windowsPaymentSt != null && windowsPaymentSt.error == 0)
		{
			arg = true;
			Log.Instance.Info((ELogModule)113, (ELogAuthor)28, "OnPaymentCallBack Windows Success", default(ReadOnlySpan<(string, object)>));
		}
		paymentFunction(arg, strResult);
	}
}
