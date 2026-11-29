using System;

namespace Aki.TDConfigMgr.Component;

public static class ELookAtRotateModeExtensions
{
	public static string ToEnumString(this ELookAtRotateMode value)
	{
		return value switch
		{
			ELookAtRotateMode.KeepInitialPitchRoll => "KeepInitialPitchRoll", 
			ELookAtRotateMode.AllAxisLookAt => "AllAxisLookAt", 
			_ => value.ToString(), 
		};
	}

	public static ELookAtRotateMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELookAtRotateMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELookAtRotateMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELookAtRotateMode.KeepInitialPitchRoll;
			return false;
		}
		if (!(name == "KeepInitialPitchRoll"))
		{
			if (name == "AllAxisLookAt")
			{
				value = ELookAtRotateMode.AllAxisLookAt;
				return true;
			}
			value = ELookAtRotateMode.KeepInitialPitchRoll;
			return false;
		}
		value = ELookAtRotateMode.KeepInitialPitchRoll;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "KeepInitialPitchRoll", "AllAxisLookAt" };
	}

	public static ELookAtRotateMode[] GetValues()
	{
		return new ELookAtRotateMode[2]
		{
			ELookAtRotateMode.KeepInitialPitchRoll,
			ELookAtRotateMode.AllAxisLookAt
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "KeepInitialPitchRoll", "AllAxisLookAt" };
	}
}
