using System;

namespace Aki.TDConfigMgr.Action;

public static class EFontSizeExtensions
{
	public static string ToEnumString(this EFontSize value)
	{
		return value switch
		{
			EFontSize.Small => "Small", 
			EFontSize.Middle => "Middle", 
			EFontSize.Big => "Big", 
			_ => value.ToString(), 
		};
	}

	public static EFontSize FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFontSize 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFontSize value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFontSize.Small;
			return false;
		}
		switch (name)
		{
		case "Small":
			value = EFontSize.Small;
			return true;
		case "Middle":
			value = EFontSize.Middle;
			return true;
		case "Big":
			value = EFontSize.Big;
			return true;
		default:
			value = EFontSize.Small;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Small", "Middle", "Big" };
	}

	public static EFontSize[] GetValues()
	{
		return new EFontSize[3]
		{
			EFontSize.Small,
			EFontSize.Middle,
			EFontSize.Big
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Small", "Middle", "Big" };
	}
}
