using System;

namespace Aki.TDConfigMgr.Action;

public static class EAvgVisualEffectExtensions
{
	public static string ToEnumString(this EAvgVisualEffect value)
	{
		return value switch
		{
			EAvgVisualEffect.Default => "Default", 
			EAvgVisualEffect.Highlight => "Highlight", 
			EAvgVisualEffect.Darken => "Darken", 
			_ => value.ToString(), 
		};
	}

	public static EAvgVisualEffect FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAvgVisualEffect 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAvgVisualEffect value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAvgVisualEffect.Default;
			return false;
		}
		switch (name)
		{
		case "Default":
			value = EAvgVisualEffect.Default;
			return true;
		case "Highlight":
			value = EAvgVisualEffect.Highlight;
			return true;
		case "Darken":
			value = EAvgVisualEffect.Darken;
			return true;
		default:
			value = EAvgVisualEffect.Default;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Default", "Highlight", "Darken" };
	}

	public static EAvgVisualEffect[] GetValues()
	{
		return new EAvgVisualEffect[3]
		{
			EAvgVisualEffect.Default,
			EAvgVisualEffect.Highlight,
			EAvgVisualEffect.Darken
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Default", "Highlight", "Darken" };
	}
}
