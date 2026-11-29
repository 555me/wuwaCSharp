using System;

namespace Aki.TDConfigMgr.Action;

public static class ESetTeleControlTypeExtensions
{
	public static string ToEnumString(this ESetTeleControlType value)
	{
		return value switch
		{
			ESetTeleControlType.OpenGravity => "OpenGravity", 
			ESetTeleControlType.SetResetPosition => "SetResetPosition", 
			_ => value.ToString(), 
		};
	}

	public static ESetTeleControlType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESetTeleControlType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESetTeleControlType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESetTeleControlType.OpenGravity;
			return false;
		}
		if (!(name == "OpenGravity"))
		{
			if (name == "SetResetPosition")
			{
				value = ESetTeleControlType.SetResetPosition;
				return true;
			}
			value = ESetTeleControlType.OpenGravity;
			return false;
		}
		value = ESetTeleControlType.OpenGravity;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "OpenGravity", "SetResetPosition" };
	}

	public static ESetTeleControlType[] GetValues()
	{
		return new ESetTeleControlType[2]
		{
			ESetTeleControlType.OpenGravity,
			ESetTeleControlType.SetResetPosition
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "OpenGravity", "SetResetPosition" };
	}
}
