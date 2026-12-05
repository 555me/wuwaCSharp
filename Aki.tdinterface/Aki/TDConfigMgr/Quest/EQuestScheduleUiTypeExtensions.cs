using System;

namespace Aki.TDConfigMgr.Quest;

public static class EQuestScheduleUiTypeExtensions
{
	public static string ToEnumString(this EQuestScheduleUiType value)
	{
		return value switch
		{
			EQuestScheduleUiType.Task => "Task", 
			EQuestScheduleUiType.LevelPlay => "LevelPlay", 
			_ => value.ToString(), 
		};
	}

	public static EQuestScheduleUiType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EQuestScheduleUiType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EQuestScheduleUiType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EQuestScheduleUiType.Task;
			return false;
		}
		if (!(name == "Task"))
		{
			if (name == "LevelPlay")
			{
				value = EQuestScheduleUiType.LevelPlay;
				return true;
			}
			value = EQuestScheduleUiType.Task;
			return false;
		}
		value = EQuestScheduleUiType.Task;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Task", "LevelPlay" };
	}

	public static EQuestScheduleUiType[] GetValues()
	{
		return new EQuestScheduleUiType[2]
		{
			EQuestScheduleUiType.Task,
			EQuestScheduleUiType.LevelPlay
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Task", "LevelPlay" };
	}
}
