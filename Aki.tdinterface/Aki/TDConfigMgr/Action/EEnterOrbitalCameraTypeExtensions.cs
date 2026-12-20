using System;

namespace Aki.TDConfigMgr.Action;

public static class EEnterOrbitalCameraTypeExtensions
{
	public static string ToEnumString(this EEnterOrbitalCameraType value)
	{
		return value switch
		{
			EEnterOrbitalCameraType.ControlByMove => "ControlByMove", 
			EEnterOrbitalCameraType.ControlBySpline => "ControlBySpline", 
			_ => value.ToString(), 
		};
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
		if (!(name == "ControlByMove"))
		{
			if (name == "ControlBySpline")
			{
				value = EEnterOrbitalCameraType.ControlBySpline;
				return true;
			}
			value = EEnterOrbitalCameraType.ControlByMove;
			return false;
		}
		value = EEnterOrbitalCameraType.ControlByMove;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "ControlByMove", "ControlBySpline" };
	}

	public static EEnterOrbitalCameraType[] GetValues()
	{
		return new EEnterOrbitalCameraType[2]
		{
			EEnterOrbitalCameraType.ControlByMove,
			EEnterOrbitalCameraType.ControlBySpline
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "ControlByMove", "ControlBySpline" };
	}
}
