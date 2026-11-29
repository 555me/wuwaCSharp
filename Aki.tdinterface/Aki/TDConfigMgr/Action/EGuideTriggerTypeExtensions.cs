using System;

namespace Aki.TDConfigMgr.Action;

public static class EGuideTriggerTypeExtensions
{
	public static string ToEnumString(this EGuideTriggerType value)
	{
		return value switch
		{
			EGuideTriggerType.BeginnerGuide => "BeginnerGuide", 
			EGuideTriggerType.AttackGuide => "AttackGuide", 
			_ => value.ToString(), 
		};
	}

	public static EGuideTriggerType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EGuideTriggerType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EGuideTriggerType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EGuideTriggerType.BeginnerGuide;
			return false;
		}
		if (!(name == "BeginnerGuide"))
		{
			if (name == "AttackGuide")
			{
				value = EGuideTriggerType.AttackGuide;
				return true;
			}
			value = EGuideTriggerType.BeginnerGuide;
			return false;
		}
		value = EGuideTriggerType.BeginnerGuide;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "BeginnerGuide", "AttackGuide" };
	}

	public static EGuideTriggerType[] GetValues()
	{
		return new EGuideTriggerType[2]
		{
			EGuideTriggerType.BeginnerGuide,
			EGuideTriggerType.AttackGuide
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "BeginnerGuide", "AttackGuide" };
	}
}
