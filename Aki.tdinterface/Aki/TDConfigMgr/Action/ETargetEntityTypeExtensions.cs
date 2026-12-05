using System;

namespace Aki.TDConfigMgr.Action;

public static class ETargetEntityTypeExtensions
{
	public static string ToEnumString(this ETargetEntityType value)
	{
		return value switch
		{
			ETargetEntityType.Target => "Target", 
			ETargetEntityType.Self => "Self", 
			ETargetEntityType.Triggered => "Triggered", 
			ETargetEntityType.Player => "Player", 
			ETargetEntityType.Vehicle => "Vehicle", 
			_ => value.ToString(), 
		};
	}

	public static ETargetEntityType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETargetEntityType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETargetEntityType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETargetEntityType.Target;
			return false;
		}
		switch (name)
		{
		case "Target":
			value = ETargetEntityType.Target;
			return true;
		case "Self":
			value = ETargetEntityType.Self;
			return true;
		case "Triggered":
			value = ETargetEntityType.Triggered;
			return true;
		case "Player":
			value = ETargetEntityType.Player;
			return true;
		case "Vehicle":
			value = ETargetEntityType.Vehicle;
			return true;
		default:
			value = ETargetEntityType.Target;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "Target", "Self", "Triggered", "Player", "Vehicle" };
	}

	public static ETargetEntityType[] GetValues()
	{
		return new ETargetEntityType[5]
		{
			ETargetEntityType.Target,
			ETargetEntityType.Self,
			ETargetEntityType.Triggered,
			ETargetEntityType.Player,
			ETargetEntityType.Vehicle
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "Target", "Self", "Triggered", "Player", "Vehicle" };
	}
}
