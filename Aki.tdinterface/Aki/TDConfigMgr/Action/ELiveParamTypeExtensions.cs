using System;

namespace Aki.TDConfigMgr.Action;

public static class ELiveParamTypeExtensions
{
	public static string ToEnumString(this ELiveParamType value)
	{
		return value switch
		{
			ELiveParamType.Heat => "Heat", 
			ELiveParamType.DanmakuInterval => "DanmakuInterval", 
			ELiveParamType.DanmakuTrackCount => "DanmakuTrackCount", 
			ELiveParamType.ForceDanmaku => "ForceDanmaku", 
			ELiveParamType.Like => "Like", 
			_ => value.ToString(), 
		};
	}

	public static ELiveParamType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELiveParamType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELiveParamType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELiveParamType.Heat;
			return false;
		}
		switch (name)
		{
		case "Heat":
			value = ELiveParamType.Heat;
			return true;
		case "DanmakuInterval":
			value = ELiveParamType.DanmakuInterval;
			return true;
		case "DanmakuTrackCount":
			value = ELiveParamType.DanmakuTrackCount;
			return true;
		case "ForceDanmaku":
			value = ELiveParamType.ForceDanmaku;
			return true;
		case "Like":
			value = ELiveParamType.Like;
			return true;
		default:
			value = ELiveParamType.Heat;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "Heat", "DanmakuInterval", "DanmakuTrackCount", "ForceDanmaku", "Like" };
	}

	public static ELiveParamType[] GetValues()
	{
		return new ELiveParamType[5]
		{
			ELiveParamType.Heat,
			ELiveParamType.DanmakuInterval,
			ELiveParamType.DanmakuTrackCount,
			ELiveParamType.ForceDanmaku,
			ELiveParamType.Like
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "Heat", "DanmakuInterval", "DanmakuTrackCount", "ForceDanmaku", "Like" };
	}
}
