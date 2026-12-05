using System;

namespace Aki.TDConfigMgr.Action;

public static class EClientSetSeasonStateTypeExtensions
{
	public static string ToEnumString(this EClientSetSeasonStateType value)
	{
		return value switch
		{
			EClientSetSeasonStateType.SwitchSeason => "SwitchSeason", 
			EClientSetSeasonStateType.LoopSeasonChange => "LoopSeasonChange", 
			_ => value.ToString(), 
		};
	}

	public static EClientSetSeasonStateType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EClientSetSeasonStateType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EClientSetSeasonStateType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EClientSetSeasonStateType.SwitchSeason;
			return false;
		}
		if (!(name == "SwitchSeason"))
		{
			if (name == "LoopSeasonChange")
			{
				value = EClientSetSeasonStateType.LoopSeasonChange;
				return true;
			}
			value = EClientSetSeasonStateType.SwitchSeason;
			return false;
		}
		value = EClientSetSeasonStateType.SwitchSeason;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "SwitchSeason", "LoopSeasonChange" };
	}

	public static EClientSetSeasonStateType[] GetValues()
	{
		return new EClientSetSeasonStateType[2]
		{
			EClientSetSeasonStateType.SwitchSeason,
			EClientSetSeasonStateType.LoopSeasonChange
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "SwitchSeason", "LoopSeasonChange" };
	}
}
