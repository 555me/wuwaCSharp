using System;

namespace Aki.TDConfigMgr.Component;

public static class EStateRepPerfTypeExtensions
{
	public static string ToEnumString(this EStateRepPerfType value)
	{
		return value switch
		{
			EStateRepPerfType.SkillId => "SkillId", 
			EStateRepPerfType.MontagePath => "MontagePath", 
			EStateRepPerfType.Effects => "Effects", 
			_ => value.ToString(), 
		};
	}

	public static EStateRepPerfType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EStateRepPerfType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EStateRepPerfType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EStateRepPerfType.SkillId;
			return false;
		}
		switch (name)
		{
		case "SkillId":
			value = EStateRepPerfType.SkillId;
			return true;
		case "MontagePath":
			value = EStateRepPerfType.MontagePath;
			return true;
		case "Effects":
			value = EStateRepPerfType.Effects;
			return true;
		default:
			value = EStateRepPerfType.SkillId;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "SkillId", "MontagePath", "Effects" };
	}

	public static EStateRepPerfType[] GetValues()
	{
		return new EStateRepPerfType[3]
		{
			EStateRepPerfType.SkillId,
			EStateRepPerfType.MontagePath,
			EStateRepPerfType.Effects
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "SkillId", "MontagePath", "Effects" };
	}
}
