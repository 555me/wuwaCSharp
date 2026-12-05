using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public static class EDropCatchTextIdExtensions
{
	public static string ToEnumString(this EDropCatchTextId value)
	{
		if (value == EDropCatchTextId.TextScoreLevel)
		{
			return "DropCatch_ScoreLevel";
		}
		return value.ToString();
	}

	public static EDropCatchTextId FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDropCatchTextId 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDropCatchTextId value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDropCatchTextId.TextScoreLevel;
			return false;
		}
		if (name == "DropCatch_ScoreLevel")
		{
			value = EDropCatchTextId.TextScoreLevel;
			return true;
		}
		value = EDropCatchTextId.TextScoreLevel;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "DropCatch_ScoreLevel" };
	}

	public static EDropCatchTextId[] GetValues()
	{
		return new EDropCatchTextId[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "TextScoreLevel" };
	}
}
