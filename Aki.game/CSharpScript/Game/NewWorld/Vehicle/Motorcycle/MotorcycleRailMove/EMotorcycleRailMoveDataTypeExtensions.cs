using System;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle.MotorcycleRailMove;

public static class EMotorcycleRailMoveDataTypeExtensions
{
	public static string ToEnumString(this EMotorcycleRailMoveDataType value)
	{
		return value switch
		{
			EMotorcycleRailMoveDataType.AccelerateAlongRail => "AccelerateAlongRail", 
			EMotorcycleRailMoveDataType.JumpToRail => "JumpToRail", 
			EMotorcycleRailMoveDataType.SwitchRail => "SwitchRail", 
			EMotorcycleRailMoveDataType.JumpAlongRail => "JumpAlongRail", 
			EMotorcycleRailMoveDataType.SimpleMoveToRail => "SimpleMoveToRail", 
			EMotorcycleRailMoveDataType.JumpFromRail => "JumpFromRail", 
			_ => value.ToString(), 
		};
	}

	public static EMotorcycleRailMoveDataType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMotorcycleRailMoveDataType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMotorcycleRailMoveDataType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMotorcycleRailMoveDataType.AccelerateAlongRail;
			return false;
		}
		switch (name)
		{
		case "AccelerateAlongRail":
			value = EMotorcycleRailMoveDataType.AccelerateAlongRail;
			return true;
		case "JumpToRail":
			value = EMotorcycleRailMoveDataType.JumpToRail;
			return true;
		case "SwitchRail":
			value = EMotorcycleRailMoveDataType.SwitchRail;
			return true;
		case "JumpAlongRail":
			value = EMotorcycleRailMoveDataType.JumpAlongRail;
			return true;
		case "SimpleMoveToRail":
			value = EMotorcycleRailMoveDataType.SimpleMoveToRail;
			return true;
		case "JumpFromRail":
			value = EMotorcycleRailMoveDataType.JumpFromRail;
			return true;
		default:
			value = EMotorcycleRailMoveDataType.AccelerateAlongRail;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[6] { "AccelerateAlongRail", "JumpToRail", "SwitchRail", "JumpAlongRail", "SimpleMoveToRail", "JumpFromRail" };
	}

	public static EMotorcycleRailMoveDataType[] GetValues()
	{
		return new EMotorcycleRailMoveDataType[6]
		{
			EMotorcycleRailMoveDataType.AccelerateAlongRail,
			EMotorcycleRailMoveDataType.JumpToRail,
			EMotorcycleRailMoveDataType.SwitchRail,
			EMotorcycleRailMoveDataType.JumpAlongRail,
			EMotorcycleRailMoveDataType.SimpleMoveToRail,
			EMotorcycleRailMoveDataType.JumpFromRail
		};
	}

	public static string[] GetNames()
	{
		return new string[6] { "AccelerateAlongRail", "JumpToRail", "SwitchRail", "JumpAlongRail", "SimpleMoveToRail", "JumpFromRail" };
	}
}
