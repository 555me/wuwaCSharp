using System;

namespace Aki.TDConfigMgr.Quest;

public static class ELevelPlayTrackSwitchRuleExtensions
{
	public static string ToEnumString(this ELevelPlayTrackSwitchRule value)
	{
		return value switch
		{
			ELevelPlayTrackSwitchRule.SwitchByLevelPlayTrack => "SwitchByLevelPlayTrack", 
			ELevelPlayTrackSwitchRule.SwitchByLevelPlayRange => "SwitchByLevelPlayRange", 
			_ => value.ToString(), 
		};
	}

	public static ELevelPlayTrackSwitchRule FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELevelPlayTrackSwitchRule 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELevelPlayTrackSwitchRule value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELevelPlayTrackSwitchRule.SwitchByLevelPlayTrack;
			return false;
		}
		if (!(name == "SwitchByLevelPlayTrack"))
		{
			if (name == "SwitchByLevelPlayRange")
			{
				value = ELevelPlayTrackSwitchRule.SwitchByLevelPlayRange;
				return true;
			}
			value = ELevelPlayTrackSwitchRule.SwitchByLevelPlayTrack;
			return false;
		}
		value = ELevelPlayTrackSwitchRule.SwitchByLevelPlayTrack;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "SwitchByLevelPlayTrack", "SwitchByLevelPlayRange" };
	}

	public static ELevelPlayTrackSwitchRule[] GetValues()
	{
		return new ELevelPlayTrackSwitchRule[2]
		{
			ELevelPlayTrackSwitchRule.SwitchByLevelPlayTrack,
			ELevelPlayTrackSwitchRule.SwitchByLevelPlayRange
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "SwitchByLevelPlayTrack", "SwitchByLevelPlayRange" };
	}
}
