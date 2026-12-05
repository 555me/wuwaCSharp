using System;

namespace Aki.TDConfigMgr.Component;

public static class EMonsterCombatInteractionTypeExtensions
{
	public static string ToEnumString(this EMonsterCombatInteractionType value)
	{
		return value switch
		{
			EMonsterCombatInteractionType.WaterBoxStagnation => "WaterBoxStagnation", 
			EMonsterCombatInteractionType.FrequencyPaint => "FrequencyPaint", 
			_ => value.ToString(), 
		};
	}

	public static EMonsterCombatInteractionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMonsterCombatInteractionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMonsterCombatInteractionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMonsterCombatInteractionType.WaterBoxStagnation;
			return false;
		}
		if (!(name == "WaterBoxStagnation"))
		{
			if (name == "FrequencyPaint")
			{
				value = EMonsterCombatInteractionType.FrequencyPaint;
				return true;
			}
			value = EMonsterCombatInteractionType.WaterBoxStagnation;
			return false;
		}
		value = EMonsterCombatInteractionType.WaterBoxStagnation;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "WaterBoxStagnation", "FrequencyPaint" };
	}

	public static EMonsterCombatInteractionType[] GetValues()
	{
		return new EMonsterCombatInteractionType[2]
		{
			EMonsterCombatInteractionType.WaterBoxStagnation,
			EMonsterCombatInteractionType.FrequencyPaint
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "WaterBoxStagnation", "FrequencyPaint" };
	}
}
