using System;

namespace Aki.TDConfigMgr.Quest;

public static class EPlayerMovementModeExtensions
{
	public static string ToEnumString(this EPlayerMovementMode value)
	{
		return value switch
		{
			EPlayerMovementMode.Ski => "Ski", 
			EPlayerMovementMode.WingSuitFly => "WingSuitFly", 
			EPlayerMovementMode.Rail => "Rail", 
			_ => value.ToString(), 
		};
	}

	public static EPlayerMovementMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPlayerMovementMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPlayerMovementMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPlayerMovementMode.Ski;
			return false;
		}
		switch (name)
		{
		case "Ski":
			value = EPlayerMovementMode.Ski;
			return true;
		case "WingSuitFly":
			value = EPlayerMovementMode.WingSuitFly;
			return true;
		case "Rail":
			value = EPlayerMovementMode.Rail;
			return true;
		default:
			value = EPlayerMovementMode.Ski;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Ski", "WingSuitFly", "Rail" };
	}

	public static EPlayerMovementMode[] GetValues()
	{
		return new EPlayerMovementMode[3]
		{
			EPlayerMovementMode.Ski,
			EPlayerMovementMode.WingSuitFly,
			EPlayerMovementMode.Rail
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Ski", "WingSuitFly", "Rail" };
	}
}
