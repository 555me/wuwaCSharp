using System;

namespace Aki.TDConfigMgr.Component;

public static class EColorChangeStrategyOfSplineEffectExtensions
{
	public static string ToEnumString(this EColorChangeStrategyOfSplineEffect value)
	{
		if (value == EColorChangeStrategyOfSplineEffect.RGB)
		{
			return "RGB";
		}
		return value.ToString();
	}

	public static EColorChangeStrategyOfSplineEffect FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EColorChangeStrategyOfSplineEffect 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EColorChangeStrategyOfSplineEffect value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EColorChangeStrategyOfSplineEffect.RGB;
			return false;
		}
		if (name == "RGB")
		{
			value = EColorChangeStrategyOfSplineEffect.RGB;
			return true;
		}
		value = EColorChangeStrategyOfSplineEffect.RGB;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "RGB" };
	}

	public static EColorChangeStrategyOfSplineEffect[] GetValues()
	{
		return new EColorChangeStrategyOfSplineEffect[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "RGB" };
	}
}
