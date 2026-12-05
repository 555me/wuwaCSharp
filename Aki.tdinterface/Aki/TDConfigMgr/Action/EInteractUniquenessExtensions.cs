using System;

namespace Aki.TDConfigMgr.Action;

public static class EInteractUniquenessExtensions
{
	public static string ToEnumString(this EInteractUniqueness value)
	{
		if (value == EInteractUniqueness.Closest)
		{
			return "Closest";
		}
		return value.ToString();
	}

	public static EInteractUniqueness FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EInteractUniqueness 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EInteractUniqueness value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EInteractUniqueness.Closest;
			return false;
		}
		if (name == "Closest")
		{
			value = EInteractUniqueness.Closest;
			return true;
		}
		value = EInteractUniqueness.Closest;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Closest" };
	}

	public static EInteractUniqueness[] GetValues()
	{
		return new EInteractUniqueness[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Closest" };
	}
}
