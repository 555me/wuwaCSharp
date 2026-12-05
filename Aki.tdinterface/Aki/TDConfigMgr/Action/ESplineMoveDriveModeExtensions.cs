using System;

namespace Aki.TDConfigMgr.Action;

public static class ESplineMoveDriveModeExtensions
{
	public static string ToEnumString(this ESplineMoveDriveMode value)
	{
		return value switch
		{
			ESplineMoveDriveMode.InputDriven => "InputDriven", 
			ESplineMoveDriveMode.PositionDriven => "PositionDriven", 
			_ => value.ToString(), 
		};
	}

	public static ESplineMoveDriveMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESplineMoveDriveMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESplineMoveDriveMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESplineMoveDriveMode.InputDriven;
			return false;
		}
		if (!(name == "InputDriven"))
		{
			if (name == "PositionDriven")
			{
				value = ESplineMoveDriveMode.PositionDriven;
				return true;
			}
			value = ESplineMoveDriveMode.InputDriven;
			return false;
		}
		value = ESplineMoveDriveMode.InputDriven;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "InputDriven", "PositionDriven" };
	}

	public static ESplineMoveDriveMode[] GetValues()
	{
		return new ESplineMoveDriveMode[2]
		{
			ESplineMoveDriveMode.InputDriven,
			ESplineMoveDriveMode.PositionDriven
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "InputDriven", "PositionDriven" };
	}
}
