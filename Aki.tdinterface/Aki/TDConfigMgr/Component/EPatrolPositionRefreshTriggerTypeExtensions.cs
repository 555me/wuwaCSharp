using System;

namespace Aki.TDConfigMgr.Component;

public static class EPatrolPositionRefreshTriggerTypeExtensions
{
	public static string ToEnumString(this EPatrolPositionRefreshTriggerType value)
	{
		return value switch
		{
			EPatrolPositionRefreshTriggerType.EntityAwake => "EntityAwake", 
			EPatrolPositionRefreshTriggerType.EntityVisibilityShown => "EntityVisibilityShown", 
			_ => value.ToString(), 
		};
	}

	public static EPatrolPositionRefreshTriggerType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPatrolPositionRefreshTriggerType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPatrolPositionRefreshTriggerType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPatrolPositionRefreshTriggerType.EntityAwake;
			return false;
		}
		if (!(name == "EntityAwake"))
		{
			if (name == "EntityVisibilityShown")
			{
				value = EPatrolPositionRefreshTriggerType.EntityVisibilityShown;
				return true;
			}
			value = EPatrolPositionRefreshTriggerType.EntityAwake;
			return false;
		}
		value = EPatrolPositionRefreshTriggerType.EntityAwake;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "EntityAwake", "EntityVisibilityShown" };
	}

	public static EPatrolPositionRefreshTriggerType[] GetValues()
	{
		return new EPatrolPositionRefreshTriggerType[2]
		{
			EPatrolPositionRefreshTriggerType.EntityAwake,
			EPatrolPositionRefreshTriggerType.EntityVisibilityShown
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "EntityAwake", "EntityVisibilityShown" };
	}
}
