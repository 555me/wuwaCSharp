using System;

namespace Aki.TDConfigMgr.Action;

public static class ECountDownUiStyleExtensions
{
	public static string ToEnumString(this ECountDownUiStyle value)
	{
		return value switch
		{
			ECountDownUiStyle.Common => "Common", 
			ECountDownUiStyle.MotorRacing => "MotorRacing", 
			ECountDownUiStyle.MotorFight => "MotorFight", 
			_ => value.ToString(), 
		};
	}

	public static ECountDownUiStyle FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECountDownUiStyle 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECountDownUiStyle value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECountDownUiStyle.Common;
			return false;
		}
		switch (name)
		{
		case "Common":
			value = ECountDownUiStyle.Common;
			return true;
		case "MotorRacing":
			value = ECountDownUiStyle.MotorRacing;
			return true;
		case "MotorFight":
			value = ECountDownUiStyle.MotorFight;
			return true;
		default:
			value = ECountDownUiStyle.Common;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Common", "MotorRacing", "MotorFight" };
	}

	public static ECountDownUiStyle[] GetValues()
	{
		return new ECountDownUiStyle[3]
		{
			ECountDownUiStyle.Common,
			ECountDownUiStyle.MotorRacing,
			ECountDownUiStyle.MotorFight
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Common", "MotorRacing", "MotorFight" };
	}
}
