using System;

namespace Aki.TDConfigMgr.Action;

public static class ENpcGroupPerformNpcTypeExtensions
{
	public static string ToEnumString(this ENpcGroupPerformNpcType value)
	{
		return value switch
		{
			ENpcGroupPerformNpcType.LevelBCommonMale => "LevelBCommonMale", 
			ENpcGroupPerformNpcType.LevelBCommonFemale => "LevelBCommonFemale", 
			ENpcGroupPerformNpcType.EcologyBear => "EcologyBear", 
			_ => value.ToString(), 
		};
	}

	public static ENpcGroupPerformNpcType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ENpcGroupPerformNpcType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ENpcGroupPerformNpcType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ENpcGroupPerformNpcType.LevelBCommonMale;
			return false;
		}
		switch (name)
		{
		case "LevelBCommonMale":
			value = ENpcGroupPerformNpcType.LevelBCommonMale;
			return true;
		case "LevelBCommonFemale":
			value = ENpcGroupPerformNpcType.LevelBCommonFemale;
			return true;
		case "EcologyBear":
			value = ENpcGroupPerformNpcType.EcologyBear;
			return true;
		default:
			value = ENpcGroupPerformNpcType.LevelBCommonMale;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "LevelBCommonMale", "LevelBCommonFemale", "EcologyBear" };
	}

	public static ENpcGroupPerformNpcType[] GetValues()
	{
		return new ENpcGroupPerformNpcType[3]
		{
			ENpcGroupPerformNpcType.LevelBCommonMale,
			ENpcGroupPerformNpcType.LevelBCommonFemale,
			ENpcGroupPerformNpcType.EcologyBear
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "LevelBCommonMale", "LevelBCommonFemale", "EcologyBear" };
	}
}
