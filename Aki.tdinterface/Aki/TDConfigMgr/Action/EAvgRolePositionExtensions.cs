using System;

namespace Aki.TDConfigMgr.Action;

public static class EAvgRolePositionExtensions
{
	public static string ToEnumString(this EAvgRolePosition value)
	{
		return value switch
		{
			EAvgRolePosition.Center => "Center", 
			EAvgRolePosition.Left1 => "Left1", 
			EAvgRolePosition.Left2 => "Left2", 
			EAvgRolePosition.Right1 => "Right1", 
			EAvgRolePosition.Right2 => "Right2", 
			_ => value.ToString(), 
		};
	}

	public static EAvgRolePosition FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAvgRolePosition 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAvgRolePosition value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAvgRolePosition.Center;
			return false;
		}
		switch (name)
		{
		case "Center":
			value = EAvgRolePosition.Center;
			return true;
		case "Left1":
			value = EAvgRolePosition.Left1;
			return true;
		case "Left2":
			value = EAvgRolePosition.Left2;
			return true;
		case "Right1":
			value = EAvgRolePosition.Right1;
			return true;
		case "Right2":
			value = EAvgRolePosition.Right2;
			return true;
		default:
			value = EAvgRolePosition.Center;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "Center", "Left1", "Left2", "Right1", "Right2" };
	}

	public static EAvgRolePosition[] GetValues()
	{
		return new EAvgRolePosition[5]
		{
			EAvgRolePosition.Center,
			EAvgRolePosition.Left1,
			EAvgRolePosition.Left2,
			EAvgRolePosition.Right1,
			EAvgRolePosition.Right2
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "Center", "Left1", "Left2", "Right1", "Right2" };
	}
}
