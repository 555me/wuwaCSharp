using System;

namespace Aki.TDConfigMgr.Action;

public static class ETraceSplineOptionTypeExtensions
{
	public static string ToEnumString(this ETraceSplineOptionType value)
	{
		return value switch
		{
			ETraceSplineOptionType.Open => "Open", 
			ETraceSplineOptionType.Close => "Close", 
			_ => value.ToString(), 
		};
	}

	public static ETraceSplineOptionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETraceSplineOptionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETraceSplineOptionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETraceSplineOptionType.Open;
			return false;
		}
		if (!(name == "Open"))
		{
			if (name == "Close")
			{
				value = ETraceSplineOptionType.Close;
				return true;
			}
			value = ETraceSplineOptionType.Open;
			return false;
		}
		value = ETraceSplineOptionType.Open;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Open", "Close" };
	}

	public static ETraceSplineOptionType[] GetValues()
	{
		return new ETraceSplineOptionType[2]
		{
			ETraceSplineOptionType.Open,
			ETraceSplineOptionType.Close
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Open", "Close" };
	}
}
