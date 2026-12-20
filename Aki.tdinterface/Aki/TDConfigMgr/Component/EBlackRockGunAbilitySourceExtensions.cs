using System;

namespace Aki.TDConfigMgr.Component;

public static class EBlackRockGunAbilitySourceExtensions
{
	public static string ToEnumString(this EBlackRockGunAbilitySource value)
	{
		return value switch
		{
			EBlackRockGunAbilitySource.Entity => "Entity", 
			EBlackRockGunAbilitySource.CharacterSkill => "CharacterSkill", 
			_ => value.ToString(), 
		};
	}

	public static EBlackRockGunAbilitySource FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EBlackRockGunAbilitySource 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EBlackRockGunAbilitySource value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EBlackRockGunAbilitySource.Entity;
			return false;
		}
		if (!(name == "Entity"))
		{
			if (name == "CharacterSkill")
			{
				value = EBlackRockGunAbilitySource.CharacterSkill;
				return true;
			}
			value = EBlackRockGunAbilitySource.Entity;
			return false;
		}
		value = EBlackRockGunAbilitySource.Entity;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Entity", "CharacterSkill" };
	}

	public static EBlackRockGunAbilitySource[] GetValues()
	{
		return new EBlackRockGunAbilitySource[2]
		{
			EBlackRockGunAbilitySource.Entity,
			EBlackRockGunAbilitySource.CharacterSkill
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Entity", "CharacterSkill" };
	}
}
