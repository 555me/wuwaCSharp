using System;

namespace Aki.TDConfigMgr.Component;

public static class EGraph3dTypeExtensions
{
	public static string ToEnumString(this EGraph3dType value)
	{
		if (value == EGraph3dType.Normal)
		{
			return "Normal";
		}
		return value.ToString();
	}

	public static EGraph3dType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EGraph3dType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EGraph3dType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EGraph3dType.Normal;
			return false;
		}
		if (name == "Normal")
		{
			value = EGraph3dType.Normal;
			return true;
		}
		value = EGraph3dType.Normal;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Normal" };
	}

	public static EGraph3dType[] GetValues()
	{
		return new EGraph3dType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Normal" };
	}
}
