using System;

namespace Aki.TDConfigMgr.Component;

public static class EGearHitAffectTypeExtensions
{
	public static string ToEnumString(this EGearHitAffectType value)
	{
		if (value == EGearHitAffectType.ChangeNextState)
		{
			return "ChangeNextState";
		}
		return value.ToString();
	}

	public static EGearHitAffectType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EGearHitAffectType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EGearHitAffectType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EGearHitAffectType.ChangeNextState;
			return false;
		}
		if (name == "ChangeNextState")
		{
			value = EGearHitAffectType.ChangeNextState;
			return true;
		}
		value = EGearHitAffectType.ChangeNextState;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "ChangeNextState" };
	}

	public static EGearHitAffectType[] GetValues()
	{
		return new EGearHitAffectType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "ChangeNextState" };
	}
}
