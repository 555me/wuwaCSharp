using System;

namespace Aki.TDConfigMgr.Quest;

public static class ESystemPromptTypeExtensions
{
	public static string ToEnumString(this ESystemPromptType value)
	{
		if (value == ESystemPromptType.AreaName)
		{
			return "AreaName";
		}
		return value.ToString();
	}

	public static ESystemPromptType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESystemPromptType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESystemPromptType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESystemPromptType.AreaName;
			return false;
		}
		if (name == "AreaName")
		{
			value = ESystemPromptType.AreaName;
			return true;
		}
		value = ESystemPromptType.AreaName;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "AreaName" };
	}

	public static ESystemPromptType[] GetValues()
	{
		return new ESystemPromptType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "AreaName" };
	}
}
