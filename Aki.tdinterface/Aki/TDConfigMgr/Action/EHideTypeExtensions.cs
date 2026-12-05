using System;

namespace Aki.TDConfigMgr.Action;

public static class EHideTypeExtensions
{
	public static string ToEnumString(this EHideType value)
	{
		return value switch
		{
			EHideType.WorldMonsterAndMonsterTreasure => "WorldMonsterAndMonsterTreasure", 
			EHideType.WorldEntityAndLevelPlay => "WorldEntityAndLevelPlay", 
			EHideType.SpecifyEntity => "SpecifyEntity", 
			EHideType.SpecifyLevelPlay => "SpecifyLevelPlay", 
			EHideType.SpecifyDataLayers => "SpecifyDataLayers", 
			_ => value.ToString(), 
		};
	}

	public static EHideType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EHideType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EHideType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EHideType.WorldMonsterAndMonsterTreasure;
			return false;
		}
		switch (name)
		{
		case "WorldMonsterAndMonsterTreasure":
			value = EHideType.WorldMonsterAndMonsterTreasure;
			return true;
		case "WorldEntityAndLevelPlay":
			value = EHideType.WorldEntityAndLevelPlay;
			return true;
		case "SpecifyEntity":
			value = EHideType.SpecifyEntity;
			return true;
		case "SpecifyLevelPlay":
			value = EHideType.SpecifyLevelPlay;
			return true;
		case "SpecifyDataLayers":
			value = EHideType.SpecifyDataLayers;
			return true;
		default:
			value = EHideType.WorldMonsterAndMonsterTreasure;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "WorldMonsterAndMonsterTreasure", "WorldEntityAndLevelPlay", "SpecifyEntity", "SpecifyLevelPlay", "SpecifyDataLayers" };
	}

	public static EHideType[] GetValues()
	{
		return new EHideType[5]
		{
			EHideType.WorldMonsterAndMonsterTreasure,
			EHideType.WorldEntityAndLevelPlay,
			EHideType.SpecifyEntity,
			EHideType.SpecifyLevelPlay,
			EHideType.SpecifyDataLayers
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "WorldMonsterAndMonsterTreasure", "WorldEntityAndLevelPlay", "SpecifyEntity", "SpecifyLevelPlay", "SpecifyDataLayers" };
	}
}
