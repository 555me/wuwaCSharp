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

public class PlatformSdkAndroidGlobal : PlatformSdkBase
{
	private class AndroidSdkRePointSt
	{
		public bool showRed;
	}

	private class IQueryProduct
	{
		public string goodsId { get; set; }

		public string name { get; set; }

		public string desc { get; set; }

		public string currency { get; set; }

		public float price { get; set; }
	}

	private class ISharePlatformSt
	{
		public string data = "";
	}

	private interface ISharePlatform
	{
		int platform { get; set; }

		string iconUrl { get; set; }
	}

	private class SharePlatform : ISharePlatform
	{
		public int platform { get; set; }

		public string iconUrl { get; set; }
	}

	private class GooglePlayEventData
	{
		public string eventName = "";

		public Dictionary<string, int> properties = new Dictionary<string, int>();
	}

	private class GooglePlayRecordEventsParams
	{
		public List<GooglePlayEventData> events = new List<GooglePlayEventData>();
	}

	private class GooglePlayRecordEventsRequest
	{
		public string func = "recordEvents";

		public GooglePlayRecordEventsParams @params = new GooglePlayRecordEventsParams();
	}

	private class GooglePlayRecordUploadRequest
	{
		public string func = "requestEventsUpload";
	}

	private const int WEBVIEWCD = 5000;

	private const int GETINFODELAY = 10000;

	private const int MAXREVIEWTIME = 1;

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

	protected override QueryProductSt[]? OnQueryProduct(string str)
	{
		string[] array = str.Split('|');
		List<QueryProductSt> list = new List<QueryProductSt>();
		if (array != null && array.Length > 1 && array[0] == "success")
		{
			IQueryProduct[] array2 = Json.Parse<IQueryProduct[]>(array[1], (JsonSerializerOptions)null);
			if (array2 != null)
			{
				IQueryProduct[] array3 = array2;
				foreach (IQueryProduct queryProduct in array3)
				{
					QueryProductSt queryProductSt = new QueryProductSt();
					queryProductSt.Currency = queryProduct.currency;
					queryProductSt.GoodId = queryProduct.goodsId;
					queryProductSt.Name = queryProduct.name;
					queryProductSt.Desc = queryProduct.desc;
					queryProductSt.Price = queryProduct.price;
					list.Add(queryProductSt);
				}
			}
		}
		return list.ToArray();
	}

	protected override void OnGetSharePlatform(string str)
	{
		SharePlatform[] array = Json.Parse<SharePlatform[]>(Json.Parse<ISharePlatformSt>(str, (JsonSerializerOptions)null).data, (JsonSerializerOptions)null);
		List<SharePlatformSt> shareResult = new List<SharePlatformSt>();
		if (array != null)
		{
			SharePlatform[] array2 = array;
			foreach (SharePlatform sharePlatform in array2)
			{
				SharePlatformSt sharePlatformSt = new SharePlatformSt();
				sharePlatformSt.IconUrl = sharePlatform.iconUrl;
				sharePlatformSt.PlatformId = sharePlatform.platform.ToString();
				shareResult.Add(sharePlatformSt);
			}
		}
		GetSharePlatformCallBackList.ForEach((Action<SharePlatformSt[]> value) =>
		{
			value(shareResult.ToArray());
		});
		GetSharePlatformCallBackList.Clear();
		base.OnGetSharePlatform(str);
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

	public override string GetChannelName()
	{
		return GetSdkParamData("channelName");
	}

	public override string GetDid()
	{
		return GetSdkParamData("did");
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
		UKuroSDKManager.SetFont(JsonSerializer.Serialize(setFontParamAndroid, KuroSdkJsonOptions.Unescaped));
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
		UKuroSDKManager.QueryProductInfo(Json.Stringify((object)new QueryProductInfoParamAndroid
		{
			GoodIdList = text,
			ChannelId = channelId
		}, (JsonSerializerOptions)null));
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
			RoleName = (instance.GetPlayerName() ?? ""),
			ServerId = (instance.GetServerId() ?? ""),
			ServerName = (instance.GetServerName() ?? ""),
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
			currency = "USD",
			extraParams = roleInfo.roleId.ToString()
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

	protected override int CurrentPlatformYearReviewTime()
	{
		return 1;
	}

	public override void UnlockSdkTrophy(string id)
	{
		UKuroSDKManager.CallPlugin(Json.Stringify((object)new GPUnlockAchievementData
		{
			func = "unlock",
			@params = new GPUnlockAchievementDataParams
			{
				achievement = id
			}
		}, (JsonSerializerOptions)null));
	}

	public override void RecordEvents(List<SdkEventData> events)
	{
		if (events.Count == 0)
		{
			Log.Instance.Warn((ELogModule)116, (ELogAuthor)28, "游戏统计事件无效，取消整批上报 events.Count", default(ReadOnlySpan<(string, object)>));
			return;
		}
		GooglePlayRecordEventsRequest googlePlayRecordEventsRequest = new GooglePlayRecordEventsRequest();
		foreach (SdkEventData @event in events)
		{
			if (@event == null || string.IsNullOrWhiteSpace(@event.EventName) || @event.Properties == null || @event.Properties.Count == 0)
			{
				Log.Instance.Warn((ELogModule)116, (ELogAuthor)28, "游戏统计事件无效，取消整批上报", default(ReadOnlySpan<(string, object)>));
				return;
			}
			foreach (var (value, num2) in @event.Properties)
			{
				if (string.IsNullOrWhiteSpace(value) || num2 < 0)
				{
					Log.Instance.Warn((ELogModule)116, (ELogAuthor)28, "游戏统计事件属性无效，取消整批上报", default(ReadOnlySpan<(string, object)>));
					return;
				}
			}
			googlePlayRecordEventsRequest.@params.events.Add(new GooglePlayEventData
			{
				eventName = @event.EventName,
				properties = new Dictionary<string, int>(@event.Properties)
			});
		}
		string text2 = Json.Stringify((object)googlePlayRecordEventsRequest, (JsonSerializerOptions)null);
		if (!string.IsNullOrEmpty(text2))
		{
			UKuroSDKManager.CallPlugin(text2);
			UKuroSDKManager.CallPlugin(Json.Stringify((object)new GooglePlayRecordUploadRequest(), (JsonSerializerOptions)null));
			Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "RecordEvents", new ReadOnlySpan<(string, object)>(("json", (object)text2)));
		}
	}
}
