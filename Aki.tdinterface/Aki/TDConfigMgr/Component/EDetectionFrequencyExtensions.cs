using System;

namespace Aki.TDConfigMgr.Component;

public static class EDetectionFrequencyExtensions
{
	public static string ToEnumString(this EDetectionFrequency value)
	{
		return value switch
		{
			EDetectionFrequency.Low => "Low", 
			EDetectionFrequency.Medium => "Medium", 
			EDetectionFrequency.High => "High", 
			EDetectionFrequency.SuperHigh => "SuperHigh", 
			_ => value.ToString(), 
		};
	}

	public static EDetectionFrequency FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDetectionFrequency 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDetectionFrequency value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDetectionFrequency.Low;
			return false;
		}
		switch (name)
		{
		case "Low":
			value = EDetectionFrequency.Low;
			return true;
		case "Medium":
			value = EDetectionFrequency.Medium;
			return true;
		case "High":
			value = EDetectionFrequency.High;
			return true;
		case "SuperHigh":
			value = EDetectionFrequency.SuperHigh;
			return true;
		default:
			value = EDetectionFrequency.Low;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Low", "Medium", "High", "SuperHigh" };
	}

	public static EDetectionFrequency[] GetValues()
	{
		return new EDetectionFrequency[4]
		{
			EDetectionFrequency.Low,
			EDetectionFrequency.Medium,
			EDetectionFrequency.High,
			EDetectionFrequency.SuperHigh
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Low", "Medium", "High", "SuperHigh" };
	}
}
