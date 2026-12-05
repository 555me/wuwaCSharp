using System;

namespace Aki.TDConfigMgr.Action;

public static class ENpcGroupPerformInitiatorTypeExtensions
{
	public static string ToEnumString(this ENpcGroupPerformInitiatorType value)
	{
		if (value == ENpcGroupPerformInitiatorType.Player)
		{
			return "Player";
		}
		return value.ToString();
	}

	public static ENpcGroupPerformInitiatorType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ENpcGroupPerformInitiatorType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ENpcGroupPerformInitiatorType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ENpcGroupPerformInitiatorType.Player;
			return false;
		}
		if (name == "Player")
		{
			value = ENpcGroupPerformInitiatorType.Player;
			return true;
		}
		value = ENpcGroupPerformInitiatorType.Player;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Player" };
	}

	public static ENpcGroupPerformInitiatorType[] GetValues()
	{
		return new ENpcGroupPerformInitiatorType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Player" };
	}
}
