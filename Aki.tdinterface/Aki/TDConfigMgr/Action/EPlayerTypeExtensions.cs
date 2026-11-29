using System;

namespace Aki.TDConfigMgr.Action;

public static class EPlayerTypeExtensions
{
	public static string ToEnumString(this EPlayerType value)
	{
		return value switch
		{
			EPlayerType.P1 => "P1", 
			EPlayerType.P2 => "P2", 
			EPlayerType.P3 => "P3", 
			_ => value.ToString(), 
		};
	}

	public static EPlayerType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPlayerType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPlayerType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPlayerType.P1;
			return false;
		}
		switch (name)
		{
		case "P1":
			value = EPlayerType.P1;
			return true;
		case "P2":
			value = EPlayerType.P2;
			return true;
		case "P3":
			value = EPlayerType.P3;
			return true;
		default:
			value = EPlayerType.P1;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "P1", "P2", "P3" };
	}

	public static EPlayerType[] GetValues()
	{
		return new EPlayerType[3]
		{
			EPlayerType.P1,
			EPlayerType.P2,
			EPlayerType.P3
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "P1", "P2", "P3" };
	}
}
