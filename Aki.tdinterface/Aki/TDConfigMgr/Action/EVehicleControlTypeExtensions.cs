using System;

namespace Aki.TDConfigMgr.Action;

public static class EVehicleControlTypeExtensions
{
	public static string ToEnumString(this EVehicleControlType value)
	{
		return value switch
		{
			EVehicleControlType.EnterPathMoving => "EnterPathMoving", 
			EVehicleControlType.ExitPathMoving => "ExitPathMoving", 
			_ => value.ToString(), 
		};
	}

	public static EVehicleControlType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EVehicleControlType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EVehicleControlType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EVehicleControlType.EnterPathMoving;
			return false;
		}
		if (!(name == "EnterPathMoving"))
		{
			if (name == "ExitPathMoving")
			{
				value = EVehicleControlType.ExitPathMoving;
				return true;
			}
			value = EVehicleControlType.EnterPathMoving;
			return false;
		}
		value = EVehicleControlType.EnterPathMoving;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "EnterPathMoving", "ExitPathMoving" };
	}

	public static EVehicleControlType[] GetValues()
	{
		return new EVehicleControlType[2]
		{
			EVehicleControlType.EnterPathMoving,
			EVehicleControlType.ExitPathMoving
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "EnterPathMoving", "ExitPathMoving" };
	}
}
