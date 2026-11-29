using System;

namespace Aki.TDConfigMgr.Component;

public static class EPasserbyNpcSpawnTypeExtensions
{
	public static string ToEnumString(this EPasserbyNpcSpawnType value)
	{
		return value switch
		{
			EPasserbyNpcSpawnType.FixInterval => "FixInterval", 
			EPasserbyNpcSpawnType.OnceOnConditionMet => "OnceOnConditionMet", 
			_ => value.ToString(), 
		};
	}

	public static EPasserbyNpcSpawnType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPasserbyNpcSpawnType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPasserbyNpcSpawnType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPasserbyNpcSpawnType.FixInterval;
			return false;
		}
		if (!(name == "FixInterval"))
		{
			if (name == "OnceOnConditionMet")
			{
				value = EPasserbyNpcSpawnType.OnceOnConditionMet;
				return true;
			}
			value = EPasserbyNpcSpawnType.FixInterval;
			return false;
		}
		value = EPasserbyNpcSpawnType.FixInterval;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "FixInterval", "OnceOnConditionMet" };
	}

	public static EPasserbyNpcSpawnType[] GetValues()
	{
		return new EPasserbyNpcSpawnType[2]
		{
			EPasserbyNpcSpawnType.FixInterval,
			EPasserbyNpcSpawnType.OnceOnConditionMet
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "FixInterval", "OnceOnConditionMet" };
	}
}
