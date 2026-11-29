using System;

namespace Aki.TDConfigMgr.Component;

public static class ETeleportActionTypeExtensions
{
	public static string ToEnumString(this ETeleportActionType value)
	{
		return value switch
		{
			ETeleportActionType.Dodge => "Dodge", 
			ETeleportActionType.SlideRailStart => "SlideRailStart", 
			_ => value.ToString(), 
		};
	}

	public static ETeleportActionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETeleportActionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETeleportActionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETeleportActionType.Dodge;
			return false;
		}
		if (!(name == "Dodge"))
		{
			if (name == "SlideRailStart")
			{
				value = ETeleportActionType.SlideRailStart;
				return true;
			}
			value = ETeleportActionType.Dodge;
			return false;
		}
		value = ETeleportActionType.Dodge;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Dodge", "SlideRailStart" };
	}

	public static ETeleportActionType[] GetValues()
	{
		return new ETeleportActionType[2]
		{
			ETeleportActionType.Dodge,
			ETeleportActionType.SlideRailStart
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Dodge", "SlideRailStart" };
	}
}
