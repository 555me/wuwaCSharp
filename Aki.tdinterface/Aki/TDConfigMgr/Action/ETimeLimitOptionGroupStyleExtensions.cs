using System;

namespace Aki.TDConfigMgr.Action;

public static class ETimeLimitOptionGroupStyleExtensions
{
	public static string ToEnumString(this ETimeLimitOptionGroupStyle value)
	{
		if (value == ETimeLimitOptionGroupStyle.Default)
		{
			return "Default";
		}
		return value.ToString();
	}

	public static ETimeLimitOptionGroupStyle FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETimeLimitOptionGroupStyle 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETimeLimitOptionGroupStyle value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETimeLimitOptionGroupStyle.Default;
			return false;
		}
		if (name == "Default")
		{
			value = ETimeLimitOptionGroupStyle.Default;
			return true;
		}
		value = ETimeLimitOptionGroupStyle.Default;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Default" };
	}

	public static ETimeLimitOptionGroupStyle[] GetValues()
	{
		return new ETimeLimitOptionGroupStyle[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Default" };
	}
}
