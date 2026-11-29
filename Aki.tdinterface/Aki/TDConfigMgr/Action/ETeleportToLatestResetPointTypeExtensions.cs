using System;

namespace Aki.TDConfigMgr.Action;

public static class ETeleportToLatestResetPointTypeExtensions
{
	public static string ToEnumString(this ETeleportToLatestResetPointType value)
	{
		if (value == ETeleportToLatestResetPointType.Directly)
		{
			return "Directly";
		}
		return value.ToString();
	}

	public static ETeleportToLatestResetPointType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETeleportToLatestResetPointType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETeleportToLatestResetPointType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETeleportToLatestResetPointType.Directly;
			return false;
		}
		if (name == "Directly")
		{
			value = ETeleportToLatestResetPointType.Directly;
			return true;
		}
		value = ETeleportToLatestResetPointType.Directly;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Directly" };
	}

	public static ETeleportToLatestResetPointType[] GetValues()
	{
		return new ETeleportToLatestResetPointType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Directly" };
	}
}
