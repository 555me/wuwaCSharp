using System;

namespace Aki.TDConfigMgr.Action;

public static class EBlackScreenWhiteTextStartAnimNameExtensions
{
	public static string ToEnumString(this EBlackScreenWhiteTextStartAnimName value)
	{
		return value switch
		{
			EBlackScreenWhiteTextStartAnimName.Start01 => "Start01", 
			EBlackScreenWhiteTextStartAnimName.Start02 => "Start02", 
			EBlackScreenWhiteTextStartAnimName.Start03 => "Start03", 
			_ => value.ToString(), 
		};
	}

	public static EBlackScreenWhiteTextStartAnimName FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EBlackScreenWhiteTextStartAnimName 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EBlackScreenWhiteTextStartAnimName value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EBlackScreenWhiteTextStartAnimName.Start01;
			return false;
		}
		switch (name)
		{
		case "Start01":
			value = EBlackScreenWhiteTextStartAnimName.Start01;
			return true;
		case "Start02":
			value = EBlackScreenWhiteTextStartAnimName.Start02;
			return true;
		case "Start03":
			value = EBlackScreenWhiteTextStartAnimName.Start03;
			return true;
		default:
			value = EBlackScreenWhiteTextStartAnimName.Start01;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Start01", "Start02", "Start03" };
	}

	public static EBlackScreenWhiteTextStartAnimName[] GetValues()
	{
		return new EBlackScreenWhiteTextStartAnimName[3]
		{
			EBlackScreenWhiteTextStartAnimName.Start01,
			EBlackScreenWhiteTextStartAnimName.Start02,
			EBlackScreenWhiteTextStartAnimName.Start03
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Start01", "Start02", "Start03" };
	}
}
