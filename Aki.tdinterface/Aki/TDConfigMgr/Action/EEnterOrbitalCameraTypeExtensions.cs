using System;

namespace Aki.TDConfigMgr.Action;

public static class EEnterOrbitalCameraTypeExtensions
{
	public static string ToEnumString(this EEnterOrbitalCameraType value)
	{
		if (value == EEnterOrbitalCameraType.ControlByMove)
		{
			return "ControlByMove";
		}
		return value.ToString();
	}

	public static EEnterOrbitalCameraType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EEnterOrbitalCameraType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EEnterOrbitalCameraType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EEnterOrbitalCameraType.ControlByMove;
			return false;
		}
		if (name == "ControlByMove")
		{
			value = EEnterOrbitalCameraType.ControlByMove;
			return true;
		}
		value = EEnterOrbitalCameraType.ControlByMove;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "ControlByMove" };
	}

	public static EEnterOrbitalCameraType[] GetValues()
	{
		return new EEnterOrbitalCameraType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "ControlByMove" };
	}
}
