using System;

namespace Aki.TDConfigMgr.Quest;

public static class EWordArtEffectiveTargetTypeExtensions
{
	public static string ToEnumString(this EWordArtEffectiveTargetType value)
	{
		if (value == EWordArtEffectiveTargetType.Number)
		{
			return "Number";
		}
		return value.ToString();
	}

	public static EWordArtEffectiveTargetType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EWordArtEffectiveTargetType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EWordArtEffectiveTargetType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EWordArtEffectiveTargetType.Number;
			return false;
		}
		if (name == "Number")
		{
			value = EWordArtEffectiveTargetType.Number;
			return true;
		}
		value = EWordArtEffectiveTargetType.Number;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Number" };
	}

	public static EWordArtEffectiveTargetType[] GetValues()
	{
		return new EWordArtEffectiveTargetType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Number" };
	}
}
