using System;

namespace Aki.TDConfigMgr.Action;

public static class EPromptStyleExtensions
{
	public static string ToEnumString(this EPromptStyle value)
	{
		return value switch
		{
			EPromptStyle.Default => "Default", 
			EPromptStyle.Photo => "Photo", 
			EPromptStyle.Battle => "Battle", 
			EPromptStyle.Battle2 => "Battle2", 
			_ => value.ToString(), 
		};
	}

	public static EPromptStyle FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPromptStyle 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPromptStyle value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPromptStyle.Default;
			return false;
		}
		switch (name)
		{
		case "Default":
			value = EPromptStyle.Default;
			return true;
		case "Photo":
			value = EPromptStyle.Photo;
			return true;
		case "Battle":
			value = EPromptStyle.Battle;
			return true;
		case "Battle2":
			value = EPromptStyle.Battle2;
			return true;
		default:
			value = EPromptStyle.Default;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Default", "Photo", "Battle", "Battle2" };
	}

	public static EPromptStyle[] GetValues()
	{
		return new EPromptStyle[4]
		{
			EPromptStyle.Default,
			EPromptStyle.Photo,
			EPromptStyle.Battle,
			EPromptStyle.Battle2
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Default", "Photo", "Battle", "Battle2" };
	}
}
