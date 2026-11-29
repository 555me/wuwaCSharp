using System;

namespace Aki.TDConfigMgr.Action;

public static class EFadeBackgroundFadeOutEffectTypeExtensions
{
	public static string ToEnumString(this EFadeBackgroundFadeOutEffectType value)
	{
		return value switch
		{
			EFadeBackgroundFadeOutEffectType.Black => "Black", 
			EFadeBackgroundFadeOutEffectType.ScreenEffect => "ScreenEffect", 
			_ => value.ToString(), 
		};
	}

	public static EFadeBackgroundFadeOutEffectType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFadeBackgroundFadeOutEffectType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFadeBackgroundFadeOutEffectType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFadeBackgroundFadeOutEffectType.Black;
			return false;
		}
		if (!(name == "Black"))
		{
			if (name == "ScreenEffect")
			{
				value = EFadeBackgroundFadeOutEffectType.ScreenEffect;
				return true;
			}
			value = EFadeBackgroundFadeOutEffectType.Black;
			return false;
		}
		value = EFadeBackgroundFadeOutEffectType.Black;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Black", "ScreenEffect" };
	}

	public static EFadeBackgroundFadeOutEffectType[] GetValues()
	{
		return new EFadeBackgroundFadeOutEffectType[2]
		{
			EFadeBackgroundFadeOutEffectType.Black,
			EFadeBackgroundFadeOutEffectType.ScreenEffect
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Black", "ScreenEffect" };
	}
}
