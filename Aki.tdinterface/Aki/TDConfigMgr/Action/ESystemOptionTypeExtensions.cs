using System;

namespace Aki.TDConfigMgr.Action;

public static class ESystemOptionTypeExtensions
{
	public static string ToEnumString(this ESystemOptionType value)
	{
		return value switch
		{
			ESystemOptionType.RogueRandomEvent => "RogueRandomEvent", 
			ESystemOptionType.PermanentRogueRandomEvent => "PermanentRogueRandomEvent", 
			ESystemOptionType.GravityControl => "GravityControl", 
			ESystemOptionType.LiveInteractSc => "LiveInteractSc", 
			_ => value.ToString(), 
		};
	}

	public static ESystemOptionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESystemOptionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESystemOptionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESystemOptionType.RogueRandomEvent;
			return false;
		}
		switch (name)
		{
		case "RogueRandomEvent":
			value = ESystemOptionType.RogueRandomEvent;
			return true;
		case "PermanentRogueRandomEvent":
			value = ESystemOptionType.PermanentRogueRandomEvent;
			return true;
		case "GravityControl":
			value = ESystemOptionType.GravityControl;
			return true;
		case "LiveInteractSc":
			value = ESystemOptionType.LiveInteractSc;
			return true;
		default:
			value = ESystemOptionType.RogueRandomEvent;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "RogueRandomEvent", "PermanentRogueRandomEvent", "GravityControl", "LiveInteractSc" };
	}

	public static ESystemOptionType[] GetValues()
	{
		return new ESystemOptionType[4]
		{
			ESystemOptionType.RogueRandomEvent,
			ESystemOptionType.PermanentRogueRandomEvent,
			ESystemOptionType.GravityControl,
			ESystemOptionType.LiveInteractSc
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "RogueRandomEvent", "PermanentRogueRandomEvent", "GravityControl", "LiveInteractSc" };
	}
}
