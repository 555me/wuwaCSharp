using System;

namespace Aki.TDConfigMgr.Action;

public static class ETimerTypeExtensions
{
	public static string ToEnumString(this ETimerType value)
	{
		return value switch
		{
			ETimerType.CountDownChallenge => "CountDownChallenge", 
			ETimerType.PlayStartCountDown => "GameStartCountDown", 
			ETimerType.PublicTime => "PublicTime", 
			ETimerType.WaitTime => "WaitTime", 
			ETimerType.BehaviorTreeTimer1 => "BehaviorTreeTimer1", 
			ETimerType.BehaviorTreeTimer2 => "BehaviorTreeTimer2", 
			ETimerType.BehaviorTreeTimer3 => "BehaviorTreeTimer3", 
			ETimerType.BehaviorTreeTimer4 => "BehaviorTreeTimer4", 
			ETimerType.BehaviorTreeTimer5 => "BehaviorTreeTimer5", 
			_ => value.ToString(), 
		};
	}

	public static ETimerType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETimerType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETimerType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETimerType.CountDownChallenge;
			return false;
		}
		switch (name)
		{
		case "CountDownChallenge":
			value = ETimerType.CountDownChallenge;
			return true;
		case "GameStartCountDown":
			value = ETimerType.PlayStartCountDown;
			return true;
		case "PublicTime":
			value = ETimerType.PublicTime;
			return true;
		case "WaitTime":
			value = ETimerType.WaitTime;
			return true;
		case "BehaviorTreeTimer1":
			value = ETimerType.BehaviorTreeTimer1;
			return true;
		case "BehaviorTreeTimer2":
			value = ETimerType.BehaviorTreeTimer2;
			return true;
		case "BehaviorTreeTimer3":
			value = ETimerType.BehaviorTreeTimer3;
			return true;
		case "BehaviorTreeTimer4":
			value = ETimerType.BehaviorTreeTimer4;
			return true;
		case "BehaviorTreeTimer5":
			value = ETimerType.BehaviorTreeTimer5;
			return true;
		default:
			value = ETimerType.CountDownChallenge;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[9] { "CountDownChallenge", "GameStartCountDown", "PublicTime", "WaitTime", "BehaviorTreeTimer1", "BehaviorTreeTimer2", "BehaviorTreeTimer3", "BehaviorTreeTimer4", "BehaviorTreeTimer5" };
	}

	public static ETimerType[] GetValues()
	{
		return new ETimerType[9]
		{
			ETimerType.CountDownChallenge,
			ETimerType.PlayStartCountDown,
			ETimerType.PublicTime,
			ETimerType.WaitTime,
			ETimerType.BehaviorTreeTimer1,
			ETimerType.BehaviorTreeTimer2,
			ETimerType.BehaviorTreeTimer3,
			ETimerType.BehaviorTreeTimer4,
			ETimerType.BehaviorTreeTimer5
		};
	}

	public static string[] GetNames()
	{
		return new string[9] { "CountDownChallenge", "PlayStartCountDown", "PublicTime", "WaitTime", "BehaviorTreeTimer1", "BehaviorTreeTimer2", "BehaviorTreeTimer3", "BehaviorTreeTimer4", "BehaviorTreeTimer5" };
	}
}
