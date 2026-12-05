using System;

namespace Aki.TDConfigMgr.Action;

public static class ESetTimeScaleTypeExtensions
{
	public static string ToEnumString(this ESetTimeScaleType value)
	{
		return value switch
		{
			ESetTimeScaleType.Open => "Open", 
			ESetTimeScaleType.Close => "Close", 
			_ => value.ToString(), 
		};
	}

	public static ESetTimeScaleType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESetTimeScaleType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESetTimeScaleType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESetTimeScaleType.Open;
			return false;
		}
		if (!(name == "Open"))
		{
			if (name == "Close")
			{
				value = ESetTimeScaleType.Close;
				return true;
			}
			value = ESetTimeScaleType.Open;
			return false;
		}
		value = ESetTimeScaleType.Open;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Open", "Close" };
	}

	public static ESetTimeScaleType[] GetValues()
	{
		return new ESetTimeScaleType[2]
		{
			ESetTimeScaleType.Open,
			ESetTimeScaleType.Close
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Open", "Close" };
	}
}
