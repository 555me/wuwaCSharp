using System;

namespace Aki.TDConfigMgr.Quest;

public static class EFlipperSystemVarExtensions
{
	public static string ToEnumString(this EFlipperSystemVar value)
	{
		if (value == EFlipperSystemVar.LifeRemain)
		{
			return "LifeRemain";
		}
		return value.ToString();
	}

	public static EFlipperSystemVar FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFlipperSystemVar 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFlipperSystemVar value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFlipperSystemVar.LifeRemain;
			return false;
		}
		if (name == "LifeRemain")
		{
			value = EFlipperSystemVar.LifeRemain;
			return true;
		}
		value = EFlipperSystemVar.LifeRemain;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "LifeRemain" };
	}

	public static EFlipperSystemVar[] GetValues()
	{
		return new EFlipperSystemVar[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "LifeRemain" };
	}
}
