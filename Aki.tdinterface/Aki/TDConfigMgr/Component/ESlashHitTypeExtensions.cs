using System;

namespace Aki.TDConfigMgr.Component;

public static class ESlashHitTypeExtensions
{
	public static string ToEnumString(this ESlashHitType value)
	{
		return value switch
		{
			ESlashHitType.HeavySlash => "HeavySlash", 
			ESlashHitType.LightSlash => "LightSlash", 
			ESlashHitType.QTELeft => "QTELeft", 
			ESlashHitType.QTERight => "QTERight", 
			_ => value.ToString(), 
		};
	}

	public static ESlashHitType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESlashHitType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESlashHitType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESlashHitType.HeavySlash;
			return false;
		}
		switch (name)
		{
		case "HeavySlash":
			value = ESlashHitType.HeavySlash;
			return true;
		case "LightSlash":
			value = ESlashHitType.LightSlash;
			return true;
		case "QTELeft":
			value = ESlashHitType.QTELeft;
			return true;
		case "QTERight":
			value = ESlashHitType.QTERight;
			return true;
		default:
			value = ESlashHitType.HeavySlash;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "HeavySlash", "LightSlash", "QTELeft", "QTERight" };
	}

	public static ESlashHitType[] GetValues()
	{
		return new ESlashHitType[4]
		{
			ESlashHitType.HeavySlash,
			ESlashHitType.LightSlash,
			ESlashHitType.QTELeft,
			ESlashHitType.QTERight
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "HeavySlash", "LightSlash", "QTELeft", "QTERight" };
	}
}
