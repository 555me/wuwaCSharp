using System;

namespace Aki.TDConfigMgr.Quest;

public static class EDarkTideBossEventTypeExtensions
{
	public static string ToEnumString(this EDarkTideBossEventType value)
	{
		return value switch
		{
			EDarkTideBossEventType.XinjilemuChase => "XinjilemuChase", 
			EDarkTideBossEventType.HecatePollution => "HecatePollution", 
			EDarkTideBossEventType.HaiweixiaArena => "HaiweixiaArena", 
			EDarkTideBossEventType.WyvernPosition => "WyvernPosition", 
			EDarkTideBossEventType.ChonglouTrial => "ChonglouTrial", 
			EDarkTideBossEventType.MechaAssembly => "MechaAssembly", 
			_ => value.ToString(), 
		};
	}

	public static EDarkTideBossEventType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDarkTideBossEventType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDarkTideBossEventType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDarkTideBossEventType.XinjilemuChase;
			return false;
		}
		switch (name)
		{
		case "XinjilemuChase":
			value = EDarkTideBossEventType.XinjilemuChase;
			return true;
		case "HecatePollution":
			value = EDarkTideBossEventType.HecatePollution;
			return true;
		case "HaiweixiaArena":
			value = EDarkTideBossEventType.HaiweixiaArena;
			return true;
		case "WyvernPosition":
			value = EDarkTideBossEventType.WyvernPosition;
			return true;
		case "ChonglouTrial":
			value = EDarkTideBossEventType.ChonglouTrial;
			return true;
		case "MechaAssembly":
			value = EDarkTideBossEventType.MechaAssembly;
			return true;
		default:
			value = EDarkTideBossEventType.XinjilemuChase;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[6] { "XinjilemuChase", "HecatePollution", "HaiweixiaArena", "WyvernPosition", "ChonglouTrial", "MechaAssembly" };
	}

	public static EDarkTideBossEventType[] GetValues()
	{
		return new EDarkTideBossEventType[6]
		{
			EDarkTideBossEventType.XinjilemuChase,
			EDarkTideBossEventType.HecatePollution,
			EDarkTideBossEventType.HaiweixiaArena,
			EDarkTideBossEventType.WyvernPosition,
			EDarkTideBossEventType.ChonglouTrial,
			EDarkTideBossEventType.MechaAssembly
		};
	}

	public static string[] GetNames()
	{
		return new string[6] { "XinjilemuChase", "HecatePollution", "HaiweixiaArena", "WyvernPosition", "ChonglouTrial", "MechaAssembly" };
	}
}
