using System;

namespace Aki.TDConfigMgr.Action;

public static class EVisualNovelLayoutExtensions
{
	public static string ToEnumString(this EVisualNovelLayout value)
	{
		return value switch
		{
			EVisualNovelLayout.Portrait => "Portrait", 
			EVisualNovelLayout.TextBox => "TextBox", 
			_ => value.ToString(), 
		};
	}

	public static EVisualNovelLayout FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EVisualNovelLayout 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EVisualNovelLayout value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EVisualNovelLayout.Portrait;
			return false;
		}
		if (!(name == "Portrait"))
		{
			if (name == "TextBox")
			{
				value = EVisualNovelLayout.TextBox;
				return true;
			}
			value = EVisualNovelLayout.Portrait;
			return false;
		}
		value = EVisualNovelLayout.Portrait;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Portrait", "TextBox" };
	}

	public static EVisualNovelLayout[] GetValues()
	{
		return new EVisualNovelLayout[2]
		{
			EVisualNovelLayout.Portrait,
			EVisualNovelLayout.TextBox
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Portrait", "TextBox" };
	}
}
