using System;

namespace Aki.TDConfigMgr.Action;

public static class EEffectTypeExtensions
{
	public static string ToEnumString(this EEffectType value)
	{
		return value switch
		{
			EEffectType.Effect => "Effect", 
			EEffectType.ScreenEffect => "ScreenEffect", 
			EEffectType.DissolveEffect => "DissolveEffect", 
			EEffectType.MpcEffect => "MpcEffect", 
			EEffectType.SwitchEffectState => "SwitchEffectState", 
			_ => value.ToString(), 
		};
	}

	public static EEffectType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EEffectType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EEffectType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EEffectType.Effect;
			return false;
		}
		switch (name)
		{
		case "Effect":
			value = EEffectType.Effect;
			return true;
		case "ScreenEffect":
			value = EEffectType.ScreenEffect;
			return true;
		case "DissolveEffect":
			value = EEffectType.DissolveEffect;
			return true;
		case "MpcEffect":
			value = EEffectType.MpcEffect;
			return true;
		case "SwitchEffectState":
			value = EEffectType.SwitchEffectState;
			return true;
		default:
			value = EEffectType.Effect;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "Effect", "ScreenEffect", "DissolveEffect", "MpcEffect", "SwitchEffectState" };
	}

	public static EEffectType[] GetValues()
	{
		return new EEffectType[5]
		{
			EEffectType.Effect,
			EEffectType.ScreenEffect,
			EEffectType.DissolveEffect,
			EEffectType.MpcEffect,
			EEffectType.SwitchEffectState
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "Effect", "ScreenEffect", "DissolveEffect", "MpcEffect", "SwitchEffectState" };
	}
}
