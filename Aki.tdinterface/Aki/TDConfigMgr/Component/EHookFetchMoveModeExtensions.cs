using System;

namespace Aki.TDConfigMgr.Component;

public static class EHookFetchMoveModeExtensions
{
	public static string ToEnumString(this EHookFetchMoveMode value)
	{
		if (value == EHookFetchMoveMode.Uniform)
		{
			return "Uniform";
		}
		return value.ToString();
	}

	public static EHookFetchMoveMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EHookFetchMoveMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EHookFetchMoveMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EHookFetchMoveMode.Uniform;
			return false;
		}
		if (name == "Uniform")
		{
			value = EHookFetchMoveMode.Uniform;
			return true;
		}
		value = EHookFetchMoveMode.Uniform;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Uniform" };
	}

	public static EHookFetchMoveMode[] GetValues()
	{
		return new EHookFetchMoveMode[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Uniform" };
	}
}
