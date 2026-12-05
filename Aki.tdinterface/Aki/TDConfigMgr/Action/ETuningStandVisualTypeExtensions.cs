using System;

namespace Aki.TDConfigMgr.Action;

public static class ETuningStandVisualTypeExtensions
{
	public static string ToEnumString(this ETuningStandVisualType value)
	{
		return value switch
		{
			ETuningStandVisualType.Tuning => "Tuning", 
			ETuningStandVisualType.Challenge => "Challenge", 
			_ => value.ToString(), 
		};
	}

	public static ETuningStandVisualType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETuningStandVisualType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETuningStandVisualType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETuningStandVisualType.Tuning;
			return false;
		}
		if (!(name == "Tuning"))
		{
			if (name == "Challenge")
			{
				value = ETuningStandVisualType.Challenge;
				return true;
			}
			value = ETuningStandVisualType.Tuning;
			return false;
		}
		value = ETuningStandVisualType.Tuning;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Tuning", "Challenge" };
	}

	public static ETuningStandVisualType[] GetValues()
	{
		return new ETuningStandVisualType[2]
		{
			ETuningStandVisualType.Tuning,
			ETuningStandVisualType.Challenge
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Tuning", "Challenge" };
	}
}
