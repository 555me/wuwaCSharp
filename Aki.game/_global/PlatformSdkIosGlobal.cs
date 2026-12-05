using System;
using System.Collections.Generic;
using System.Text.Json;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Typing;
using UnrealEngine;

public class PlatformSdkIosGlobal : PlatformSdkBase
{
	private interface ISharePlatformContent
	{
		string iconUrl { get; set; }

		string platform { get; set; }
	}

	private class SharePlatformContent : ISharePlatformContent
	{
		public string iconUrl { get; set; }

		public string platform { get; set; }
	}

	private interface ISharePlatform
	{
		string KROVERSEA_SDK_KEY_DATA { get; set; }

		string KROVERSEA_SDK_KEY_REASON { get; set; }

		int KROVERSEA_SDK_KEY_RESULT { get; set; }
	}

	private class SharePlatform : ISharePlatform
	{
		public string KROVERSEA_SDK_KEY_DATA { get; set; }

		public string KROVERSEA_SDK_KEY_REASON { get; set; }

		public int KROVERSEA_SDK_KEY_RESULT { get; set; }
	}

	private class IQueryProduct
	{
		public QueryProductContent[]? products;

		public int code;

		public string msg;
	}

	private interface IQueryProductContent
	{
		string goodsId { get; set; }

		string name { get; set; }

		string desc { get; set; }

		string currency { get; set; }

		float price { get; set; }
	}

	private class QueryProductContent : IQueryProductContent
	{
		public string goodsId { get; set; }

		public string name { get; set; }

		public string desc { get; set; }

		public string currency { get; set; }

		public float price { get; set; }
	}

	private interface IUserInfo
	{
		string token { get; set; }

		string userId { get; set; }

		string userName { get; set; }

		string extendParams { get; set; }

		string channelId { get; set; }

		string idfv { get; set; }

		string jyDeviceId { get; set; }
	}

	private class UserInfo : IUserInfo
	{
		public string token { get; set; }

		public string userId { get; set; }

		public string userName { get; set; }

		public string extendParams { get; set; }

		public string channelId { get; set; }

		public string idfv { get; set; }

		public string jyDeviceId { get; set; }
	}

	private class ISdkCustomerService
	{
		public string cuid;

		public int isredot;
	}

	private const int WEBVIEWCD = 5000;

	private const int MAXREVIEWTIME = 3;

	private IUserInfo? CacheUserInfo;

	public readonly Action<string> AnnounceRedPointCallBack = (string result) =>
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
	};

	protected override void OnInit()
	{
		CurrentDid = UKuroSDKManager.GetBasicInfo().DeviceId;
		FCrashSightProxy.SetCustomData("SdkDeviceId", CurrentDid);
		FCrashSightProxy.SetCustomData("Sdkidfv", Getidfv());
		FCrashSightProxy.SetCustomData("SdkJyId", GetJyDid());
		FCrashSightProxy.SetCustomData("SdkChannelId", GetChannelId());
	}

	protected override void BindSpecialEvent()
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().AnnounceRedPointDelegate).Clear();
		UKuroSDKManager.Get().AnnounceRedPointDelegate.Add(AnnounceRedPointCallBack);
		((FMulticastScriptDelegate)UKuroSDKManager.Get().CustomerServiceResultDelegate).Clear();
		UKuroSDKManager.Get().CustomerServiceResultDelegate.Add((Action<string>)CustomerServiceResultCallBack);
	}

	public void CustomerServiceResultCallBack(string result)
	{
		ISdkCustomerService sdkCustomerService = Json.Parse<ISdkCustomerService>(result, (JsonSerializerOptions)null);
		if (sdkCustomerService != null)
		{
			CurrentCustomerShowState = sdkCustomerService.isredot > 0;
		}
		EventSystem.Instance.Emit(EEventName.SdkCustomerRedPointRefresh);
	}

	public override void OpenCustomerService(EKuroSdkOpenCustomerServerType fromType)
	{
		LoginModel instance = LoginModel.Instance;
		PlayerInfoModel instance2 = PlayerInfoModel.Instance;
		UKuroSDKManager.OpenCustomerService(JsonSerializer.Serialize(new OpenCustomerServiceParamIos
		{
			islogin = (instance.IsSdkLoggedIn() ? 1 : 0),
			from = fromType,
			RoleId = GetCustomServerRoleId(),
			RoleName = instance2.GetAccountName(),
			ServerId = instance.GetServerId(),
			ServerName = instance.GetServerName(),
			RoleLevel = instance2.GetPlayerLevel().GetValueOrDefault(),
			ExtendsInfo = GetCustomServerExtendsInfo()
		}, KuroSdkJsonOptions.Unescaped));
	}

	public override string GetChannelId()
	{
		IUserInfo cacheUserInfo = GetCacheUserInfo();
		if (cacheUserInfo != null && cacheUserInfo.channelId != null)
		{
			return cacheUserInfo?.channelId;
		}
		return "";
	}

	private string Getidfv()
	{
		IUserInfo cacheUserInfo = GetCacheUserInfo();
		if (cacheUserInfo != null && cacheUserInfo.idfv != null)
		{
			return cacheUserInfo?.idfv;
		}
		return "";
	}

	public override string GetJyDid()
	{
		IUserInfo cacheUserInfo = GetCacheUserInfo();
		if (cacheUserInfo != null && cacheUserInfo.jyDeviceId != null)
		{
			return cacheUserInfo?.jyDeviceId;
		}
		return "";
	}

	private IUserInfo GetCacheUserInfo()
	{
		if (CacheUserInfo == null)
		{
			string sdkParams = UKuroSDKManager.GetSdkParams("");
			CacheUserInfo = Json.Parse<UserInfo>(sdkParams, (JsonSerializerOptions)null);
		}
		return CacheUserInfo;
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
		UKuroSDKManager.QueryProductInfo(text);
	}

	protected override QueryProductSt[]? OnQueryProduct(string str)
	{
		string[] array = str.Split('|');
		List<QueryProductSt> list = new List<QueryProductSt>();
		if (array != null && array.Length != 0)
		{
			QueryProductContent[] array2 = Json.Parse<IQueryProduct>(array[1], (JsonSerializerOptions)null)?.products;
			if (array2 != null)
			{
				QueryProductContent[] array3 = array2;
				foreach (QueryProductContent queryProductContent in array3)
				{
					QueryProductSt queryProductSt = new QueryProductSt();
					queryProductSt.Currency = queryProductContent.currency;
					queryProductSt.GoodId = queryProductContent.goodsId;
					queryProductSt.Name = queryProductContent.name;
					queryProductSt.Desc = queryProductContent.desc;
					queryProductSt.Price = queryProductContent.price;
					list.Add(queryProductSt);
				}
			}
		}
		return list.ToArray();
	}

	protected override void OnGetSharePlatform(string str)
	{
		SharePlatform sharePlatform = Json.Parse<SharePlatform>(str, (JsonSerializerOptions)null);
		if (sharePlatform.KROVERSEA_SDK_KEY_RESULT == 0)
		{
			SharePlatformContent[] array = Json.Parse<SharePlatformContent[]>(sharePlatform.KROVERSEA_SDK_KEY_DATA, (JsonSerializerOptions)null);
			List<SharePlatformSt> shareResult = new List<SharePlatformSt>();
			if (array != null)
			{
				SharePlatformContent[] array2 = array;
				foreach (SharePlatformContent sharePlatformContent in array2)
				{
					SharePlatformSt sharePlatformSt = new SharePlatformSt();
					sharePlatformSt.IconUrl = sharePlatformContent.iconUrl;
					sharePlatformSt.PlatformId = sharePlatformContent.platform.ToString();
					shareResult.Add(sharePlatformSt);
				}
			}
			GetSharePlatformCallBackList.ForEach((Action<SharePlatformSt[]> value) =>
			{
				value(shareResult.ToArray());
			});
			GetSharePlatformCallBackList = new List<Action<SharePlatformSt[]>>();
		}
		base.OnGetSharePlatform(str);
	}

	public override void SdkPay(ISDKPayment paymentInfo)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		ISDKPayRole sdkPayRoleInfo = GetSdkPayRoleInfo();
		string paymentInfo2 = GetPaymentInfo(paymentInfo, sdkPayRoleInfo);
		UKuroSDKEventType val = (UKuroSDKEventType)8;
		UKuroSDKManager.KuroSDKEvent(ref val, paymentInfo2);
	}

	private ISDKPayRole GetSdkPayRoleInfo()
	{
		FunctionModel instance = FunctionModel.Instance;
		LoginModel instance2 = LoginModel.Instance;
		int? playerLevel = instance.GetPlayerLevel();
		return new SDKPayRole
		{
			roleId = GetRoleId(),
			roleName = (instance.GetPlayerName() ?? ""),
			roleLevel = ((playerLevel.HasValue && playerLevel.Value != 0) ? playerLevel.Value.ToString() : "1"),
			serverId = (instance2.GetServerId() ?? ""),
			serverName = (instance2.GetServerName() ?? ""),
			vipLevel = "0",
			partyName = " ",
			setBalanceLevelOne = 0,
			setBalanceLevelTwo = 0
		};
	}

	private string GetPaymentInfo(ISDKPayment payment, ISDKPayRole roleInfo)
	{
		return JsonSerializer.Serialize(new PayInfoMacIosGlobal
		{
			RoleId = roleInfo.roleId.ToString(),
			RoleName = roleInfo.roleName.ToString(),
			ServerId = roleInfo.serverId.ToString(),
			ServerName = roleInfo.serverName.ToString(),
			CpOrder = payment.cpOrderId.ToString(),
			CallbackUrl = payment.callbackUrl.ToString(),
			GamePropID = payment.product_id.ToString(),
			GoodsName = payment.goodsName.ToString(),
			GoodsDesc = payment.goodsDesc.ToString(),
			Price = payment.price.ToString(),
			GoodsCurrency = "USD",
			ExtraParams = roleInfo.roleId.ToString()
		}, KuroSdkJsonOptions.Unescaped) ?? "";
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

	public override void SetFont()
	{
		string deviceFontAsset = KuroSdkModel.Instance.GetDeviceFontAsset();
		Log.Instance.Info((ELogModule)113, (ELogAuthor)28, "SetFont", new ReadOnlySpan<(string, object)>(("fontPath", (object)deviceFontAsset)));
		UKuroSDKManager.SetFont(deviceFontAsset);
	}

	protected override void OnShareResult(int code, string platform, string msg)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("code", code);
		buffer[1] = ("platform", platform);
		buffer[2] = ("msg", msg);
		instance.Info((ELogModule)113, (ELogAuthor)28, "OnShareResult", (ReadOnlySpan<(string, object)>)buffer);
		if (code == 1)
		{
			EventSystem.Instance.Emit(EEventName.OnShareResult, p1: true);
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.OnShareResult, p1: false);
		}
	}

	public override void SdkOpenUrlWnd(string title, string url, bool isLandscape, bool transparent, bool webAccelerated = true)
	{
		if (KuroSdkController.Instance.CanUseSdk())
		{
			if (LastOpenTime != 0.0 && Time.Instance.Now - LastOpenTime <= 5000.0)
			{
				GenericPromptController.Instance.ShowPromptByCode("InDisplayCd");
				return;
			}
			LastOpenTime = Time.Instance.Now;
			OpenWebView(title, url, isLandscape, transparent, webAccelerated, string.Empty);
		}
	}

	public override void OpenExternalUrl(string url)
	{
		UKuroSDKManager.OpenDefaultWebView(url);
	}

	protected override int CurrentPlatformYearReviewTime()
	{
		return 3;
	}

	protected void KuroBindExternalLoginResult()
	{
		((FMulticastScriptDelegate)UKuroSDKManager.Get().ExternalLoginCallBack).Clear();
		UKuroSDKManager.Get().ExternalLoginCallBack.Add((Action<bool, string>)((bool result, string msg) =>
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("result", result);
			buffer[1] = ("msg", msg);
			instance.Info((ELogModule)113, (ELogAuthor)28, "ShowExternalLoginUI", (ReadOnlySpan<(string, object)>)buffer);
			if (result)
			{
				ExternalLoginState = true;
				QueryExternalAchievement();
			}
			ExternalLoginState = result;
		}));
	}

	protected override void BindExternalEvent()
	{
		KuroBindExternalLoginResult();
		KuroBindExternalAchievementWriteResult();
		KuroBindExternalAchievementQueryResult();
	}

	public override void UnlockSdkTrophy(string id)
	{
		UpdateExternalAchievementProgress(id, 100);
	}

	public void UpdateExternalAchievementProgress(string achievementName, int progress)
	{
		if (ExternalLoginState && (AchievementMap.ContainsKey(achievementName) ? AchievementMap[achievementName].Progress : 0) < 100)
		{
			Log.Instance.Info((ELogModule)113, (ELogAuthor)28, "UpdateExternalAchievementProgress", new ReadOnlySpan<(string, object)>(("achievementName", (object)achievementName)));
			SdkAchievementContentData sdkAchievementContentData = new SdkAchievementContentData();
			sdkAchievementContentData.AchievementId = achievementName;
			sdkAchievementContentData.Progress = progress;
			SdkAchievementData sdkAchievementData = new SdkAchievementData();
			sdkAchievementData.Achievements = new SdkAchievementContentData[1] { sdkAchievementContentData };
			UKuroSDKManager.WriteExternalAchievements(Json.Stringify((object)sdkAchievementData, (JsonSerializerOptions)null) ?? "");
		}
	}
}
