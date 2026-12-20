using System;

namespace Aki.TDConfigMgr.Action;

public static class EMusicSubtitleFadeEffectTypeExtensions
{
	public static string ToEnumString(this EMusicSubtitleFadeEffectType value)
	{
		if (value == EMusicSubtitleFadeEffectType.FadeInOut)
		{
			return "FadeInOut";
		}
		return value.ToString();
	}

	public static EMusicSubtitleFadeEffectType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMusicSubtitleFadeEffectType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMusicSubtitleFadeEffectType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMusicSubtitleFadeEffectType.FadeInOut;
			return false;
		}
		if (name == "FadeInOut")
		{
			value = EMusicSubtitleFadeEffectType.FadeInOut;
			return true;
		}
		value = EMusicSubtitleFadeEffectType.FadeInOut;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "FadeInOut" };
	}

	public static EMusicSubtitleFadeEffectType[] GetValues()
	{
		return new EMusicSubtitleFadeEffectType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "FadeInOut" };
	}
}
