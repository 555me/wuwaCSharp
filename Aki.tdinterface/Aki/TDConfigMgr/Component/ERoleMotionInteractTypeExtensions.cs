using System;

namespace Aki.TDConfigMgr.Component;

public static class ERoleMotionInteractTypeExtensions
{
	public static string ToEnumString(this ERoleMotionInteractType value)
	{
		if (value == ERoleMotionInteractType.PetalGrab)
		{
			return "PetalGrab";
		}
		return value.ToString();
	}

	public static ERoleMotionInteractType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERoleMotionInteractType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERoleMotionInteractType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERoleMotionInteractType.PetalGrab;
			return false;
		}
		if (name == "PetalGrab")
		{
			value = ERoleMotionInteractType.PetalGrab;
			return true;
		}
		value = ERoleMotionInteractType.PetalGrab;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "PetalGrab" };
	}

	public static ERoleMotionInteractType[] GetValues()
	{
		return new ERoleMotionInteractType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "PetalGrab" };
	}
}
