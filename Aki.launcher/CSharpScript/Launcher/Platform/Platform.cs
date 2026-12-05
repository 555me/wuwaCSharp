using System;
using CSharpScript.Launcher.HotPatchKuroSdk;
using CSharpScript.Typing;
using UnrealEngine;

namespace CSharpScript.Launcher.Platform;

public class Platform : Singleton
{
	private bool IsInitialized;

	private EPlatformType TypeInternal;

	private bool IsCloudGameInternal;

	private bool IsCloudGameHotPatch;

	private string CloudGamePlatformInternal = "";

	private bool IsFakeCloudGameInternal;

	private static Platform? _instance;

	public EPlatformType Type
	{
		get
		{
			if (!IsInitialized)
			{
				LauncherLog.Instance.Debug("[PlatformSdkNew]平台类型未初始化,初始化平台信息", default(ReadOnlySpan<(string, object)>));
				Initialize();
			}
			return TypeInternal;
		}
	}

	public bool IsFakeCloudGame
	{
		set
		{
			IsFakeCloudGameInternal = value;
		}
	}

	public string CloudGamePlatform
	{
		get
		{
			if (IsFakeCloudGameInternal)
			{
				return ECloudGamePlatform.Windows.ToEnumString();
			}
			return CloudGamePlatformInternal;
		}
		set
		{
			CloudGamePlatformInternal = value;
		}
	}

	public static Platform Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new Platform();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool IsAndroidPlatform()
	{
		return Type == EPlatformType.Android;
	}

	public bool IsIOSPlatform()
	{
		return Type == EPlatformType.IOS;
	}

	public bool IsMacPlatform()
	{
		return Type == EPlatformType.Mac;
	}

	public bool IsPs5Platform()
	{
		return Type == EPlatformType.PS5;
	}

	public bool IsXSXPlatform()
	{
		return Type == EPlatformType.XSX;
	}

	public bool IsWinGDKPlatform()
	{
		return Type == EPlatformType.WinGDK;
	}

	public bool IsOpenHarmonyPlatform()
	{
		return Type == EPlatformType.OpenHarmony;
	}

	public bool IsXboxPlatform()
	{
		if (Type != EPlatformType.XboxOne && Type != EPlatformType.XSX)
		{
			return Type == EPlatformType.WinGDK;
		}
		return true;
	}

	public bool IsHomeConsolePlatform()
	{
		if (!IsPs5Platform())
		{
			return IsXboxPlatform();
		}
		return true;
	}

	public bool IsWindowsPlatform()
	{
		if (Type != EPlatformType.Windows)
		{
			return IsWinGDKPlatform();
		}
		return true;
	}

	public bool IsWindowsOnlyPlatform()
	{
		return Type == EPlatformType.Windows;
	}

	public bool IsPcOrGamepadPlatform()
	{
		if (!IsPcPlatform())
		{
			return IsGamepadPlatform();
		}
		return true;
	}

	public bool IsPcPlatform()
	{
		if (Type != EPlatformType.Windows && Type != EPlatformType.Mac && Type != EPlatformType.Linux)
		{
			return Type == EPlatformType.WinGDK;
		}
		return true;
	}

	public bool IsMobilePlatform()
	{
		if (Type != EPlatformType.IOS && Type != EPlatformType.Android)
		{
			return Type == EPlatformType.OpenHarmony;
		}
		return true;
	}

	public bool IsCloudGame()
	{
		if (IsFakeCloudGameInternal)
		{
			return true;
		}
		return IsCloudGameInternal;
	}

	public bool IsCloudGameRunningHotPatch()
	{
		return IsCloudGameHotPatch;
	}

	public bool IsHuaWeiDevice()
	{
		return UKuroStaticLibrary.GetVendorInfo().ToUpper().Contains("HUAWEI");
	}

	public bool IsHonorDevice()
	{
		return UKuroStaticLibrary.GetVendorInfo().ToUpper().Contains("HONOR");
	}

	public bool IsRedMagicDeviceLow()
	{
		string mobileDeviceModel = UKuroRenderingRuntimeBPPluginBPLibrary.GetMobileDeviceModel();
		if (!mobileDeviceModel.Contains("NX789J") && !mobileDeviceModel.Contains("NP05J") && !mobileDeviceModel.Contains("NX799J") && !mobileDeviceModel.Contains("NX809J"))
		{
			return mobileDeviceModel.Contains("NP06J");
		}
		return true;
	}

	public bool IsRedMagicDeviceHigh()
	{
		return false;
	}

	public bool IsRedMagicDevice()
	{
		if (!IsRedMagicDeviceLow())
		{
			return IsRedMagicDeviceHigh();
		}
		return true;
	}

	public bool IsFoldingScreen()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (IsOpenHarmonyPlatform())
		{
			LauncherSdkBase launcherSdkBase = LauncherSdk.Get();
			if (launcherSdkBase.IsFoldableScreen())
			{
				return !launcherSdkBase.IsScreenFolded();
			}
			return false;
		}
		FVector2D androidRawResolution = UKuroRenderingRuntimeBPPluginBPLibrary.GetAndroidRawResolution();
		float num = androidRawResolution.X / androidRawResolution.Y;
		if (IsOpenHarmonyPlatform())
		{
			num = KuroScreen.GetPhysicalScreenResolutionV2().X / KuroScreen.GetPhysicalScreenResolutionV2().Y;
		}
		if ((double)num < 1.8 || (double)num > 2.6)
		{
			LauncherLog.Instance.Info("折叠屏适配", ("ScreenRatio", (object)num));
			return true;
		}
		return false;
	}

	public bool IsGamepadPlatform()
	{
		if (Type != EPlatformType.XboxOne && Type != EPlatformType.XSX && Type != EPlatformType.PS4)
		{
			return Type == EPlatformType.PS5;
		}
		return true;
	}

	private void Initialize()
	{
		switch (KuroApplication.IniPlatformName())
		{
		case "IOS":
			TypeInternal = EPlatformType.IOS;
			break;
		case "Android":
			TypeInternal = EPlatformType.Android;
			break;
		case "Windows":
			TypeInternal = EPlatformType.Windows;
			break;
		case "Mac":
			TypeInternal = EPlatformType.Mac;
			break;
		case "Linux":
			TypeInternal = EPlatformType.Linux;
			break;
		case "XboxOne":
			TypeInternal = EPlatformType.XboxOne;
			break;
		case "PS4":
			TypeInternal = EPlatformType.PS4;
			break;
		case "PS5":
			TypeInternal = EPlatformType.PS5;
			break;
		case "XSX":
			TypeInternal = EPlatformType.XSX;
			break;
		case "WinGDK":
			TypeInternal = EPlatformType.WinGDK;
			break;
		case "OpenHarmony":
			TypeInternal = EPlatformType.OpenHarmony;
			break;
		default:
			TypeInternal = EPlatformType.None;
			break;
		}
		string commandLine = UKismetSystemLibrary.GetCommandLine();
		IsCloudGameInternal = commandLine.Contains("-CloudGame");
		IsCloudGameHotPatch = commandLine.Contains("-CloudGameHotPatch");
		IsInitialized = true;
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("PlatformType", TypeInternal);
		buffer[1] = ("CloudGame", IsCloudGameInternal);
		buffer[2] = ("CloudGameHotPatch", IsCloudGameHotPatch);
		instance.Info("[PlatformSdkNew]初始化平台类型", buffer);
	}

	public bool CheckAssetPlatformInclude(string platFormTag)
	{
		return UKuroActorSubsystem.CheckAssetPlatformInclude(platFormTag);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		Platform? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static Platform()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
