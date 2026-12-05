using System;

namespace Aki.TDConfigMgr.Action;

public static class EActionTypeExtensions
{
	public static string ToEnumString(this EActionType value)
	{
		return value switch
		{
			EActionType.Entity => "Entity", 
			EActionType.Flow => "Flow", 
			EActionType.Quest => "Quest", 
			EActionType.LevelPlay => "LevelPlay", 
			EActionType.Gm => "Gm", 
			_ => value.ToString(), 
		};
	}

	public static EActionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EActionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EActionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EActionType.Entity;
			return false;
		}
		switch (name)
		{
		case "Entity":
			value = EActionType.Entity;
			return true;
		case "Flow":
			value = EActionType.Flow;
			return true;
		case "Quest":
			value = EActionType.Quest;
			return true;
		case "LevelPlay":
			value = EActionType.LevelPlay;
			return true;
		case "Gm":
			value = EActionType.Gm;
			return true;
		default:
			value = EActionType.Entity;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "Entity", "Flow", "Quest", "LevelPlay", "Gm" };
	}

	public static EActionType[] GetValues()
	{
		return new EActionType[5]
		{
			EActionType.Entity,
			EActionType.Flow,
			EActionType.Quest,
			EActionType.LevelPlay,
			EActionType.Gm
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "Entity", "Flow", "Quest", "LevelPlay", "Gm" };
	}
}
