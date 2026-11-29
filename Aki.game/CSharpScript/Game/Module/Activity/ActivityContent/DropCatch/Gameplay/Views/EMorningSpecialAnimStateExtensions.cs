using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;

public static class EMorningSpecialAnimStateExtensions
{
	public static string ToEnumString(this EMorningSpecialAnimState value)
	{
		return value switch
		{
			EMorningSpecialAnimState.IdleNothingLeft => "idle_nothing_R", 
			EMorningSpecialAnimState.IdleNothingRight => "idle_nothing_L", 
			EMorningSpecialAnimState.WalkNothingLeft => "walk_nothing_R", 
			EMorningSpecialAnimState.WalkNothingRight => "walk_nothing_L", 
			_ => value.ToString(), 
		};
	}

	public static EMorningSpecialAnimState FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMorningSpecialAnimState 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMorningSpecialAnimState value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMorningSpecialAnimState.IdleNothingLeft;
			return false;
		}
		switch (name)
		{
		case "idle_nothing_R":
			value = EMorningSpecialAnimState.IdleNothingLeft;
			return true;
		case "idle_nothing_L":
			value = EMorningSpecialAnimState.IdleNothingRight;
			return true;
		case "walk_nothing_R":
			value = EMorningSpecialAnimState.WalkNothingLeft;
			return true;
		case "walk_nothing_L":
			value = EMorningSpecialAnimState.WalkNothingRight;
			return true;
		default:
			value = EMorningSpecialAnimState.IdleNothingLeft;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "idle_nothing_R", "idle_nothing_L", "walk_nothing_R", "walk_nothing_L" };
	}

	public static EMorningSpecialAnimState[] GetValues()
	{
		return new EMorningSpecialAnimState[4]
		{
			EMorningSpecialAnimState.IdleNothingLeft,
			EMorningSpecialAnimState.IdleNothingRight,
			EMorningSpecialAnimState.WalkNothingLeft,
			EMorningSpecialAnimState.WalkNothingRight
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "IdleNothingLeft", "IdleNothingRight", "WalkNothingLeft", "WalkNothingRight" };
	}
}
