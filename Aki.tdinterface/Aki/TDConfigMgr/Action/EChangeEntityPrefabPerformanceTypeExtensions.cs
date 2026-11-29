using System;

namespace Aki.TDConfigMgr.Action;

public static class EChangeEntityPrefabPerformanceTypeExtensions
{
	public static string ToEnumString(this EChangeEntityPrefabPerformanceType value)
	{
		return value switch
		{
			EChangeEntityPrefabPerformanceType.Target => "Target", 
			EChangeEntityPrefabPerformanceType.Self => "Self", 
			_ => value.ToString(), 
		};
	}

	public static EChangeEntityPrefabPerformanceType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EChangeEntityPrefabPerformanceType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EChangeEntityPrefabPerformanceType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EChangeEntityPrefabPerformanceType.Target;
			return false;
		}
		if (!(name == "Target"))
		{
			if (name == "Self")
			{
				value = EChangeEntityPrefabPerformanceType.Self;
				return true;
			}
			value = EChangeEntityPrefabPerformanceType.Target;
			return false;
		}
		value = EChangeEntityPrefabPerformanceType.Target;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Target", "Self" };
	}

	public static EChangeEntityPrefabPerformanceType[] GetValues()
	{
		return new EChangeEntityPrefabPerformanceType[2]
		{
			EChangeEntityPrefabPerformanceType.Target,
			EChangeEntityPrefabPerformanceType.Self
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Target", "Self" };
	}
}
