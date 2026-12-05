using System;

namespace Aki.TDConfigMgr.Component;

public static class EAudioRangeTypeExtensions
{
	public static string ToEnumString(this EAudioRangeType value)
	{
		return value switch
		{
			EAudioRangeType.SceneActorRefComp => "SceneActorRefComp", 
			EAudioRangeType.RangeComp => "RangeComp", 
			EAudioRangeType.AOI => "AOI", 
			_ => value.ToString(), 
		};
	}

	public static EAudioRangeType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAudioRangeType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAudioRangeType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAudioRangeType.SceneActorRefComp;
			return false;
		}
		switch (name)
		{
		case "SceneActorRefComp":
			value = EAudioRangeType.SceneActorRefComp;
			return true;
		case "RangeComp":
			value = EAudioRangeType.RangeComp;
			return true;
		case "AOI":
			value = EAudioRangeType.AOI;
			return true;
		default:
			value = EAudioRangeType.SceneActorRefComp;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "SceneActorRefComp", "RangeComp", "AOI" };
	}

	public static EAudioRangeType[] GetValues()
	{
		return new EAudioRangeType[3]
		{
			EAudioRangeType.SceneActorRefComp,
			EAudioRangeType.RangeComp,
			EAudioRangeType.AOI
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "SceneActorRefComp", "RangeComp", "AOI" };
	}
}
