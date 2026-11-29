using System;

namespace Aki.TDConfigMgr.Action;

public static class ETuningStandGridTypeExtensions
{
	public static string ToEnumString(this ETuningStandGridType value)
	{
		return value switch
		{
			ETuningStandGridType.Empty => "Empty", 
			ETuningStandGridType.Start1 => "Start1", 
			ETuningStandGridType.End1 => "End1", 
			ETuningStandGridType.Start2 => "Start2", 
			ETuningStandGridType.End2 => "End2", 
			ETuningStandGridType.Number1 => "Number1", 
			ETuningStandGridType.Number2 => "Number2", 
			ETuningStandGridType.Number3 => "Number3", 
			ETuningStandGridType.Number4 => "Number4", 
			_ => value.ToString(), 
		};
	}

	public static ETuningStandGridType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETuningStandGridType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETuningStandGridType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETuningStandGridType.Empty;
			return false;
		}
		switch (name)
		{
		case "Empty":
			value = ETuningStandGridType.Empty;
			return true;
		case "Start1":
			value = ETuningStandGridType.Start1;
			return true;
		case "End1":
			value = ETuningStandGridType.End1;
			return true;
		case "Start2":
			value = ETuningStandGridType.Start2;
			return true;
		case "End2":
			value = ETuningStandGridType.End2;
			return true;
		case "Number1":
			value = ETuningStandGridType.Number1;
			return true;
		case "Number2":
			value = ETuningStandGridType.Number2;
			return true;
		case "Number3":
			value = ETuningStandGridType.Number3;
			return true;
		case "Number4":
			value = ETuningStandGridType.Number4;
			return true;
		default:
			value = ETuningStandGridType.Empty;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[9] { "Empty", "Start1", "End1", "Start2", "End2", "Number1", "Number2", "Number3", "Number4" };
	}

	public static ETuningStandGridType[] GetValues()
	{
		return new ETuningStandGridType[9]
		{
			ETuningStandGridType.Empty,
			ETuningStandGridType.Start1,
			ETuningStandGridType.End1,
			ETuningStandGridType.Start2,
			ETuningStandGridType.End2,
			ETuningStandGridType.Number1,
			ETuningStandGridType.Number2,
			ETuningStandGridType.Number3,
			ETuningStandGridType.Number4
		};
	}

	public static string[] GetNames()
	{
		return new string[9] { "Empty", "Start1", "End1", "Start2", "End2", "Number1", "Number2", "Number3", "Number4" };
	}
}
