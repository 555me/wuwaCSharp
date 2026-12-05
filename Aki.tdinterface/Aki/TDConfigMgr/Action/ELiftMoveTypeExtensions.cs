using System;

namespace Aki.TDConfigMgr.Action;

public static class ELiftMoveTypeExtensions
{
	public static string ToEnumString(this ELiftMoveType value)
	{
		return value switch
		{
			ELiftMoveType.Default => "Default", 
			ELiftMoveType.Teleport => "Teleport", 
			ELiftMoveType.CustomSpeed => "CustomSpeed", 
			ELiftMoveType.Circular => "Circular", 
			_ => value.ToString(), 
		};
	}

	public static ELiftMoveType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELiftMoveType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELiftMoveType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELiftMoveType.Default;
			return false;
		}
		switch (name)
		{
		case "Default":
			value = ELiftMoveType.Default;
			return true;
		case "Teleport":
			value = ELiftMoveType.Teleport;
			return true;
		case "CustomSpeed":
			value = ELiftMoveType.CustomSpeed;
			return true;
		case "Circular":
			value = ELiftMoveType.Circular;
			return true;
		default:
			value = ELiftMoveType.Default;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Default", "Teleport", "CustomSpeed", "Circular" };
	}

	public static ELiftMoveType[] GetValues()
	{
		return new ELiftMoveType[4]
		{
			ELiftMoveType.Default,
			ELiftMoveType.Teleport,
			ELiftMoveType.CustomSpeed,
			ELiftMoveType.Circular
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Default", "Teleport", "CustomSpeed", "Circular" };
	}
}
