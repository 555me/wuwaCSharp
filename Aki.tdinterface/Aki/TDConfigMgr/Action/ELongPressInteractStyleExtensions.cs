using System;

namespace Aki.TDConfigMgr.Action;

public static class ELongPressInteractStyleExtensions
{
	public static string ToEnumString(this ELongPressInteractStyle value)
	{
		return value switch
		{
			ELongPressInteractStyle.Default => "Default", 
			ELongPressInteractStyle.TimeBackInteract => "TimeBackInteract", 
			ELongPressInteractStyle.SwordRiderInteract => "SwordRiderInteract", 
			ELongPressInteractStyle.CoreFixInteract => "CoreFixInteract", 
			_ => value.ToString(), 
		};
	}

	public static ELongPressInteractStyle FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELongPressInteractStyle 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELongPressInteractStyle value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELongPressInteractStyle.Default;
			return false;
		}
		switch (name)
		{
		case "Default":
			value = ELongPressInteractStyle.Default;
			return true;
		case "TimeBackInteract":
			value = ELongPressInteractStyle.TimeBackInteract;
			return true;
		case "SwordRiderInteract":
			value = ELongPressInteractStyle.SwordRiderInteract;
			return true;
		case "CoreFixInteract":
			value = ELongPressInteractStyle.CoreFixInteract;
			return true;
		default:
			value = ELongPressInteractStyle.Default;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Default", "TimeBackInteract", "SwordRiderInteract", "CoreFixInteract" };
	}

	public static ELongPressInteractStyle[] GetValues()
	{
		return new ELongPressInteractStyle[4]
		{
			ELongPressInteractStyle.Default,
			ELongPressInteractStyle.TimeBackInteract,
			ELongPressInteractStyle.SwordRiderInteract,
			ELongPressInteractStyle.CoreFixInteract
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Default", "TimeBackInteract", "SwordRiderInteract", "CoreFixInteract" };
	}
}
