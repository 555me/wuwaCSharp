using System;

namespace Aki.TDConfigMgr.Quest;

public static class EPlayerDamageInfoTypeExtensions
{
	public static string ToEnumString(this EPlayerDamageInfoType value)
	{
		return value switch
		{
			EPlayerDamageInfoType.DamagePoint => "DamagePoint", 
			EPlayerDamageInfoType.DamagePercentage => "DamagePercentage", 
			_ => value.ToString(), 
		};
	}

	public static EPlayerDamageInfoType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPlayerDamageInfoType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPlayerDamageInfoType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPlayerDamageInfoType.DamagePoint;
			return false;
		}
		if (!(name == "DamagePoint"))
		{
			if (name == "DamagePercentage")
			{
				value = EPlayerDamageInfoType.DamagePercentage;
				return true;
			}
			value = EPlayerDamageInfoType.DamagePoint;
			return false;
		}
		value = EPlayerDamageInfoType.DamagePoint;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "DamagePoint", "DamagePercentage" };
	}

	public static EPlayerDamageInfoType[] GetValues()
	{
		return new EPlayerDamageInfoType[2]
		{
			EPlayerDamageInfoType.DamagePoint,
			EPlayerDamageInfoType.DamagePercentage
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "DamagePoint", "DamagePercentage" };
	}
}
