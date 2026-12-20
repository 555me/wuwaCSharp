using System;

namespace Aki.TDConfigMgr.Action;

public static class ETalkOptionHintTextStyleExtensions
{
	public static string ToEnumString(this ETalkOptionHintTextStyle value)
	{
		if (value == ETalkOptionHintTextStyle.FloatingBottomLeft)
		{
			return "FloatingBottomLeft";
		}
		return value.ToString();
	}

	public static ETalkOptionHintTextStyle FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETalkOptionHintTextStyle 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETalkOptionHintTextStyle value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETalkOptionHintTextStyle.FloatingBottomLeft;
			return false;
		}
		if (name == "FloatingBottomLeft")
		{
			value = ETalkOptionHintTextStyle.FloatingBottomLeft;
			return true;
		}
		value = ETalkOptionHintTextStyle.FloatingBottomLeft;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "FloatingBottomLeft" };
	}

	public static ETalkOptionHintTextStyle[] GetValues()
	{
		return new ETalkOptionHintTextStyle[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "FloatingBottomLeft" };
	}
}
