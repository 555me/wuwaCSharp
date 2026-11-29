using System;

namespace Aki.TDConfigMgr.Component;

public static class ETargetGearGroupSuccessConditionExtensions
{
	public static string ToEnumString(this ETargetGearGroupSuccessCondition value)
	{
		return value switch
		{
			ETargetGearGroupSuccessCondition.SameSpecificState => "SameSpecificState", 
			ETargetGearGroupSuccessCondition.SameArbitraryState => "SameArbitraryState", 
			ETargetGearGroupSuccessCondition.CountDownState => "CountDownState", 
			ETargetGearGroupSuccessCondition.SpecificTargetState => "SpecificTargetState", 
			_ => value.ToString(), 
		};
	}

	public static ETargetGearGroupSuccessCondition FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETargetGearGroupSuccessCondition 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETargetGearGroupSuccessCondition value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETargetGearGroupSuccessCondition.SameSpecificState;
			return false;
		}
		switch (name)
		{
		case "SameSpecificState":
			value = ETargetGearGroupSuccessCondition.SameSpecificState;
			return true;
		case "SameArbitraryState":
			value = ETargetGearGroupSuccessCondition.SameArbitraryState;
			return true;
		case "CountDownState":
			value = ETargetGearGroupSuccessCondition.CountDownState;
			return true;
		case "SpecificTargetState":
			value = ETargetGearGroupSuccessCondition.SpecificTargetState;
			return true;
		default:
			value = ETargetGearGroupSuccessCondition.SameSpecificState;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "SameSpecificState", "SameArbitraryState", "CountDownState", "SpecificTargetState" };
	}

	public static ETargetGearGroupSuccessCondition[] GetValues()
	{
		return new ETargetGearGroupSuccessCondition[4]
		{
			ETargetGearGroupSuccessCondition.SameSpecificState,
			ETargetGearGroupSuccessCondition.SameArbitraryState,
			ETargetGearGroupSuccessCondition.CountDownState,
			ETargetGearGroupSuccessCondition.SpecificTargetState
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "SameSpecificState", "SameArbitraryState", "CountDownState", "SpecificTargetState" };
	}
}
