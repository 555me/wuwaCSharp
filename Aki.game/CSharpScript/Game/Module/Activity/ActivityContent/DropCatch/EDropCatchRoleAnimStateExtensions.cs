using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public static class EDropCatchRoleAnimStateExtensions
{
	public static string ToEnumString(this EDropCatchRoleAnimState value)
	{
		return value switch
		{
			EDropCatchRoleAnimState.IdleBowlLeft => "idle_bowl_R", 
			EDropCatchRoleAnimState.IdleBowlRight => "idle_bowl_L", 
			EDropCatchRoleAnimState.WalkBowlLeft => "walk_bowl_R", 
			EDropCatchRoleAnimState.WalkBowlRight => "walk_bowl_L", 
			EDropCatchRoleAnimState.IdleLeft => "idle_R", 
			EDropCatchRoleAnimState.IdleRight => "idle_L", 
			EDropCatchRoleAnimState.WalkLeft => "walk_R", 
			EDropCatchRoleAnimState.WalkRight => "walk_L", 
			_ => value.ToString(), 
		};
	}

	public static EDropCatchRoleAnimState FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDropCatchRoleAnimState 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDropCatchRoleAnimState value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDropCatchRoleAnimState.IdleBowlLeft;
			return false;
		}
		switch (name)
		{
		case "idle_bowl_R":
			value = EDropCatchRoleAnimState.IdleBowlLeft;
			return true;
		case "idle_bowl_L":
			value = EDropCatchRoleAnimState.IdleBowlRight;
			return true;
		case "walk_bowl_R":
			value = EDropCatchRoleAnimState.WalkBowlLeft;
			return true;
		case "walk_bowl_L":
			value = EDropCatchRoleAnimState.WalkBowlRight;
			return true;
		case "idle_R":
			value = EDropCatchRoleAnimState.IdleLeft;
			return true;
		case "idle_L":
			value = EDropCatchRoleAnimState.IdleRight;
			return true;
		case "walk_R":
			value = EDropCatchRoleAnimState.WalkLeft;
			return true;
		case "walk_L":
			value = EDropCatchRoleAnimState.WalkRight;
			return true;
		default:
			value = EDropCatchRoleAnimState.IdleBowlLeft;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[8] { "idle_bowl_R", "idle_bowl_L", "walk_bowl_R", "walk_bowl_L", "idle_R", "idle_L", "walk_R", "walk_L" };
	}

	public static EDropCatchRoleAnimState[] GetValues()
	{
		return new EDropCatchRoleAnimState[8]
		{
			EDropCatchRoleAnimState.IdleBowlLeft,
			EDropCatchRoleAnimState.IdleBowlRight,
			EDropCatchRoleAnimState.WalkBowlLeft,
			EDropCatchRoleAnimState.WalkBowlRight,
			EDropCatchRoleAnimState.IdleLeft,
			EDropCatchRoleAnimState.IdleRight,
			EDropCatchRoleAnimState.WalkLeft,
			EDropCatchRoleAnimState.WalkRight
		};
	}

	public static string[] GetNames()
	{
		return new string[8] { "IdleBowlLeft", "IdleBowlRight", "WalkBowlLeft", "WalkBowlRight", "IdleLeft", "IdleRight", "WalkLeft", "WalkRight" };
	}
}
