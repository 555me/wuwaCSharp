using System;

namespace Aki.TDConfigMgr.Component;

public static class EPatrolCycleModeExtensions
{
	public static string ToEnumString(this EPatrolCycleMode value)
	{
		return value switch
		{
			EPatrolCycleMode.Loop => "Loop", 
			EPatrolCycleMode.Once => "Once", 
			_ => value.ToString(), 
		};
	}

	public static EPatrolCycleMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPatrolCycleMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPatrolCycleMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPatrolCycleMode.Loop;
			return false;
		}
		if (!(name == "Loop"))
		{
			if (name == "Once")
			{
				value = EPatrolCycleMode.Once;
				return true;
			}
			value = EPatrolCycleMode.Loop;
			return false;
		}
		value = EPatrolCycleMode.Loop;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Loop", "Once" };
	}

	public static EPatrolCycleMode[] GetValues()
	{
		return new EPatrolCycleMode[2]
		{
			EPatrolCycleMode.Loop,
			EPatrolCycleMode.Once
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Loop", "Once" };
	}
}
