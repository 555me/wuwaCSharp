using System;

namespace Aki.TDConfigMgr.Quest;

public static class EAtomicProcessExtensions
{
	public static string ToEnumString(this EAtomicProcess value)
	{
		if (value == EAtomicProcess.StoveCoreFall)
		{
			return "StoveCoreFall";
		}
		return value.ToString();
	}

	public static EAtomicProcess FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAtomicProcess 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAtomicProcess value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAtomicProcess.StoveCoreFall;
			return false;
		}
		if (name == "StoveCoreFall")
		{
			value = EAtomicProcess.StoveCoreFall;
			return true;
		}
		value = EAtomicProcess.StoveCoreFall;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "StoveCoreFall" };
	}

	public static EAtomicProcess[] GetValues()
	{
		return new EAtomicProcess[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "StoveCoreFall" };
	}
}
