using System;

namespace Aki.TDConfigMgr.Quest;

public static class EMotorFightSystemVarExtensions
{
	public static string ToEnumString(this EMotorFightSystemVar value)
	{
		return value switch
		{
			EMotorFightSystemVar.LevelProgress => "LevelProgress", 
			EMotorFightSystemVar.SubLevel => "SubLevel", 
			EMotorFightSystemVar.OpenCollectionSelectViewCount => "OpenCollectionSelectViewCount", 
			EMotorFightSystemVar.SpawnEliteCount => "SpawnEliteCount", 
			EMotorFightSystemVar.SpawnBossCount => "SpawnBossCount", 
			_ => value.ToString(), 
		};
	}

	public static EMotorFightSystemVar FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMotorFightSystemVar 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMotorFightSystemVar value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMotorFightSystemVar.LevelProgress;
			return false;
		}
		switch (name)
		{
		case "LevelProgress":
			value = EMotorFightSystemVar.LevelProgress;
			return true;
		case "SubLevel":
			value = EMotorFightSystemVar.SubLevel;
			return true;
		case "OpenCollectionSelectViewCount":
			value = EMotorFightSystemVar.OpenCollectionSelectViewCount;
			return true;
		case "SpawnEliteCount":
			value = EMotorFightSystemVar.SpawnEliteCount;
			return true;
		case "SpawnBossCount":
			value = EMotorFightSystemVar.SpawnBossCount;
			return true;
		default:
			value = EMotorFightSystemVar.LevelProgress;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "LevelProgress", "SubLevel", "OpenCollectionSelectViewCount", "SpawnEliteCount", "SpawnBossCount" };
	}

	public static EMotorFightSystemVar[] GetValues()
	{
		return new EMotorFightSystemVar[5]
		{
			EMotorFightSystemVar.LevelProgress,
			EMotorFightSystemVar.SubLevel,
			EMotorFightSystemVar.OpenCollectionSelectViewCount,
			EMotorFightSystemVar.SpawnEliteCount,
			EMotorFightSystemVar.SpawnBossCount
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "LevelProgress", "SubLevel", "OpenCollectionSelectViewCount", "SpawnEliteCount", "SpawnBossCount" };
	}
}
