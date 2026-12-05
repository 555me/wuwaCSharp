using System;

namespace Aki.Game.Module.Activity.ActivityContent.Encircle;

public static class ESpineAnimationExtensions
{
	public static string ToEnumString(this ESpineAnimation value)
	{
		return value switch
		{
			ESpineAnimation.Die => "die", 
			ESpineAnimation.Idle => "idle", 
			ESpineAnimation.Sleep => "sleep", 
			ESpineAnimation.Sleep2 => "sleep2", 
			ESpineAnimation.Trap => "trap", 
			ESpineAnimation.TrapOpen => "trap_open", 
			ESpineAnimation.WakeUp => "wake up", 
			ESpineAnimation.WakeUp2 => "wake up2", 
			ESpineAnimation.Walk => "walk", 
			ESpineAnimation.WalkLoop => "walk_loop", 
			ESpineAnimation.SleepStart => "sleep_start", 
			ESpineAnimation.SleepStart2 => "sleep_start2", 
			ESpineAnimation.WalkAway => "walk_away", 
			_ => value.ToString(), 
		};
	}

	public static ESpineAnimation FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESpineAnimation 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESpineAnimation value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESpineAnimation.Die;
			return false;
		}
		switch (name)
		{
		case "die":
			value = ESpineAnimation.Die;
			return true;
		case "idle":
			value = ESpineAnimation.Idle;
			return true;
		case "sleep":
			value = ESpineAnimation.Sleep;
			return true;
		case "sleep2":
			value = ESpineAnimation.Sleep2;
			return true;
		case "trap":
			value = ESpineAnimation.Trap;
			return true;
		case "trap_open":
			value = ESpineAnimation.TrapOpen;
			return true;
		case "wake up":
			value = ESpineAnimation.WakeUp;
			return true;
		case "wake up2":
			value = ESpineAnimation.WakeUp2;
			return true;
		case "walk":
			value = ESpineAnimation.Walk;
			return true;
		case "walk_loop":
			value = ESpineAnimation.WalkLoop;
			return true;
		case "sleep_start":
			value = ESpineAnimation.SleepStart;
			return true;
		case "sleep_start2":
			value = ESpineAnimation.SleepStart2;
			return true;
		case "walk_away":
			value = ESpineAnimation.WalkAway;
			return true;
		default:
			value = ESpineAnimation.Die;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[13]
		{
			"die", "idle", "sleep", "sleep2", "trap", "trap_open", "wake up", "wake up2", "walk", "walk_loop",
			"sleep_start", "sleep_start2", "walk_away"
		};
	}

	public static ESpineAnimation[] GetValues()
	{
		return new ESpineAnimation[13]
		{
			ESpineAnimation.Die,
			ESpineAnimation.Idle,
			ESpineAnimation.Sleep,
			ESpineAnimation.Sleep2,
			ESpineAnimation.Trap,
			ESpineAnimation.TrapOpen,
			ESpineAnimation.WakeUp,
			ESpineAnimation.WakeUp2,
			ESpineAnimation.Walk,
			ESpineAnimation.WalkLoop,
			ESpineAnimation.SleepStart,
			ESpineAnimation.SleepStart2,
			ESpineAnimation.WalkAway
		};
	}

	public static string[] GetNames()
	{
		return new string[13]
		{
			"Die", "Idle", "Sleep", "Sleep2", "Trap", "TrapOpen", "WakeUp", "WakeUp2", "Walk", "WalkLoop",
			"SleepStart", "SleepStart2", "WalkAway"
		};
	}
}
