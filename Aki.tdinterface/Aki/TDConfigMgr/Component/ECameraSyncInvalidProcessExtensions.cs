using System;

namespace Aki.TDConfigMgr.Component;

public static class ECameraSyncInvalidProcessExtensions
{
	public static string ToEnumString(this ECameraSyncInvalidProcess value)
	{
		if (value == ECameraSyncInvalidProcess.Reset)
		{
			return "Reset";
		}
		return value.ToString();
	}

	public static ECameraSyncInvalidProcess FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECameraSyncInvalidProcess 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECameraSyncInvalidProcess value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECameraSyncInvalidProcess.Reset;
			return false;
		}
		if (name == "Reset")
		{
			value = ECameraSyncInvalidProcess.Reset;
			return true;
		}
		value = ECameraSyncInvalidProcess.Reset;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Reset" };
	}

	public static ECameraSyncInvalidProcess[] GetValues()
	{
		return new ECameraSyncInvalidProcess[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Reset" };
	}
}
