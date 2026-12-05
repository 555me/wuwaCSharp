using System;

namespace Aki.TDConfigMgr.Component;

public static class ETriggerKeyExtensions
{
	public static string ToEnumString(this ETriggerKey value)
	{
		return value switch
		{
			ETriggerKey.Left => "Left", 
			ETriggerKey.Right => "Right", 
			ETriggerKey.Jump => "Jump", 
			_ => value.ToString(), 
		};
	}

	public static ETriggerKey FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETriggerKey 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETriggerKey value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETriggerKey.Left;
			return false;
		}
		switch (name)
		{
		case "Left":
			value = ETriggerKey.Left;
			return true;
		case "Right":
			value = ETriggerKey.Right;
			return true;
		case "Jump":
			value = ETriggerKey.Jump;
			return true;
		default:
			value = ETriggerKey.Left;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Left", "Right", "Jump" };
	}

	public static ETriggerKey[] GetValues()
	{
		return new ETriggerKey[3]
		{
			ETriggerKey.Left,
			ETriggerKey.Right,
			ETriggerKey.Jump
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Left", "Right", "Jump" };
	}
}
