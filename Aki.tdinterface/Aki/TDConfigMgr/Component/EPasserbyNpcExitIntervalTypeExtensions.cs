using System;

namespace Aki.TDConfigMgr.Component;

public static class EPasserbyNpcExitIntervalTypeExtensions
{
	public static string ToEnumString(this EPasserbyNpcExitIntervalType value)
	{
		if (value == EPasserbyNpcExitIntervalType.PerNpcRandom)
		{
			return "PerNpcRandom";
		}
		return value.ToString();
	}

	public static EPasserbyNpcExitIntervalType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPasserbyNpcExitIntervalType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPasserbyNpcExitIntervalType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPasserbyNpcExitIntervalType.PerNpcRandom;
			return false;
		}
		if (name == "PerNpcRandom")
		{
			value = EPasserbyNpcExitIntervalType.PerNpcRandom;
			return true;
		}
		value = EPasserbyNpcExitIntervalType.PerNpcRandom;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "PerNpcRandom" };
	}

	public static EPasserbyNpcExitIntervalType[] GetValues()
	{
		return new EPasserbyNpcExitIntervalType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "PerNpcRandom" };
	}
}
