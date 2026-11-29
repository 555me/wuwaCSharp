using System;

namespace Aki.TDConfigMgr.Action;

public static class TActionContextTypeExtensions
{
	public static string ToEnumString(this TActionContextType value)
	{
		return value switch
		{
			TActionContextType.commonBt => "commonBt", 
			TActionContextType.csv => "csv", 
			TActionContextType.entity => "entity", 
			TActionContextType.flow => "flow", 
			TActionContextType.gm => "gm", 
			TActionContextType.levelPlay => "levelPlay", 
			TActionContextType.quest => "quest", 
			TActionContextType.toolEditor => "toolEditor", 
			_ => value.ToString(), 
		};
	}

	public static TActionContextType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 TActionContextType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out TActionContextType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = TActionContextType.commonBt;
			return false;
		}
		switch (name)
		{
		case "commonBt":
			value = TActionContextType.commonBt;
			return true;
		case "csv":
			value = TActionContextType.csv;
			return true;
		case "entity":
			value = TActionContextType.entity;
			return true;
		case "flow":
			value = TActionContextType.flow;
			return true;
		case "gm":
			value = TActionContextType.gm;
			return true;
		case "levelPlay":
			value = TActionContextType.levelPlay;
			return true;
		case "quest":
			value = TActionContextType.quest;
			return true;
		case "toolEditor":
			value = TActionContextType.toolEditor;
			return true;
		default:
			value = TActionContextType.commonBt;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[8] { "commonBt", "csv", "entity", "flow", "gm", "levelPlay", "quest", "toolEditor" };
	}

	public static TActionContextType[] GetValues()
	{
		return new TActionContextType[8]
		{
			TActionContextType.commonBt,
			TActionContextType.csv,
			TActionContextType.entity,
			TActionContextType.flow,
			TActionContextType.gm,
			TActionContextType.levelPlay,
			TActionContextType.quest,
			TActionContextType.toolEditor
		};
	}

	public static string[] GetNames()
	{
		return new string[8] { "commonBt", "csv", "entity", "flow", "gm", "levelPlay", "quest", "toolEditor" };
	}
}
