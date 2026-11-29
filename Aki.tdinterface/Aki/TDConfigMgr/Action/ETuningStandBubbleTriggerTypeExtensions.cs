using System;

namespace Aki.TDConfigMgr.Action;

public static class ETuningStandBubbleTriggerTypeExtensions
{
	public static string ToEnumString(this ETuningStandBubbleTriggerType value)
	{
		return value switch
		{
			ETuningStandBubbleTriggerType.Enter => "Enter", 
			ETuningStandBubbleTriggerType.StartLink => "StartLink", 
			ETuningStandBubbleTriggerType.InvalidLink => "InvalidLink", 
			ETuningStandBubbleTriggerType.LinkUp => "LinkUp", 
			ETuningStandBubbleTriggerType.LinkMiss => "LinkMiss", 
			ETuningStandBubbleTriggerType.LinkComplete => "LinkComplete", 
			ETuningStandBubbleTriggerType.Reset => "Reset", 
			ETuningStandBubbleTriggerType.TooLong => "TooLong", 
			_ => value.ToString(), 
		};
	}

	public static ETuningStandBubbleTriggerType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETuningStandBubbleTriggerType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETuningStandBubbleTriggerType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETuningStandBubbleTriggerType.Enter;
			return false;
		}
		switch (name)
		{
		case "Enter":
			value = ETuningStandBubbleTriggerType.Enter;
			return true;
		case "StartLink":
			value = ETuningStandBubbleTriggerType.StartLink;
			return true;
		case "InvalidLink":
			value = ETuningStandBubbleTriggerType.InvalidLink;
			return true;
		case "LinkUp":
			value = ETuningStandBubbleTriggerType.LinkUp;
			return true;
		case "LinkMiss":
			value = ETuningStandBubbleTriggerType.LinkMiss;
			return true;
		case "LinkComplete":
			value = ETuningStandBubbleTriggerType.LinkComplete;
			return true;
		case "Reset":
			value = ETuningStandBubbleTriggerType.Reset;
			return true;
		case "TooLong":
			value = ETuningStandBubbleTriggerType.TooLong;
			return true;
		default:
			value = ETuningStandBubbleTriggerType.Enter;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[8] { "Enter", "StartLink", "InvalidLink", "LinkUp", "LinkMiss", "LinkComplete", "Reset", "TooLong" };
	}

	public static ETuningStandBubbleTriggerType[] GetValues()
	{
		return new ETuningStandBubbleTriggerType[8]
		{
			ETuningStandBubbleTriggerType.Enter,
			ETuningStandBubbleTriggerType.StartLink,
			ETuningStandBubbleTriggerType.InvalidLink,
			ETuningStandBubbleTriggerType.LinkUp,
			ETuningStandBubbleTriggerType.LinkMiss,
			ETuningStandBubbleTriggerType.LinkComplete,
			ETuningStandBubbleTriggerType.Reset,
			ETuningStandBubbleTriggerType.TooLong
		};
	}

	public static string[] GetNames()
	{
		return new string[8] { "Enter", "StartLink", "InvalidLink", "LinkUp", "LinkMiss", "LinkComplete", "Reset", "TooLong" };
	}
}
