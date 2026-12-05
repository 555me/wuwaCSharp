using System;

namespace Aki.TDConfigMgr.Action;

public static class ETalkEffectTypeExtensions
{
	public static string ToEnumString(this ETalkEffectType value)
	{
		if (value == ETalkEffectType.Effect)
		{
			return "Effect";
		}
		return value.ToString();
	}

	public static ETalkEffectType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETalkEffectType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETalkEffectType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETalkEffectType.Effect;
			return false;
		}
		if (name == "Effect")
		{
			value = ETalkEffectType.Effect;
			return true;
		}
		value = ETalkEffectType.Effect;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Effect" };
	}

	public static ETalkEffectType[] GetValues()
	{
		return new ETalkEffectType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Effect" };
	}
}
