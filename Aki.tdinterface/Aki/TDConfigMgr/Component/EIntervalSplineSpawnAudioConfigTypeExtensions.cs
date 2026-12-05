using System;

namespace Aki.TDConfigMgr.Component;

public static class EIntervalSplineSpawnAudioConfigTypeExtensions
{
	public static string ToEnumString(this EIntervalSplineSpawnAudioConfigType value)
	{
		if (value == EIntervalSplineSpawnAudioConfigType.AllActorAddAudio)
		{
			return "AllActorAddAudio";
		}
		return value.ToString();
	}

	public static EIntervalSplineSpawnAudioConfigType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EIntervalSplineSpawnAudioConfigType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EIntervalSplineSpawnAudioConfigType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EIntervalSplineSpawnAudioConfigType.AllActorAddAudio;
			return false;
		}
		if (name == "AllActorAddAudio")
		{
			value = EIntervalSplineSpawnAudioConfigType.AllActorAddAudio;
			return true;
		}
		value = EIntervalSplineSpawnAudioConfigType.AllActorAddAudio;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "AllActorAddAudio" };
	}

	public static EIntervalSplineSpawnAudioConfigType[] GetValues()
	{
		return new EIntervalSplineSpawnAudioConfigType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "AllActorAddAudio" };
	}
}
