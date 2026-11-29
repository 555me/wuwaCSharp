using System;

namespace Aki.TDConfigMgr.Action;

public static class EBlendAnimStateExtensions
{
	public static string ToEnumString(this EBlendAnimState value)
	{
		return value switch
		{
			EBlendAnimState.CombatIdle => "CombatIdle", 
			EBlendAnimState.Fall => "Fall", 
			EBlendAnimState.Slide => "Slide", 
			EBlendAnimState.Run => "Run", 
			EBlendAnimState.Walk => "Walk", 
			_ => value.ToString(), 
		};
	}

	public static EBlendAnimState FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EBlendAnimState 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EBlendAnimState value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EBlendAnimState.CombatIdle;
			return false;
		}
		switch (name)
		{
		case "CombatIdle":
			value = EBlendAnimState.CombatIdle;
			return true;
		case "Fall":
			value = EBlendAnimState.Fall;
			return true;
		case "Slide":
			value = EBlendAnimState.Slide;
			return true;
		case "Run":
			value = EBlendAnimState.Run;
			return true;
		case "Walk":
			value = EBlendAnimState.Walk;
			return true;
		default:
			value = EBlendAnimState.CombatIdle;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "CombatIdle", "Fall", "Slide", "Run", "Walk" };
	}

	public static EBlendAnimState[] GetValues()
	{
		return new EBlendAnimState[5]
		{
			EBlendAnimState.CombatIdle,
			EBlendAnimState.Fall,
			EBlendAnimState.Slide,
			EBlendAnimState.Run,
			EBlendAnimState.Walk
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "CombatIdle", "Fall", "Slide", "Run", "Walk" };
	}
}
