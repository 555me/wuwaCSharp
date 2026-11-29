using System;

namespace Aki.TDConfigMgr.Component;

public static class EEffectSplineCreateModeExtensions
{
	public static string ToEnumString(this EEffectSplineCreateMode value)
	{
		return value switch
		{
			EEffectSplineCreateMode.WholeLine => "WholeLine", 
			EEffectSplineCreateMode.EquidistantPoint => "EquidistantPoint", 
			_ => value.ToString(), 
		};
	}

	public static EEffectSplineCreateMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EEffectSplineCreateMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EEffectSplineCreateMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EEffectSplineCreateMode.WholeLine;
			return false;
		}
		if (!(name == "WholeLine"))
		{
			if (name == "EquidistantPoint")
			{
				value = EEffectSplineCreateMode.EquidistantPoint;
				return true;
			}
			value = EEffectSplineCreateMode.WholeLine;
			return false;
		}
		value = EEffectSplineCreateMode.WholeLine;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "WholeLine", "EquidistantPoint" };
	}

	public static EEffectSplineCreateMode[] GetValues()
	{
		return new EEffectSplineCreateMode[2]
		{
			EEffectSplineCreateMode.WholeLine,
			EEffectSplineCreateMode.EquidistantPoint
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "WholeLine", "EquidistantPoint" };
	}
}
