using System;

namespace Aki.TDConfigMgr.Action;

public static class EBlendAnimTargetExtensions
{
	public static string ToEnumString(this EBlendAnimTarget value)
	{
		if (value == EBlendAnimTarget.Player)
		{
			return "Player";
		}
		return value.ToString();
	}

	public static EBlendAnimTarget FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EBlendAnimTarget 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EBlendAnimTarget value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EBlendAnimTarget.Player;
			return false;
		}
		if (name == "Player")
		{
			value = EBlendAnimTarget.Player;
			return true;
		}
		value = EBlendAnimTarget.Player;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Player" };
	}

	public static EBlendAnimTarget[] GetValues()
	{
		return new EBlendAnimTarget[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Player" };
	}
}
