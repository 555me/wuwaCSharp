using System;

namespace Aki.TDConfigMgr.Action;

public static class EVisualNovelPortraitEffectTypeExtensions
{
	public static string ToEnumString(this EVisualNovelPortraitEffectType value)
	{
		return value switch
		{
			EVisualNovelPortraitEffectType.Jump => "Jump", 
			EVisualNovelPortraitEffectType.Shake => "Shake", 
			EVisualNovelPortraitEffectType.Sigh => "Sigh", 
			_ => value.ToString(), 
		};
	}

	public static EVisualNovelPortraitEffectType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EVisualNovelPortraitEffectType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EVisualNovelPortraitEffectType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EVisualNovelPortraitEffectType.Jump;
			return false;
		}
		switch (name)
		{
		case "Jump":
			value = EVisualNovelPortraitEffectType.Jump;
			return true;
		case "Shake":
			value = EVisualNovelPortraitEffectType.Shake;
			return true;
		case "Sigh":
			value = EVisualNovelPortraitEffectType.Sigh;
			return true;
		default:
			value = EVisualNovelPortraitEffectType.Jump;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Jump", "Shake", "Sigh" };
	}

	public static EVisualNovelPortraitEffectType[] GetValues()
	{
		return new EVisualNovelPortraitEffectType[3]
		{
			EVisualNovelPortraitEffectType.Jump,
			EVisualNovelPortraitEffectType.Shake,
			EVisualNovelPortraitEffectType.Sigh
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Jump", "Shake", "Sigh" };
	}
}
