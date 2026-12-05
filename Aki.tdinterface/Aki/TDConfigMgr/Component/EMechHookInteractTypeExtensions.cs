using System;

namespace Aki.TDConfigMgr.Component;

public static class EMechHookInteractTypeExtensions
{
	public static string ToEnumString(this EMechHookInteractType value)
	{
		return value switch
		{
			EMechHookInteractType.FixedPointHook => "FixedPointHook", 
			EMechHookInteractType.BurrowHook => "BurrowHook", 
			EMechHookInteractType.MechPullInteract => "MechPullInteract", 
			_ => value.ToString(), 
		};
	}

	public static EMechHookInteractType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMechHookInteractType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMechHookInteractType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMechHookInteractType.FixedPointHook;
			return false;
		}
		switch (name)
		{
		case "FixedPointHook":
			value = EMechHookInteractType.FixedPointHook;
			return true;
		case "BurrowHook":
			value = EMechHookInteractType.BurrowHook;
			return true;
		case "MechPullInteract":
			value = EMechHookInteractType.MechPullInteract;
			return true;
		default:
			value = EMechHookInteractType.FixedPointHook;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "FixedPointHook", "BurrowHook", "MechPullInteract" };
	}

	public static EMechHookInteractType[] GetValues()
	{
		return new EMechHookInteractType[3]
		{
			EMechHookInteractType.FixedPointHook,
			EMechHookInteractType.BurrowHook,
			EMechHookInteractType.MechPullInteract
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "FixedPointHook", "BurrowHook", "MechPullInteract" };
	}
}
