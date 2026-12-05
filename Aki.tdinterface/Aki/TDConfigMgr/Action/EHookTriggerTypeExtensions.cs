using System;

namespace Aki.TDConfigMgr.Action;

public static class EHookTriggerTypeExtensions
{
	public static string ToEnumString(this EHookTriggerType value)
	{
		if (value == EHookTriggerType.Motor)
		{
			return "Motor";
		}
		return value.ToString();
	}

	public static EHookTriggerType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EHookTriggerType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EHookTriggerType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EHookTriggerType.Motor;
			return false;
		}
		if (name == "Motor")
		{
			value = EHookTriggerType.Motor;
			return true;
		}
		value = EHookTriggerType.Motor;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Motor" };
	}

	public static EHookTriggerType[] GetValues()
	{
		return new EHookTriggerType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Motor" };
	}
}
