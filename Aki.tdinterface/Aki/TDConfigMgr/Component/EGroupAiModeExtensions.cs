using System;

namespace Aki.TDConfigMgr.Component;

public static class EGroupAiModeExtensions
{
	public static string ToEnumString(this EGroupAiMode value)
	{
		return value switch
		{
			EGroupAiMode.Default => "Default", 
			EGroupAiMode.Patrol => "Patrol", 
			EGroupAiMode.MonsterEcology => "MonsterEcology", 
			_ => value.ToString(), 
		};
	}

	public static EGroupAiMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EGroupAiMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EGroupAiMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EGroupAiMode.Default;
			return false;
		}
		switch (name)
		{
		case "Default":
			value = EGroupAiMode.Default;
			return true;
		case "Patrol":
			value = EGroupAiMode.Patrol;
			return true;
		case "MonsterEcology":
			value = EGroupAiMode.MonsterEcology;
			return true;
		default:
			value = EGroupAiMode.Default;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Default", "Patrol", "MonsterEcology" };
	}

	public static EGroupAiMode[] GetValues()
	{
		return new EGroupAiMode[3]
		{
			EGroupAiMode.Default,
			EGroupAiMode.Patrol,
			EGroupAiMode.MonsterEcology
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Default", "Patrol", "MonsterEcology" };
	}
}
