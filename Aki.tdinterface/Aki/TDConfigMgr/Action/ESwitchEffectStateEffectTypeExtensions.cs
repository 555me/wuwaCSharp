using System;

namespace Aki.TDConfigMgr.Action;

public static class ESwitchEffectStateEffectTypeExtensions
{
	public static string ToEnumString(this ESwitchEffectStateEffectType value)
	{
		return value switch
		{
			ESwitchEffectStateEffectType.ScreenEffect => "ScreenEffect", 
			ESwitchEffectStateEffectType.TrailChain => "TrailChain", 
			_ => value.ToString(), 
		};
	}

	public static ESwitchEffectStateEffectType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESwitchEffectStateEffectType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESwitchEffectStateEffectType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESwitchEffectStateEffectType.ScreenEffect;
			return false;
		}
		if (!(name == "ScreenEffect"))
		{
			if (name == "TrailChain")
			{
				value = ESwitchEffectStateEffectType.TrailChain;
				return true;
			}
			value = ESwitchEffectStateEffectType.ScreenEffect;
			return false;
		}
		value = ESwitchEffectStateEffectType.ScreenEffect;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "ScreenEffect", "TrailChain" };
	}

	public static ESwitchEffectStateEffectType[] GetValues()
	{
		return new ESwitchEffectStateEffectType[2]
		{
			ESwitchEffectStateEffectType.ScreenEffect,
			ESwitchEffectStateEffectType.TrailChain
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "ScreenEffect", "TrailChain" };
	}
}
