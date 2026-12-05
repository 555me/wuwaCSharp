using System;

namespace Aki.TDConfigMgr.Component;

public static class ETargetGearGroupFailureConditionExtensions
{
	public static string ToEnumString(this ETargetGearGroupFailureCondition value)
	{
		return value switch
		{
			ETargetGearGroupFailureCondition.ArbitraryState => "ArbitraryState", 
			ETargetGearGroupFailureCondition.SequentialState => "SequentialState", 
			ETargetGearGroupFailureCondition.HitTargetEntity => "HitTargetEntity", 
			_ => value.ToString(), 
		};
	}

	public static ETargetGearGroupFailureCondition FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETargetGearGroupFailureCondition 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETargetGearGroupFailureCondition value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETargetGearGroupFailureCondition.ArbitraryState;
			return false;
		}
		switch (name)
		{
		case "ArbitraryState":
			value = ETargetGearGroupFailureCondition.ArbitraryState;
			return true;
		case "SequentialState":
			value = ETargetGearGroupFailureCondition.SequentialState;
			return true;
		case "HitTargetEntity":
			value = ETargetGearGroupFailureCondition.HitTargetEntity;
			return true;
		default:
			value = ETargetGearGroupFailureCondition.ArbitraryState;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "ArbitraryState", "SequentialState", "HitTargetEntity" };
	}

	public static ETargetGearGroupFailureCondition[] GetValues()
	{
		return new ETargetGearGroupFailureCondition[3]
		{
			ETargetGearGroupFailureCondition.ArbitraryState,
			ETargetGearGroupFailureCondition.SequentialState,
			ETargetGearGroupFailureCondition.HitTargetEntity
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "ArbitraryState", "SequentialState", "HitTargetEntity" };
	}
}
