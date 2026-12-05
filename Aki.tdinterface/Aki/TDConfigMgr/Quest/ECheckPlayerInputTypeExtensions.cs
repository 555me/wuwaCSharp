using System;

namespace Aki.TDConfigMgr.Quest;

public static class ECheckPlayerInputTypeExtensions
{
	public static string ToEnumString(this ECheckPlayerInputType value)
	{
		if (value == ECheckPlayerInputType.PressButton)
		{
			return "PressButton";
		}
		return value.ToString();
	}

	public static ECheckPlayerInputType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECheckPlayerInputType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECheckPlayerInputType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECheckPlayerInputType.PressButton;
			return false;
		}
		if (name == "PressButton")
		{
			value = ECheckPlayerInputType.PressButton;
			return true;
		}
		value = ECheckPlayerInputType.PressButton;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "PressButton" };
	}

	public static ECheckPlayerInputType[] GetValues()
	{
		return new ECheckPlayerInputType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "PressButton" };
	}
}
