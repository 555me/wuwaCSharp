using System;

namespace Aki.TDConfigMgr.Component;

public static class EEntityGroupFailureConditionExtensions
{
	public static string ToEnumString(this EEntityGroupFailureCondition value)
	{
		return value switch
		{
			EEntityGroupFailureCondition.SequentialState => "SequentialState", 
			EEntityGroupFailureCondition.ArbitraryState => "ArbitraryState", 
			_ => value.ToString(), 
		};
	}

	public static EEntityGroupFailureCondition FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EEntityGroupFailureCondition 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EEntityGroupFailureCondition value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EEntityGroupFailureCondition.SequentialState;
			return false;
		}
		if (!(name == "SequentialState"))
		{
			if (name == "ArbitraryState")
			{
				value = EEntityGroupFailureCondition.ArbitraryState;
				return true;
			}
			value = EEntityGroupFailureCondition.SequentialState;
			return false;
		}
		value = EEntityGroupFailureCondition.SequentialState;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "SequentialState", "ArbitraryState" };
	}

	public static EEntityGroupFailureCondition[] GetValues()
	{
		return new EEntityGroupFailureCondition[2]
		{
			EEntityGroupFailureCondition.SequentialState,
			EEntityGroupFailureCondition.ArbitraryState
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "SequentialState", "ArbitraryState" };
	}
}
