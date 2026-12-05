using System;

namespace Aki.TDConfigMgr.Action;

public static class EDoInteractExtensions
{
	public static string ToEnumString(this EDoInteract value)
	{
		return value switch
		{
			EDoInteract.Direct => "Direct", 
			EDoInteract.Option => "Option", 
			EDoInteract.Auto => "Auto", 
			_ => value.ToString(), 
		};
	}

	public static EDoInteract FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDoInteract 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDoInteract value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDoInteract.Direct;
			return false;
		}
		switch (name)
		{
		case "Direct":
			value = EDoInteract.Direct;
			return true;
		case "Option":
			value = EDoInteract.Option;
			return true;
		case "Auto":
			value = EDoInteract.Auto;
			return true;
		default:
			value = EDoInteract.Direct;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Direct", "Option", "Auto" };
	}

	public static EDoInteract[] GetValues()
	{
		return new EDoInteract[3]
		{
			EDoInteract.Direct,
			EDoInteract.Option,
			EDoInteract.Auto
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Direct", "Option", "Auto" };
	}
}
