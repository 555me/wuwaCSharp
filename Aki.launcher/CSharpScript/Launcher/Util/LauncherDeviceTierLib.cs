using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Platform;
using CSharpScript.Typing;
using UnrealEngine;

namespace CSharpScript.Launcher.Util;

public class LauncherDeviceTierLib : IStaticVariableResetter
{
	private enum EDeviceCategory
	{
		IOS_LOWEST,
		IOS_LOW,
		IOS_MIDDLE,
		IOS_HIGH,
		IOS_VERY_HIGH,
		ANDROID_LOWEST,
		ANDROID_LOW,
		ANDROID_MIDDLE,
		ANDROID_HIGH,
		ANDROID_VERY_HIGH,
		PC_LOWEST,
		PC_LOW,
		PC_MIDDLE,
		PC_HIGH,
		PC_VERY_HIGH,
		PC_HIGHEST,
		OTHER
	}

	private const int IOS_LOWEST_SCORE = 150;

	private const int IOS_MIDDLE_SCORE_MIN = 250;

	private const int IOS_MIDDLE_SCORE_MAX = 360;

	private const int IOS_HIGH_SCORE = 360;

	private const int IOS_VERY_HIGH_SCORE = 650;

	private static ETier? CommandLineTier;

	static LauncherDeviceTierLib()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		CommandLineTier = null;
	}

	public static void ResetStaticDefaultValue()
	{
		CommandLineTier = null;
	}

	public static string TierToLabel(ETier tier)
	{
		return tier switch
		{
			ETier.UHD => "UHD", 
			ETier.HD => "HD", 
			ETier.SD => "SD", 
			_ => "", 
		};
	}

	public static ETier LabelToTier(string? label)
	{
		return label switch
		{
			"UHD" => ETier.UHD, 
			"HD" => ETier.HD, 
			"SD" => ETier.SD, 
			_ => ETier.None, 
		};
	}

	public static ETier GetCommandLineTier()
	{
		if (CommandLineTier.HasValue)
		{
			return CommandLineTier.Value;
		}
		CommandLineTier = ETier.None;
		Match match = Regex.Match(UKismetSystemLibrary.GetCommandLine(), "(?:^|\\s)-krqlv=(\\S+)", RegexOptions.IgnoreCase);
		if (match.Success)
		{
			ETier eTier = LabelToTier(match.Groups[1].Value.ToUpper());
			if (eTier != ETier.None)
			{
				CommandLineTier = eTier;
			}
			else
			{
				LauncherLog.Instance.Warn("GetCommandLineTier-无法识别的档位参数", ("krqlv", (object)match.Groups[1].Value));
			}
		}
		return CommandLineTier.Value;
	}

	public static ETier GetActiveTier()
	{
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsWindowsPlatform())
		{
			return GetCommandLineTier();
		}
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsOpenHarmonyPlatform())
		{
			return ETier.None;
		}
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsMobilePlatform())
		{
			if (BaseConfigController.Instance.GetPublicValue("UseSDK") != "1")
			{
				ETier commandLineTier = GetCommandLineTier();
				ETier eTier = ((commandLineTier == ETier.None) ? ETier.HD : commandLineTier);
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("tier", TierToLabel(eTier));
				buffer[1] = ("source", (commandLineTier == ETier.None) ? "默认HD" : "命令行");
				instance.Info("GetActiveTier-非SDK移动端确定资源档位", buffer);
				return eTier;
			}
			int? deviceSaved = LauncherStorageLib.Instance.GetDeviceSaved<int?>(ELauncherStorageDeviceKey.ResourceQualityTier);
			LauncherLog instance2 = LauncherLog.Instance;
			(string, object) reference = ("saved", deviceSaved.HasValue ? ((ETier)deviceSaved.Value) : ETier.None);
			instance2.Info("GetActiveTier-读取本地档位记录", new ReadOnlySpan<(string, object)>(in reference));
			if (!deviceSaved.HasValue)
			{
				return ETier.None;
			}
			ETier value = (ETier)deviceSaved.Value;
			if (value != ETier.SD && value != ETier.HD && value != ETier.UHD)
			{
				LauncherLog.Instance.Warn("GetActiveTier-本地档位记录非法", ("saved", (object)value));
				return ETier.None;
			}
			return value;
		}
		return ETier.None;
	}

	public static ETier GetHighestSupportTier()
	{
		List<ETier> deviceSupportTiers = GetDeviceSupportTiers();
		if (deviceSupportTiers.Count == 0)
		{
			return GetRecommendedTier();
		}
		ETier eTier = deviceSupportTiers[0];
		foreach (ETier item in deviceSupportTiers)
		{
			if (item > eTier)
			{
				eTier = item;
			}
		}
		return eTier;
	}

	public static List<ETier> GetDeviceSupportTiers()
	{
		EDeviceCategory eDeviceCategory = ComputeDeviceCategory();
		if (eDeviceCategory == EDeviceCategory.IOS_LOWEST || eDeviceCategory == EDeviceCategory.ANDROID_LOWEST)
		{
			return new List<ETier> { ETier.SD };
		}
		return new List<ETier>
		{
			ETier.SD,
			ETier.HD
		};
	}

	public static ETier GetRecommendedTier()
	{
		switch (ComputeDeviceCategory())
		{
		case EDeviceCategory.IOS_LOWEST:
		case EDeviceCategory.IOS_LOW:
		case EDeviceCategory.ANDROID_LOWEST:
		case EDeviceCategory.ANDROID_LOW:
		case EDeviceCategory.PC_LOWEST:
		case EDeviceCategory.PC_LOW:
			return ETier.SD;
		case EDeviceCategory.IOS_MIDDLE:
		case EDeviceCategory.IOS_HIGH:
		case EDeviceCategory.IOS_VERY_HIGH:
		case EDeviceCategory.ANDROID_MIDDLE:
		case EDeviceCategory.ANDROID_HIGH:
		case EDeviceCategory.ANDROID_VERY_HIGH:
		case EDeviceCategory.PC_MIDDLE:
		case EDeviceCategory.PC_HIGH:
			return ETier.HD;
		case EDeviceCategory.PC_VERY_HIGH:
		case EDeviceCategory.PC_HIGHEST:
			return ETier.UHD;
		default:
			return ETier.None;
		}
	}

	private static EDeviceCategory ComputeDeviceCategory()
	{
		return KuroApplication.IniPlatformName() switch
		{
			"IOS" => ComputeIosCategory(), 
			"Android" => ComputeAndroidCategory(), 
			"Windows" => ComputeWindowsCategory(), 
			_ => EDeviceCategory.OTHER, 
		};
	}

	private static EDeviceCategory ComputeIosCategory()
	{
		int deviceProfileDeviceScore = UKuroRenderingRuntimeBPPluginBPLibrary.GetDeviceProfileDeviceScore();
		EDeviceCategory result = EDeviceCategory.IOS_LOW;
		if (deviceProfileDeviceScore < 150)
		{
			result = EDeviceCategory.IOS_LOWEST;
		}
		else if (deviceProfileDeviceScore > 250 && deviceProfileDeviceScore < 360)
		{
			result = EDeviceCategory.IOS_MIDDLE;
		}
		else if (deviceProfileDeviceScore >= 360 && deviceProfileDeviceScore < 650)
		{
			result = EDeviceCategory.IOS_HIGH;
		}
		else if (deviceProfileDeviceScore >= 650)
		{
			result = EDeviceCategory.IOS_VERY_HIGH;
		}
		if (UKuroStaticLibrary.IsLowMemoryDevice())
		{
			result = EDeviceCategory.IOS_LOWEST;
		}
		return result;
	}

	private static EDeviceCategory ComputeAndroidCategory()
	{
		return UKuroRenderingRuntimeBPPluginBPLibrary.GetDeviceProfileBaseProfileName() switch
		{
			"Android_Lowest" => EDeviceCategory.ANDROID_LOWEST, 
			"Android_Low" => EDeviceCategory.ANDROID_LOW, 
			"Android_Mid" => EDeviceCategory.ANDROID_MIDDLE, 
			"Android_High" => EDeviceCategory.ANDROID_HIGH, 
			"Android_VeryHigh" => EDeviceCategory.ANDROID_VERY_HIGH, 
			_ => EDeviceCategory.ANDROID_LOW, 
		};
	}

	private static EDeviceCategory ComputeWindowsCategory()
	{
		return UKuroRenderingRuntimeBPPluginBPLibrary.GetDeviceProfileBaseProfileName() switch
		{
			"Windows_Lowest" => EDeviceCategory.PC_LOWEST, 
			"Windows_Low" => EDeviceCategory.PC_LOW, 
			"Windows_Mid" => EDeviceCategory.PC_MIDDLE, 
			"Windows_High" => EDeviceCategory.PC_HIGH, 
			"Windows_VeryHigh" => EDeviceCategory.PC_VERY_HIGH, 
			"Windows_Highest" => EDeviceCategory.PC_HIGHEST, 
			"Windows" => EDeviceCategory.PC_HIGH, 
			_ => EDeviceCategory.PC_MIDDLE, 
		};
	}
}
