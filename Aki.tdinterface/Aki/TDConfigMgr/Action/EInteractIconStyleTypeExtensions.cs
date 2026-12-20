using System;

namespace Aki.TDConfigMgr.Action;

public static class EInteractIconStyleTypeExtensions
{
	public static string ToEnumString(this EInteractIconStyleType value)
	{
		if (value == EInteractIconStyleType.VisionSetSelect)
		{
			return "VisionSetSelect";
		}
		return value.ToString();
	}

	public static EInteractIconStyleType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EInteractIconStyleType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EInteractIconStyleType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EInteractIconStyleType.VisionSetSelect;
			return false;
		}
		if (name == "VisionSetSelect")
		{
			value = EInteractIconStyleType.VisionSetSelect;
			return true;
		}
		value = EInteractIconStyleType.VisionSetSelect;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "VisionSetSelect" };
	}

	public static EInteractIconStyleType[] GetValues()
	{
		return new EInteractIconStyleType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "VisionSetSelect" };
	}
}
