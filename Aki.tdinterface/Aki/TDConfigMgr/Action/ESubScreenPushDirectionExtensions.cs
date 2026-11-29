using System;

namespace Aki.TDConfigMgr.Action;

public static class ESubScreenPushDirectionExtensions
{
	public static string ToEnumString(this ESubScreenPushDirection value)
	{
		return value switch
		{
			ESubScreenPushDirection.Left => "Left", 
			ESubScreenPushDirection.Right => "Right", 
			_ => value.ToString(), 
		};
	}

	public static ESubScreenPushDirection FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESubScreenPushDirection 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESubScreenPushDirection value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESubScreenPushDirection.Left;
			return false;
		}
		if (!(name == "Left"))
		{
			if (name == "Right")
			{
				value = ESubScreenPushDirection.Right;
				return true;
			}
			value = ESubScreenPushDirection.Left;
			return false;
		}
		value = ESubScreenPushDirection.Left;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Left", "Right" };
	}

	public static ESubScreenPushDirection[] GetValues()
	{
		return new ESubScreenPushDirection[2]
		{
			ESubScreenPushDirection.Left,
			ESubScreenPushDirection.Right
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Left", "Right" };
	}
}
