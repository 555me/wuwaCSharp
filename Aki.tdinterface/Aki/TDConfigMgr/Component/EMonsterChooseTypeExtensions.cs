using System;

namespace Aki.TDConfigMgr.Component;

public static class EMonsterChooseTypeExtensions
{
	public static string ToEnumString(this EMonsterChooseType value)
	{
		if (value == EMonsterChooseType.RandomPoolChoose)
		{
			return "RandomPoolChoose";
		}
		return value.ToString();
	}

	public static EMonsterChooseType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMonsterChooseType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMonsterChooseType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMonsterChooseType.RandomPoolChoose;
			return false;
		}
		if (name == "RandomPoolChoose")
		{
			value = EMonsterChooseType.RandomPoolChoose;
			return true;
		}
		value = EMonsterChooseType.RandomPoolChoose;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "RandomPoolChoose" };
	}

	public static EMonsterChooseType[] GetValues()
	{
		return new EMonsterChooseType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "RandomPoolChoose" };
	}
}
