using System;

namespace Aki.TDConfigMgr.Component;

public static class ERotateAxisExtensions
{
	public static string ToEnumString(this ERotateAxis value)
	{
		return value switch
		{
			ERotateAxis.Yaw => "Yaw", 
			ERotateAxis.Pitch => "Pitch", 
			ERotateAxis.Roll => "Roll", 
			_ => value.ToString(), 
		};
	}

	public static ERotateAxis FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERotateAxis 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERotateAxis value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERotateAxis.Yaw;
			return false;
		}
		switch (name)
		{
		case "Yaw":
			value = ERotateAxis.Yaw;
			return true;
		case "Pitch":
			value = ERotateAxis.Pitch;
			return true;
		case "Roll":
			value = ERotateAxis.Roll;
			return true;
		default:
			value = ERotateAxis.Yaw;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Yaw", "Pitch", "Roll" };
	}

	public static ERotateAxis[] GetValues()
	{
		return new ERotateAxis[3]
		{
			ERotateAxis.Yaw,
			ERotateAxis.Pitch,
			ERotateAxis.Roll
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Yaw", "Pitch", "Roll" };
	}
}
