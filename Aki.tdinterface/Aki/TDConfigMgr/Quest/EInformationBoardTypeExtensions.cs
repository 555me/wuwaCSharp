using System;

namespace Aki.TDConfigMgr.Quest;

public static class EInformationBoardTypeExtensions
{
	public static string ToEnumString(this EInformationBoardType value)
	{
		if (value == EInformationBoardType.DangoAbyss)
		{
			return "DangoAbyss";
		}
		return value.ToString();
	}

	public static EInformationBoardType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EInformationBoardType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EInformationBoardType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EInformationBoardType.DangoAbyss;
			return false;
		}
		if (name == "DangoAbyss")
		{
			value = EInformationBoardType.DangoAbyss;
			return true;
		}
		value = EInformationBoardType.DangoAbyss;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "DangoAbyss" };
	}

	public static EInformationBoardType[] GetValues()
	{
		return new EInformationBoardType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "DangoAbyss" };
	}
}
