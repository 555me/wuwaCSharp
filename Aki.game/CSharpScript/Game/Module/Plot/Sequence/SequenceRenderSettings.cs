using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence;

public class SequenceRenderSettings : IStaticVariableResetter
{
	private static Dictionary<EGameQualitySettingLevel, bool>? TextureStreamingPC;

	private static Dictionary<EGameQualitySettingLevel, bool>? TextureStreamingAndroid;

	private static Dictionary<EGameQualitySettingLevel, bool>? TextureStreamingIOS;

	private static Dictionary<EGameQualitySettingLevel, bool>? TextureStreamingPS5;

	static SequenceRenderSettings()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		TextureStreamingPC = new Dictionary<EGameQualitySettingLevel, bool>();
		TextureStreamingAndroid = new Dictionary<EGameQualitySettingLevel, bool>();
		TextureStreamingIOS = new Dictionary<EGameQualitySettingLevel, bool>();
		TextureStreamingPS5 = new Dictionary<EGameQualitySettingLevel, bool>();
	}

	public static void ResetStaticDefaultValue()
	{
		TextureStreamingPC = null;
		TextureStreamingAndroid = null;
		TextureStreamingIOS = null;
		TextureStreamingPS5 = null;
	}

	public static void SetupSequenceSetting()
	{
		TextureStreamingAndroid[EGameQualitySettingLevel.VeryLow] = true;
		TextureStreamingAndroid[EGameQualitySettingLevel.Low] = true;
		TextureStreamingAndroid[EGameQualitySettingLevel.Middle] = true;
		TextureStreamingAndroid[EGameQualitySettingLevel.High] = true;
		TextureStreamingAndroid[EGameQualitySettingLevel.VeryHigh] = true;
		TextureStreamingAndroid[EGameQualitySettingLevel.Highest] = true;
		TextureStreamingPC[EGameQualitySettingLevel.VeryLow] = false;
		TextureStreamingPC[EGameQualitySettingLevel.Low] = true;
		TextureStreamingPC[EGameQualitySettingLevel.Middle] = true;
		TextureStreamingPC[EGameQualitySettingLevel.High] = true;
		TextureStreamingPC[EGameQualitySettingLevel.VeryHigh] = true;
		TextureStreamingPC[EGameQualitySettingLevel.Highest] = true;
		TextureStreamingIOS[EGameQualitySettingLevel.VeryLow] = false;
		TextureStreamingIOS[EGameQualitySettingLevel.Low] = true;
		TextureStreamingIOS[EGameQualitySettingLevel.Middle] = true;
		TextureStreamingIOS[EGameQualitySettingLevel.High] = true;
		TextureStreamingIOS[EGameQualitySettingLevel.VeryHigh] = true;
		TextureStreamingIOS[EGameQualitySettingLevel.Highest] = true;
		TextureStreamingPS5[EGameQualitySettingLevel.VeryLow] = true;
		TextureStreamingPS5[EGameQualitySettingLevel.Low] = true;
		TextureStreamingPS5[EGameQualitySettingLevel.Middle] = true;
		TextureStreamingPS5[EGameQualitySettingLevel.High] = true;
		TextureStreamingPS5[EGameQualitySettingLevel.VeryHigh] = true;
		TextureStreamingPS5[EGameQualitySettingLevel.Highest] = true;
	}

	public static bool GetTexureStreamingEnable(EGameQualitySettingLevel level)
	{
		if (Info.Instance.IsPcPlatform())
		{
			if (TextureStreamingPC.TryGetValue(level, out var value))
			{
				return value;
			}
			return true;
		}
		if (Info.Instance.IsAndroidPlatform())
		{
			if (TextureStreamingAndroid.TryGetValue(level, out var value2))
			{
				return !UKuroStaticLibrary.IsLowMemoryDevice() & value2;
			}
			return !UKuroStaticLibrary.IsLowMemoryDevice();
		}
		if (Info.Instance.IsIosPlatform())
		{
			if (TextureStreamingIOS.TryGetValue(level, out var value3))
			{
				return !UKuroStaticLibrary.IsLowMemoryDevice() & value3;
			}
			return !UKuroStaticLibrary.IsLowMemoryDevice();
		}
		if (Info.Instance.IsGamepadPlatform() && TextureStreamingPS5.TryGetValue(level, out var value4))
		{
			return value4;
		}
		return true;
	}
}
