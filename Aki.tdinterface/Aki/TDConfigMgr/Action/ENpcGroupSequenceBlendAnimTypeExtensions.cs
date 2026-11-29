using System;

namespace Aki.TDConfigMgr.Action;

public static class ENpcGroupSequenceBlendAnimTypeExtensions
{
	public static string ToEnumString(this ENpcGroupSequenceBlendAnimType value)
	{
		if (value == ENpcGroupSequenceBlendAnimType.AnimSequence)
		{
			return "AnimSequence";
		}
		return value.ToString();
	}

	public static ENpcGroupSequenceBlendAnimType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ENpcGroupSequenceBlendAnimType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ENpcGroupSequenceBlendAnimType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ENpcGroupSequenceBlendAnimType.AnimSequence;
			return false;
		}
		if (name == "AnimSequence")
		{
			value = ENpcGroupSequenceBlendAnimType.AnimSequence;
			return true;
		}
		value = ENpcGroupSequenceBlendAnimType.AnimSequence;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "AnimSequence" };
	}

	public static ENpcGroupSequenceBlendAnimType[] GetValues()
	{
		return new ENpcGroupSequenceBlendAnimType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "AnimSequence" };
	}
}
