using System;

namespace Aki.TDConfigMgr.Component;

public static class EAiGearStrategyExtensions
{
	public static string ToEnumString(this EAiGearStrategy value)
	{
		return value switch
		{
			EAiGearStrategy.RenjuStrategy => "RenjuStrategy", 
			EAiGearStrategy.RaceStrategy => "RaceStrategy", 
			_ => value.ToString(), 
		};
	}

	public static EAiGearStrategy FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAiGearStrategy 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAiGearStrategy value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAiGearStrategy.RenjuStrategy;
			return false;
		}
		if (!(name == "RenjuStrategy"))
		{
			if (name == "RaceStrategy")
			{
				value = EAiGearStrategy.RaceStrategy;
				return true;
			}
			value = EAiGearStrategy.RenjuStrategy;
			return false;
		}
		value = EAiGearStrategy.RenjuStrategy;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "RenjuStrategy", "RaceStrategy" };
	}

	public static EAiGearStrategy[] GetValues()
	{
		return new EAiGearStrategy[2]
		{
			EAiGearStrategy.RenjuStrategy,
			EAiGearStrategy.RaceStrategy
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "RenjuStrategy", "RaceStrategy" };
	}
}
