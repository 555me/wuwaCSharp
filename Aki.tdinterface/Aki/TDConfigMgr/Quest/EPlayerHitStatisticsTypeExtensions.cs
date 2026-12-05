using System;

namespace Aki.TDConfigMgr.Quest;

public static class EPlayerHitStatisticsTypeExtensions
{
	public static string ToEnumString(this EPlayerHitStatisticsType value)
	{
		return value switch
		{
			EPlayerHitStatisticsType.HitCount => "HitCount", 
			EPlayerHitStatisticsType.BeDamage => "BeDamage", 
			_ => value.ToString(), 
		};
	}

	public static EPlayerHitStatisticsType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPlayerHitStatisticsType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPlayerHitStatisticsType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPlayerHitStatisticsType.HitCount;
			return false;
		}
		if (!(name == "HitCount"))
		{
			if (name == "BeDamage")
			{
				value = EPlayerHitStatisticsType.BeDamage;
				return true;
			}
			value = EPlayerHitStatisticsType.HitCount;
			return false;
		}
		value = EPlayerHitStatisticsType.HitCount;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "HitCount", "BeDamage" };
	}

	public static EPlayerHitStatisticsType[] GetValues()
	{
		return new EPlayerHitStatisticsType[2]
		{
			EPlayerHitStatisticsType.HitCount,
			EPlayerHitStatisticsType.BeDamage
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "HitCount", "BeDamage" };
	}
}
