using System;

namespace Aki.TDConfigMgr.Quest;

public static class EDistrubuteTypeExtensions
{
	public static string ToEnumString(this EDistrubuteType value)
	{
		return value switch
		{
			EDistrubuteType.Interact => "Interact", 
			EDistrubuteType.System => "System", 
			EDistrubuteType.UseItem => "UseItem", 
			EDistrubuteType.InformationViewCheck => "InformationViewCheck", 
			EDistrubuteType.Daily => "Daily", 
			EDistrubuteType.Passive => "Passive", 
			EDistrubuteType.Activity => "Activity", 
			EDistrubuteType.PhoneMessage => "PhoneMessage", 
			_ => value.ToString(), 
		};
	}

	public static EDistrubuteType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDistrubuteType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDistrubuteType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDistrubuteType.Interact;
			return false;
		}
		switch (name)
		{
		case "Interact":
			value = EDistrubuteType.Interact;
			return true;
		case "System":
			value = EDistrubuteType.System;
			return true;
		case "UseItem":
			value = EDistrubuteType.UseItem;
			return true;
		case "InformationViewCheck":
			value = EDistrubuteType.InformationViewCheck;
			return true;
		case "Daily":
			value = EDistrubuteType.Daily;
			return true;
		case "Passive":
			value = EDistrubuteType.Passive;
			return true;
		case "Activity":
			value = EDistrubuteType.Activity;
			return true;
		case "PhoneMessage":
			value = EDistrubuteType.PhoneMessage;
			return true;
		default:
			value = EDistrubuteType.Interact;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[8] { "Interact", "System", "UseItem", "InformationViewCheck", "Daily", "Passive", "Activity", "PhoneMessage" };
	}

	public static EDistrubuteType[] GetValues()
	{
		return new EDistrubuteType[8]
		{
			EDistrubuteType.Interact,
			EDistrubuteType.System,
			EDistrubuteType.UseItem,
			EDistrubuteType.InformationViewCheck,
			EDistrubuteType.Daily,
			EDistrubuteType.Passive,
			EDistrubuteType.Activity,
			EDistrubuteType.PhoneMessage
		};
	}

	public static string[] GetNames()
	{
		return new string[8] { "Interact", "System", "UseItem", "InformationViewCheck", "Daily", "Passive", "Activity", "PhoneMessage" };
	}
}
