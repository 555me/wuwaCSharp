using System;

namespace Aki.TDConfigMgr.Component;

public static class ESpawnMonsterConstraintExtensions
{
	public static string ToEnumString(this ESpawnMonsterConstraint value)
	{
		if (value == ESpawnMonsterConstraint.CharacterForwardAnnularSector)
		{
			return "CharacterForwardAnnularSector";
		}
		return value.ToString();
	}

	public static ESpawnMonsterConstraint FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESpawnMonsterConstraint 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESpawnMonsterConstraint value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESpawnMonsterConstraint.CharacterForwardAnnularSector;
			return false;
		}
		if (name == "CharacterForwardAnnularSector")
		{
			value = ESpawnMonsterConstraint.CharacterForwardAnnularSector;
			return true;
		}
		value = ESpawnMonsterConstraint.CharacterForwardAnnularSector;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "CharacterForwardAnnularSector" };
	}

	public static ESpawnMonsterConstraint[] GetValues()
	{
		return new ESpawnMonsterConstraint[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "CharacterForwardAnnularSector" };
	}
}
