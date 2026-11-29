using System;

namespace Aki.TDConfigMgr.Component;

public static class ESlashDirTypeExtensions
{
	public static string ToEnumString(this ESlashDirType value)
	{
		return value switch
		{
			ESlashDirType.Horizontal => "Horizontal", 
			ESlashDirType.Vertical => "Vertical", 
			ESlashDirType.Positive45 => "Positive45", 
			ESlashDirType.Negative45 => "Negative45", 
			ESlashDirType.Positive30 => "Positive30", 
			ESlashDirType.Negative30 => "Negative30", 
			_ => value.ToString(), 
		};
	}

	public static ESlashDirType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESlashDirType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESlashDirType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESlashDirType.Horizontal;
			return false;
		}
		switch (name)
		{
		case "Horizontal":
			value = ESlashDirType.Horizontal;
			return true;
		case "Vertical":
			value = ESlashDirType.Vertical;
			return true;
		case "Positive45":
			value = ESlashDirType.Positive45;
			return true;
		case "Negative45":
			value = ESlashDirType.Negative45;
			return true;
		case "Positive30":
			value = ESlashDirType.Positive30;
			return true;
		case "Negative30":
			value = ESlashDirType.Negative30;
			return true;
		default:
			value = ESlashDirType.Horizontal;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[6] { "Horizontal", "Vertical", "Positive45", "Negative45", "Positive30", "Negative30" };
	}

	public static ESlashDirType[] GetValues()
	{
		return new ESlashDirType[6]
		{
			ESlashDirType.Horizontal,
			ESlashDirType.Vertical,
			ESlashDirType.Positive45,
			ESlashDirType.Negative45,
			ESlashDirType.Positive30,
			ESlashDirType.Negative30
		};
	}

	public static string[] GetNames()
	{
		return new string[6] { "Horizontal", "Vertical", "Positive45", "Negative45", "Positive30", "Negative30" };
	}
}
