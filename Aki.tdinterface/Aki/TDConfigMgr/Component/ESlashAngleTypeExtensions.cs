using System;

namespace Aki.TDConfigMgr.Component;

public static class ESlashAngleTypeExtensions
{
	public static string ToEnumString(this ESlashAngleType value)
	{
		return value switch
		{
			ESlashAngleType.Slash45 => "Slash45", 
			ESlashAngleType.Slash30 => "Slash30", 
			_ => value.ToString(), 
		};
	}

	public static ESlashAngleType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESlashAngleType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESlashAngleType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESlashAngleType.Slash45;
			return false;
		}
		if (!(name == "Slash45"))
		{
			if (name == "Slash30")
			{
				value = ESlashAngleType.Slash30;
				return true;
			}
			value = ESlashAngleType.Slash45;
			return false;
		}
		value = ESlashAngleType.Slash45;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Slash45", "Slash30" };
	}

	public static ESlashAngleType[] GetValues()
	{
		return new ESlashAngleType[2]
		{
			ESlashAngleType.Slash45,
			ESlashAngleType.Slash30
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Slash45", "Slash30" };
	}
}
