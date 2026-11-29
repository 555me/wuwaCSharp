using System;

namespace Aki.TDConfigMgr.Action;

public static class ESwitchSubLevelsTypeExtensions
{
	public static string ToEnumString(this ESwitchSubLevelsType value)
	{
		return value switch
		{
			ESwitchSubLevelsType.Directly => "Directly", 
			ESwitchSubLevelsType.Preload => "Preload", 
			ESwitchSubLevelsType.Permission => "Permission", 
			_ => value.ToString(), 
		};
	}

	public static ESwitchSubLevelsType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESwitchSubLevelsType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESwitchSubLevelsType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESwitchSubLevelsType.Directly;
			return false;
		}
		switch (name)
		{
		case "Directly":
			value = ESwitchSubLevelsType.Directly;
			return true;
		case "Preload":
			value = ESwitchSubLevelsType.Preload;
			return true;
		case "Permission":
			value = ESwitchSubLevelsType.Permission;
			return true;
		default:
			value = ESwitchSubLevelsType.Directly;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Directly", "Preload", "Permission" };
	}

	public static ESwitchSubLevelsType[] GetValues()
	{
		return new ESwitchSubLevelsType[3]
		{
			ESwitchSubLevelsType.Directly,
			ESwitchSubLevelsType.Preload,
			ESwitchSubLevelsType.Permission
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Directly", "Preload", "Permission" };
	}
}
