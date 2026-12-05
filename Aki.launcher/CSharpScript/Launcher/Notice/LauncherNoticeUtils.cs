using System;
using System.Collections.Generic;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.HotPatchKuroSdk;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Platform.PlatformSdk;
using CSharpScript.Launcher.Util;
using UnrealEngine;

namespace CSharpScript.Launcher.Notice;

public class LauncherNoticeUtils : Singleton
{
	public bool HasNoticeAutoOpened;

	public int NoticeOpenDownloadSizeThreshold = 500;

	private static LauncherNoticeUtils? _instance;

	public static LauncherNoticeUtils Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LauncherNoticeUtils();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void OpenNotice(string? logMsg = null)
	{
		if ((!CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGame() || !CloudGameManagerLauncher.Instance.IsPreLaunch) && !CSharpScript.Launcher.Platform.Platform.Instance.IsXboxPlatform() && !CSharpScript.Launcher.Platform.Platform.Instance.IsPs5Platform() && !HasNoticeAutoOpened)
		{
			if (logMsg != null)
			{
				LauncherLog.Instance.Info("热更公告日志: " + logMsg, default(ReadOnlySpan<(string, object)>));
			}
			OpenNoticeImp();
			HasNoticeAutoOpened = true;
		}
	}

	public void CloseNotice(string reason)
	{
		LauncherSdk.Get().CloseWebView(reason);
	}

	public void OpenNoticeByUser()
	{
		OpenNoticeImp();
	}

	public bool CheckGrayBoxHit()
	{
		return true;
	}

	private void OpenNoticeImp()
	{
		if (CheckGrayBoxHit())
		{
			string noticeUrl = GetNoticeUrl();
			if (CanUseSdk())
			{
				LauncherLog.Instance.Info("热更阶段打开公告 - sdk旧", ("Url", (object)noticeUrl));
				SdkOpenNotice(noticeUrl);
			}
			else if (PlatformSdkManagerNew.Instance.IsSdkOn)
			{
				LauncherLog.Instance.Info("热更阶段打开公告 - sdk新", ("Url", (object)noticeUrl));
				PlatformSdkManagerNew.Instance.GetPlatformSdk().OpenWebView(noticeUrl);
			}
			else
			{
				LauncherLog.Instance.Info("热更阶段打开公告 - 无sdk", ("Url", (object)noticeUrl));
				PlatformSdkManagerNew.Instance.GetPlatformSdk().OpenExternalUrl(noticeUrl);
			}
		}
	}

	private void SdkOpenNotice(string url)
	{
		LauncherSdkBase launcherSdkBase = LauncherSdk.Get();
		launcherSdkBase.SetFont();
		launcherSdkBase.OpenUrl("", url, isLandscape: true, transparent: true, webAccelerated: true);
	}

	public string GetNoticeUrl()
	{
		string noticePreUrl = GetNoticePreUrl();
		string serverId = GetServerId();
		string value = LauncherLanguageLib.Instance.PackageLanguage ?? "";
		string deviceId = GetDeviceId();
		string value2 = "1000000000";
		string value3 = (IsGlobalSdk() ? "global" : "cn");
		string gameId = GetGameId();
		string channelId = GetChannelId();
		string platformStr = GetPlatformStr();
		string value4 = "before_login";
		return $"{noticePreUrl}?server_id={serverId}&role_id={value2}&user_id={value4}&game_id={gameId}&svr_area={value3}&did={deviceId}&channel={channelId}&platform={platformStr}&lang={value}";
	}

	private bool CanUseSdk()
	{
		if (!PlatformSdkManagerNew.Instance.IsSdkOn && UKuroStaticLibrary.IsModuleLoaded("KuroSDK"))
		{
			return BaseConfigController.Instance.GetPublicValue("UseSDK") == "1";
		}
		return false;
	}

	private bool IsGlobalSdk()
	{
		return BaseConfigController.Instance.GetPublicValue("SdkArea") != "CN";
	}

	private string GetDefaultServerId()
	{
		if (!IsGlobalSdk())
		{
			return "76402e5b20be2c39f095a152090afddc";
		}
		return "86d52186155b148b5c138ceb41be9650";
	}

	private string GetServerId()
	{
		List<ILoginServersData> list = BaseConfigController.Instance.GetCdnReturnConfigInfo()?.LoginServers;
		if (list == null || list.Count == 0)
		{
			return GetDefaultServerId();
		}
		return list[0].id ?? GetDefaultServerId();
	}

	private string GetGameId()
	{
		if (!IsGlobalSdk())
		{
			return "G152";
		}
		return "G153";
	}

	private string GetNoticePreUrl()
	{
		if (!IsGlobalSdk())
		{
			return "https://aki-gm-resources.aki-game.com/aki/announcement/index.html";
		}
		return "https://aki-gm-resources-oversea.aki-game.net/aki/announcement/index.html";
	}

	private string GetDeviceId()
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			return PlatformSdkManagerNew.Instance.GetPlatformSdk().GetDeviceId();
		}
		if (CanUseSdk())
		{
			return UKuroSDKManager.GetBasicInfo().DeviceId ?? "";
		}
		return "";
	}

	private string GetChannelId()
	{
		if (PlatformSdkManagerNew.Instance.IsSdkOn)
		{
			return PlatformSdkManagerNew.Instance.GetPlatformSdk().GetChannelId();
		}
		if (CanUseSdk())
		{
			return LauncherSdk.Get().GetChannelId();
		}
		return "";
	}

	private string GetPlatformStr()
	{
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsAndroidPlatform())
		{
			return "Android";
		}
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsIOSPlatform())
		{
			return "iOS";
		}
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsMacPlatform())
		{
			return "Mac";
		}
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsPs5Platform())
		{
			return "PS5";
		}
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsXSXPlatform())
		{
			return "XSX";
		}
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsWinGDKPlatform())
		{
			return "WinGDK";
		}
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsOpenHarmonyPlatform())
		{
			return "OpenHarmony";
		}
		return "PC";
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LauncherNoticeUtils? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LauncherNoticeUtils()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
