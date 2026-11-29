using System;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Platform;
using CSharpScript.Typing;
using UnrealEngine;

namespace CSharpScript.Launcher.Update;

public class AppUtil
{
	private const string PIONEER_APP_TAG = "Pioneer";

	public static void SetWorldContext(UObject worldContext)
	{
	}

	public static void QuitGame(string reason = "")
	{
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsPs5Platform())
		{
			LauncherLog.Instance.Error("Ps平台不允许主动退出", default(ReadOnlySpan<(string, object)>));
		}
		else if (CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGameRunningHotPatch())
		{
			KuroApplication.ExitWithCode(isForce: false, reason, 1);
		}
		else
		{
			KuroApplication.ExitWithReason(isForce: false, reason);
		}
	}

	public static void QuitGameOnPatchSuccess(string reason = "", bool hasUpdate = true)
	{
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGameRunningHotPatch())
		{
			int num = ((!hasUpdate) ? 2 : 0);
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("reason", reason);
			buffer[1] = ("hasUpdate", hasUpdate);
			buffer[2] = ("exitCode", num);
			instance.Info("[ExitCode] QuitGameOnPatchSuccess", buffer);
			KuroApplication.ExitWithCode(isForce: false, reason, num);
		}
	}

	public static ENetworkType GetNetworkConnectionType()
	{
		string text = KuroApplication.IniPlatformName();
		if (text != "Android" && text != "IOS" && text != "OpenHarmony")
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("platform", text);
			buffer[1] = ("networkType", ENetworkType.Ethernet);
			instance.Info("当前非安卓、鸿蒙、ios平台, 网络类型无法判断, 默认Ethernet", buffer);
			return ENetworkType.Ethernet;
		}
		return (ENetworkType)UKuroLauncherLibrary.GetNetworkConnectionType();
	}

	public static bool IsPioneerApp()
	{
		return BaseConfigController.Instance.GetPublicValue("AppTag") == "Pioneer";
	}

	public static string GetAppVersion()
	{
		return UKuroLauncherLibrary.GetAppVersion();
	}
}
