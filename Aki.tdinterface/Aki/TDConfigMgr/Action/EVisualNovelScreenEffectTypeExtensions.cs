using System;

namespace Aki.TDConfigMgr.Action;

public static class EVisualNovelScreenEffectTypeExtensions
{
	public static string ToEnumString(this EVisualNovelScreenEffectType value)
	{
		return value switch
		{
			EVisualNovelScreenEffectType.OneShot => "OneShot", 
			EVisualNovelScreenEffectType.Persistent => "Persistent", 
			EVisualNovelScreenEffectType.Custom => "Custom", 
			_ => value.ToString(), 
		};
	}

	public static EVisualNovelScreenEffectType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EVisualNovelScreenEffectType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EVisualNovelScreenEffectType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EVisualNovelScreenEffectType.OneShot;
			return false;
		}
		switch (name)
		{
		case "OneShot":
			value = EVisualNovelScreenEffectType.OneShot;
			return true;
		case "Persistent":
			value = EVisualNovelScreenEffectType.Persistent;
			return true;
		case "Custom":
			value = EVisualNovelScreenEffectType.Custom;
			return true;
		default:
			value = EVisualNovelScreenEffectType.OneShot;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "OneShot", "Persistent", "Custom" };
	}

	public static EVisualNovelScreenEffectType[] GetValues()
	{
		return new EVisualNovelScreenEffectType[3]
		{
			EVisualNovelScreenEffectType.OneShot,
			EVisualNovelScreenEffectType.Persistent,
			EVisualNovelScreenEffectType.Custom
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "OneShot", "Persistent", "Custom" };
	}
}
