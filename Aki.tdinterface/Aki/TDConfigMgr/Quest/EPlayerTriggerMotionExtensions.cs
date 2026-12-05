using System;

namespace Aki.TDConfigMgr.Quest;

public static class EPlayerTriggerMotionExtensions
{
	public static string ToEnumString(this EPlayerTriggerMotion value)
	{
		return value switch
		{
			EPlayerTriggerMotion.GroundSprint => "GroundSprint", 
			EPlayerTriggerMotion.GroundBackstep => "GroundBackstep", 
			EPlayerTriggerMotion.GroundLand => "GroundLand", 
			EPlayerTriggerMotion.AirJump => "AirJump", 
			EPlayerTriggerMotion.AirSprint => "AirSprint", 
			EPlayerTriggerMotion.AirBackflip => "AirBackflip", 
			EPlayerTriggerMotion.ClimbLeap => "ClimbLeap", 
			EPlayerTriggerMotion.ClimbTop => "ClimbTop", 
			EPlayerTriggerMotion.LimitDodge => "LimitDodge", 
			EPlayerTriggerMotion.CounterAttack => "CounterAttack", 
			_ => value.ToString(), 
		};
	}

	public static EPlayerTriggerMotion FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPlayerTriggerMotion 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPlayerTriggerMotion value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPlayerTriggerMotion.GroundSprint;
			return false;
		}
		switch (name)
		{
		case "GroundSprint":
			value = EPlayerTriggerMotion.GroundSprint;
			return true;
		case "GroundBackstep":
			value = EPlayerTriggerMotion.GroundBackstep;
			return true;
		case "GroundLand":
			value = EPlayerTriggerMotion.GroundLand;
			return true;
		case "AirJump":
			value = EPlayerTriggerMotion.AirJump;
			return true;
		case "AirSprint":
			value = EPlayerTriggerMotion.AirSprint;
			return true;
		case "AirBackflip":
			value = EPlayerTriggerMotion.AirBackflip;
			return true;
		case "ClimbLeap":
			value = EPlayerTriggerMotion.ClimbLeap;
			return true;
		case "ClimbTop":
			value = EPlayerTriggerMotion.ClimbTop;
			return true;
		case "LimitDodge":
			value = EPlayerTriggerMotion.LimitDodge;
			return true;
		case "CounterAttack":
			value = EPlayerTriggerMotion.CounterAttack;
			return true;
		default:
			value = EPlayerTriggerMotion.GroundSprint;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[10] { "GroundSprint", "GroundBackstep", "GroundLand", "AirJump", "AirSprint", "AirBackflip", "ClimbLeap", "ClimbTop", "LimitDodge", "CounterAttack" };
	}

	public static EPlayerTriggerMotion[] GetValues()
	{
		return new EPlayerTriggerMotion[10]
		{
			EPlayerTriggerMotion.GroundSprint,
			EPlayerTriggerMotion.GroundBackstep,
			EPlayerTriggerMotion.GroundLand,
			EPlayerTriggerMotion.AirJump,
			EPlayerTriggerMotion.AirSprint,
			EPlayerTriggerMotion.AirBackflip,
			EPlayerTriggerMotion.ClimbLeap,
			EPlayerTriggerMotion.ClimbTop,
			EPlayerTriggerMotion.LimitDodge,
			EPlayerTriggerMotion.CounterAttack
		};
	}

	public static string[] GetNames()
	{
		return new string[10] { "GroundSprint", "GroundBackstep", "GroundLand", "AirJump", "AirSprint", "AirBackflip", "ClimbLeap", "ClimbTop", "LimitDodge", "CounterAttack" };
	}
}
