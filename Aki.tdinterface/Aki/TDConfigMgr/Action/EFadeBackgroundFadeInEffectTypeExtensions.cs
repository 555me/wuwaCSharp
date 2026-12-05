using System;

namespace Aki.TDConfigMgr.Action;

public static class EFadeBackgroundFadeInEffectTypeExtensions
{
	public static string ToEnumString(this EFadeBackgroundFadeInEffectType value)
	{
		return value switch
		{
			EFadeBackgroundFadeInEffectType.Black => "Black", 
			EFadeBackgroundFadeInEffectType.ScreenEffect => "ScreenEffect", 
			_ => value.ToString(), 
		};
	}

	public static EFadeBackgroundFadeInEffectType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFadeBackgroundFadeInEffectType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFadeBackgroundFadeInEffectType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFadeBackgroundFadeInEffectType.Black;
			return false;
		}
		if (!(name == "Black"))
		{
			if (name == "ScreenEffect")
			{
				value = EFadeBackgroundFadeInEffectType.ScreenEffect;
				return true;
			}
			value = EFadeBackgroundFadeInEffectType.Black;
			return false;
		}
		value = EFadeBackgroundFadeInEffectType.Black;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Black", "ScreenEffect" };
	}

	public static EFadeBackgroundFadeInEffectType[] GetValues()
	{
		return new EFadeBackgroundFadeInEffectType[2]
		{
			EFadeBackgroundFadeInEffectType.Black,
			EFadeBackgroundFadeInEffectType.ScreenEffect
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Black", "ScreenEffect" };
	}
}
