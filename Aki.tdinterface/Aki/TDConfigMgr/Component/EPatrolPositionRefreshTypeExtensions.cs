using System;

namespace Aki.TDConfigMgr.Component;

public static class EPatrolPositionRefreshTypeExtensions
{
	public static string ToEnumString(this EPatrolPositionRefreshType value)
	{
		if (value == EPatrolPositionRefreshType.NearestSplinePointToPlayer)
		{
			return "NearestSplinePointToPlayer";
		}
		return value.ToString();
	}

	public static EPatrolPositionRefreshType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPatrolPositionRefreshType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPatrolPositionRefreshType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPatrolPositionRefreshType.NearestSplinePointToPlayer;
			return false;
		}
		if (name == "NearestSplinePointToPlayer")
		{
			value = EPatrolPositionRefreshType.NearestSplinePointToPlayer;
			return true;
		}
		value = EPatrolPositionRefreshType.NearestSplinePointToPlayer;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "NearestSplinePointToPlayer" };
	}

	public static EPatrolPositionRefreshType[] GetValues()
	{
		return new EPatrolPositionRefreshType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "NearestSplinePointToPlayer" };
	}
}
