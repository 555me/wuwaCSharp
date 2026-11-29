using System;

namespace Aki.TDConfigMgr.Component;

public static class EConveyorBeltMoveTypeExtensions
{
	public static string ToEnumString(this EConveyorBeltMoveType value)
	{
		if (value == EConveyorBeltMoveType.FixSpeed)
		{
			return "FixSpeed";
		}
		return value.ToString();
	}

	public static EConveyorBeltMoveType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EConveyorBeltMoveType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EConveyorBeltMoveType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EConveyorBeltMoveType.FixSpeed;
			return false;
		}
		if (name == "FixSpeed")
		{
			value = EConveyorBeltMoveType.FixSpeed;
			return true;
		}
		value = EConveyorBeltMoveType.FixSpeed;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "FixSpeed" };
	}

	public static EConveyorBeltMoveType[] GetValues()
	{
		return new EConveyorBeltMoveType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "FixSpeed" };
	}
}
