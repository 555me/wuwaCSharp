using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public static class EDropCatchRobotAnimStateExtensions
{
	public static string ToEnumString(this EDropCatchRobotAnimState value)
	{
		return value switch
		{
			EDropCatchRobotAnimState.HappyLeft => "happy_R", 
			EDropCatchRobotAnimState.HappyRight => "happy_L", 
			EDropCatchRobotAnimState.IdleLeft => "idle_R", 
			EDropCatchRobotAnimState.IdleRight => "idle_L", 
			_ => value.ToString(), 
		};
	}

	public static EDropCatchRobotAnimState FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDropCatchRobotAnimState 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDropCatchRobotAnimState value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDropCatchRobotAnimState.HappyLeft;
			return false;
		}
		switch (name)
		{
		case "happy_R":
			value = EDropCatchRobotAnimState.HappyLeft;
			return true;
		case "happy_L":
			value = EDropCatchRobotAnimState.HappyRight;
			return true;
		case "idle_R":
			value = EDropCatchRobotAnimState.IdleLeft;
			return true;
		case "idle_L":
			value = EDropCatchRobotAnimState.IdleRight;
			return true;
		default:
			value = EDropCatchRobotAnimState.HappyLeft;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "happy_R", "happy_L", "idle_R", "idle_L" };
	}

	public static EDropCatchRobotAnimState[] GetValues()
	{
		return new EDropCatchRobotAnimState[4]
		{
			EDropCatchRobotAnimState.HappyLeft,
			EDropCatchRobotAnimState.HappyRight,
			EDropCatchRobotAnimState.IdleLeft,
			EDropCatchRobotAnimState.IdleRight
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "HappyLeft", "HappyRight", "IdleLeft", "IdleRight" };
	}
}
