using System;

namespace Aki.TDConfigMgr.Component;

public static class EInteractScreenDetectShapeExtensions
{
	public static string ToEnumString(this EInteractScreenDetectShape value)
	{
		if (value == EInteractScreenDetectShape.Circle)
		{
			return "Circle";
		}
		return value.ToString();
	}

	public static EInteractScreenDetectShape FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EInteractScreenDetectShape 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EInteractScreenDetectShape value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EInteractScreenDetectShape.Circle;
			return false;
		}
		if (name == "Circle")
		{
			value = EInteractScreenDetectShape.Circle;
			return true;
		}
		value = EInteractScreenDetectShape.Circle;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Circle" };
	}

	public static EInteractScreenDetectShape[] GetValues()
	{
		return new EInteractScreenDetectShape[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Circle" };
	}
}
