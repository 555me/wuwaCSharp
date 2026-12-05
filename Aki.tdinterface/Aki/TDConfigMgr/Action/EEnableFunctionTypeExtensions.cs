using System;

namespace Aki.TDConfigMgr.Action;

public static class EEnableFunctionTypeExtensions
{
	public static string ToEnumString(this EEnableFunctionType value)
	{
		return value switch
		{
			EEnableFunctionType.TeleportDungeon => "TeleportDungeon", 
			EEnableFunctionType.MotorRadioUI => "MotorRadioUI", 
			EEnableFunctionType.InteractiveItems => "InteractiveItems", 
			_ => value.ToString(), 
		};
	}

	public static EEnableFunctionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EEnableFunctionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EEnableFunctionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EEnableFunctionType.TeleportDungeon;
			return false;
		}
		switch (name)
		{
		case "TeleportDungeon":
			value = EEnableFunctionType.TeleportDungeon;
			return true;
		case "MotorRadioUI":
			value = EEnableFunctionType.MotorRadioUI;
			return true;
		case "InteractiveItems":
			value = EEnableFunctionType.InteractiveItems;
			return true;
		default:
			value = EEnableFunctionType.TeleportDungeon;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "TeleportDungeon", "MotorRadioUI", "InteractiveItems" };
	}

	public static EEnableFunctionType[] GetValues()
	{
		return new EEnableFunctionType[3]
		{
			EEnableFunctionType.TeleportDungeon,
			EEnableFunctionType.MotorRadioUI,
			EEnableFunctionType.InteractiveItems
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "TeleportDungeon", "MotorRadioUI", "InteractiveItems" };
	}
}
