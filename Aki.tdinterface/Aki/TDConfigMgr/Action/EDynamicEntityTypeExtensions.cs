using System;

namespace Aki.TDConfigMgr.Action;

public static class EDynamicEntityTypeExtensions
{
	public static string ToEnumString(this EDynamicEntityType value)
	{
		if (value == EDynamicEntityType.VisionDisplay)
		{
			return "VisionDisplay";
		}
		return value.ToString();
	}

	public static EDynamicEntityType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDynamicEntityType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDynamicEntityType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDynamicEntityType.VisionDisplay;
			return false;
		}
		if (name == "VisionDisplay")
		{
			value = EDynamicEntityType.VisionDisplay;
			return true;
		}
		value = EDynamicEntityType.VisionDisplay;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "VisionDisplay" };
	}

	public static EDynamicEntityType[] GetValues()
	{
		return new EDynamicEntityType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "VisionDisplay" };
	}
}
