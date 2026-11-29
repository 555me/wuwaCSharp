using System;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Platform.PlatformSdk;
using UnrealEngine;

namespace CSharpScript.Launcher.HotPatchKuroSdk;

public class LauncherSdk : IStaticVariableResetter
{
	private static LauncherSdkBase? LauncherSdkInstance;

	static LauncherSdk()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}

	public static bool canUseSdk()
	{
		if (!PlatformSdkManagerNew.Instance.IsSdkOn && UKuroStaticLibrary.IsModuleLoaded("KuroSDK"))
		{
			return BaseConfigController.Instance.GetPublicValue("UseSDK") == "1";
		}
		return false;
	}

	public static LauncherSdkBase Get()
	{
		CSharpScript.Launcher.Platform.Platform instance = CSharpScript.Launcher.Platform.Platform.Instance;
		if (LauncherSdkInstance != null)
		{
			return LauncherSdkInstance;
		}
		if (!canUseSdk())
		{
			LauncherSdkInstance = new LauncherSdkBase();
		}
		else if (instance.IsAndroidPlatform())
		{
			LauncherSdkInstance = new LauncherSdkAndroid();
		}
		else if (instance.IsIOSPlatform())
		{
			LauncherSdkInstance = new LauncherSdkIosGlobal();
		}
		else if (instance.IsOpenHarmonyPlatform())
		{
			LauncherSdkInstance = new LauncherSdkOpenHarmony();
		}
		else if (instance.IsWindowsOnlyPlatform())
		{
			if (instance.CloudGamePlatform == ECloudGamePlatform.Android.ToEnumString() || instance.CloudGamePlatform == ECloudGamePlatform.IOS.ToEnumString() || instance.CloudGamePlatform == ECloudGamePlatform.Mac.ToEnumString() || instance.CloudGamePlatform == ECloudGamePlatform.Windows.ToEnumString())
			{
				LauncherSdkInstance = new LauncherSdkCloud();
			}
			else
			{
				LauncherSdkInstance = (IsGlobalSdk() ? ((LauncherSdkBase)new LauncherSdkWindowsGlobal()) : ((LauncherSdkBase)new LauncherSdkWindows()));
			}
		}
		else if (instance.IsMacPlatform())
		{
			LauncherSdkInstance = new LauncherSdkMacGlobal();
		}
		else if (instance.IsXboxPlatform())
		{
			LauncherSdkInstance = new LauncherSdkXboxGlobal();
		}
		if (LauncherSdkInstance == null)
		{
			LauncherLog.Instance.Error("LauncherSdkInstance is undefined", default(ReadOnlySpan<(string, object)>));
			LauncherSdkInstance = new LauncherSdkBase();
		}
		return LauncherSdkInstance;
	}

	public static void Init()
	{
		Get().Init();
	}

	public static bool IsGlobalSdk()
	{
		if (!(BaseConfigController.Instance.GetPublicValue("SdkArea") != "CN"))
		{
			if (PlatformSdkManagerNew.Instance.IsSdkOn)
			{
				return PlatformSdkConfig.Instance.IsGlobal;
			}
			return false;
		}
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LauncherSdkInstance?.ClearFoldStateChangeCallback();
		LauncherSdkInstance = null;
	}
}
