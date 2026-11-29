using System;

namespace Aki.TDConfigMgr.Action;

public static class EVisualNovelStopScreenEffectTypeExtensions
{
	public static string ToEnumString(this EVisualNovelStopScreenEffectType value)
	{
		if (value == EVisualNovelStopScreenEffectType.Persistent)
		{
			return "Persistent";
		}
		return value.ToString();
	}

	public static EVisualNovelStopScreenEffectType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EVisualNovelStopScreenEffectType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EVisualNovelStopScreenEffectType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EVisualNovelStopScreenEffectType.Persistent;
			return false;
		}
		if (name == "Persistent")
		{
			value = EVisualNovelStopScreenEffectType.Persistent;
			return true;
		}
		value = EVisualNovelStopScreenEffectType.Persistent;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Persistent" };
	}

	public static EVisualNovelStopScreenEffectType[] GetValues()
	{
		return new EVisualNovelStopScreenEffectType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Persistent" };
	}
}
