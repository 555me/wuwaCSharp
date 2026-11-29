using System;
using System.Collections.Generic;
using System.Text.Json;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Typing;
using UnrealEngine;

public class PlatformSdkIos : PlatformSdkBase
{
	public interface ISharePlatform
	{
		string KRMAINLAND_SDK_EVENT_KEY_DATA { get; set; }

		int KRMAINLAND_SDK_EVENT_KEY_RESULT { get; set; }
	}

	public class SharePlatform : ISharePlatform
	{
		public string KRMAINLAND_SDK_EVENT_KEY_DATA { get; set; }

		public int KRMAINLAND_SDK_EVENT_KEY_RESULT { get; set; }
	}

	public interface ISharePlatformContent
	{
		string iconUrl { get; set; }

		string platform { get; set; }
	}

	public class SharePlatformContent : ISharePlatformContent
	{
		public string iconUrl { get; set; }

		public string platform { get; set; }
	}

	public interface IShareResult
	{
		bool KRMAINLAND_SDK_EVENT_KEY_RESULT { get; set; }

		string KRMAINLAND_SDK_EVENT_KEY_REASON { get; set; }
	}

	public class ShareResult : IShareResult
	{
		public bool KRMAINLAND_SDK_EVENT_KEY_RESULT { get; set; }

		public string KRMAINLAND_SDK_EVENT_KEY_REASON { get; set; }
	}

	public class ISdkCustomerService
	{
		public string cuid;

		public int isredot;
	}

	private const int MAXREVIEWTIME = 3;

	private readonly Dictionary<string, string> SdkParamCacheMap = new Dictionary<string, string>();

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
		if (KuroSdkController.Instance.CanUseSdk() && UKuroLauncherLibrary.IsFirstIntoLauncher())
		{
			UKuroSDKManager.PostSplashScreenEndSuccess();
		}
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
		return GetSdkParamData("channelId");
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

	protected override void OnGetSharePlatform(string str)
	{
		SharePlatform sharePlatform = Json.Parse<SharePlatform>(str, (JsonSerializerOptions)null);
		if (sharePlatform.KRMAINLAND_SDK_EVENT_KEY_RESULT == 0)
		{
			SharePlatformContent[] array = Json.Parse<SharePlatformContent[]>(sharePlatform.KRMAINLAND_SDK_EVENT_KEY_DATA, (JsonSerializerOptions)null);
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

	public override void SetFont()
	{
		string deviceFontAsset = KuroSdkModel.Instance.GetDeviceFontAsset();
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "SetFont", new ReadOnlySpan<(string, object)>(("fontPath", (object)deviceFontAsset)));
		UKuroSDKManager.SetFont(deviceFontAsset);
	}

	protected override void OnShareResult(int code, string jsonStr, string msg)
	{
		string text = jsonStr.Replace("\n", "").Replace(" ", "");
		ShareResult shareResult = Json.Parse<ShareResult>(text, (JsonSerializerOptions)null);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("code", code);
		buffer[1] = ("platform", jsonStr);
		buffer[2] = ("finalMsg", text);
		buffer[3] = ("shareResult", shareResult);
		instance.Info((ELogModule)116, (ELogAuthor)28, "OnShareResult", (ReadOnlySpan<(string, object)>)buffer);
		if (shareResult != null && shareResult.KRMAINLAND_SDK_EVENT_KEY_RESULT)
		{
			EventSystem.Instance.Emit(EEventName.OnShareResult, p1: true);
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.OnShareResult, p1: false);
		}
	}

	private string Getidfv()
	{
		return GetSdkParamData("idfv");
	}

	public override string GetJyDid()
	{
		return GetSdkParamData("jyDeviceId");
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
		string text = (SdkParamCacheMap.ContainsKey(needParam) ? SdkParamCacheMap[needParam] : null);
		if (text != null && !StringUtils.IsEmpty(text))
		{
			return text;
		}
		return "";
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
			instance.Info((ELogModule)116, (ELogAuthor)28, "ShowExternalLoginUI", (ReadOnlySpan<(string, object)>)buffer);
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
			Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "UpdateExternalAchievementProgress", new ReadOnlySpan<(string, object)>(("achievementName", (object)achievementName)));
			SdkAchievementContentData sdkAchievementContentData = new SdkAchievementContentData();
			sdkAchievementContentData.AchievementId = achievementName;
			sdkAchievementContentData.Progress = progress;
			SdkAchievementData sdkAchievementData = new SdkAchievementData();
			sdkAchievementData.Achievements = new SdkAchievementContentData[1] { sdkAchievementContentData };
			UKuroSDKManager.WriteExternalAchievements(Json.Stringify((object)sdkAchievementData, (JsonSerializerOptions)null) ?? "");
		}
	}
}
