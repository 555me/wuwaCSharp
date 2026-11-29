using System;

namespace Aki.TDConfigMgr.Component;

public static class EViewDistanceTypeExtensions
{
	public static string ToEnumString(this EViewDistanceType value)
	{
		return value switch
		{
			EViewDistanceType.Low => "Low", 
			EViewDistanceType.Mid => "Mid", 
			EViewDistanceType.High => "High", 
			EViewDistanceType.Custom => "Custom", 
			_ => value.ToString(), 
		};
	}

	public static EViewDistanceType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EViewDistanceType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EViewDistanceType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EViewDistanceType.Low;
			return false;
		}
		switch (name)
		{
		case "Low":
			value = EViewDistanceType.Low;
			return true;
		case "Mid":
			value = EViewDistanceType.Mid;
			return true;
		case "High":
			value = EViewDistanceType.High;
			return true;
		case "Custom":
			value = EViewDistanceType.Custom;
			return true;
		default:
			value = EViewDistanceType.Low;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Low", "Mid", "High", "Custom" };
	}

	public static EViewDistanceType[] GetValues()
	{
		return new EViewDistanceType[4]
		{
			EViewDistanceType.Low,
			EViewDistanceType.Mid,
			EViewDistanceType.High,
			EViewDistanceType.Custom
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Low", "Mid", "High", "Custom" };
	}
}
