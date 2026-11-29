using System;

namespace Aki.TDConfigMgr.Component;

public static class EMotorAutoEjectTypeExtensions
{
	public static string ToEnumString(this EMotorAutoEjectType value)
	{
		return value switch
		{
			EMotorAutoEjectType.NextHook => "NextHook", 
			EMotorAutoEjectType.PositionEntity => "PositionEntity", 
			_ => value.ToString(), 
		};
	}

	public static EMotorAutoEjectType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMotorAutoEjectType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMotorAutoEjectType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMotorAutoEjectType.NextHook;
			return false;
		}
		if (!(name == "NextHook"))
		{
			if (name == "PositionEntity")
			{
				value = EMotorAutoEjectType.PositionEntity;
				return true;
			}
			value = EMotorAutoEjectType.NextHook;
			return false;
		}
		value = EMotorAutoEjectType.NextHook;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "NextHook", "PositionEntity" };
	}

	public static EMotorAutoEjectType[] GetValues()
	{
		return new EMotorAutoEjectType[2]
		{
			EMotorAutoEjectType.NextHook,
			EMotorAutoEjectType.PositionEntity
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "NextHook", "PositionEntity" };
	}
}
