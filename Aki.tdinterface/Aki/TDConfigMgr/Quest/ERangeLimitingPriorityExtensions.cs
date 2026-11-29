using System;

namespace Aki.TDConfigMgr.Quest;

public static class ERangeLimitingPriorityExtensions
{
	public static string ToEnumString(this ERangeLimitingPriority value)
	{
		return value switch
		{
			ERangeLimitingPriority.Low => "Low", 
			ERangeLimitingPriority.High => "High", 
			_ => value.ToString(), 
		};
	}

	public static ERangeLimitingPriority FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERangeLimitingPriority 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERangeLimitingPriority value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERangeLimitingPriority.Low;
			return false;
		}
		if (!(name == "Low"))
		{
			if (name == "High")
			{
				value = ERangeLimitingPriority.High;
				return true;
			}
			value = ERangeLimitingPriority.Low;
			return false;
		}
		value = ERangeLimitingPriority.Low;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Low", "High" };
	}

	public static ERangeLimitingPriority[] GetValues()
	{
		return new ERangeLimitingPriority[2]
		{
			ERangeLimitingPriority.Low,
			ERangeLimitingPriority.High
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Low", "High" };
	}
}
