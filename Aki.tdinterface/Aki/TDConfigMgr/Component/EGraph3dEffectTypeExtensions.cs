using System;

namespace Aki.TDConfigMgr.Component;

public static class EGraph3dEffectTypeExtensions
{
	public static string ToEnumString(this EGraph3dEffectType value)
	{
		if (value == EGraph3dEffectType.FireBoxFish)
		{
			return "FireBoxFish";
		}
		return value.ToString();
	}

	public static EGraph3dEffectType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EGraph3dEffectType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EGraph3dEffectType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EGraph3dEffectType.FireBoxFish;
			return false;
		}
		if (name == "FireBoxFish")
		{
			value = EGraph3dEffectType.FireBoxFish;
			return true;
		}
		value = EGraph3dEffectType.FireBoxFish;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "FireBoxFish" };
	}

	public static EGraph3dEffectType[] GetValues()
	{
		return new EGraph3dEffectType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "FireBoxFish" };
	}
}
