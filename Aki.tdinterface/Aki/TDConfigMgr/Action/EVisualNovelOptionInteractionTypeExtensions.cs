using System;

namespace Aki.TDConfigMgr.Action;

public static class EVisualNovelOptionInteractionTypeExtensions
{
	public static string ToEnumString(this EVisualNovelOptionInteractionType value)
	{
		if (value == EVisualNovelOptionInteractionType.HideAndAutoSelect)
		{
			return "HideAndAutoSelect";
		}
		return value.ToString();
	}

	public static EVisualNovelOptionInteractionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EVisualNovelOptionInteractionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EVisualNovelOptionInteractionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EVisualNovelOptionInteractionType.HideAndAutoSelect;
			return false;
		}
		if (name == "HideAndAutoSelect")
		{
			value = EVisualNovelOptionInteractionType.HideAndAutoSelect;
			return true;
		}
		value = EVisualNovelOptionInteractionType.HideAndAutoSelect;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "HideAndAutoSelect" };
	}

	public static EVisualNovelOptionInteractionType[] GetValues()
	{
		return new EVisualNovelOptionInteractionType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "HideAndAutoSelect" };
	}
}
