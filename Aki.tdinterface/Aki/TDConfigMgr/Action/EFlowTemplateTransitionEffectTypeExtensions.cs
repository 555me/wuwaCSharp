using System;

namespace Aki.TDConfigMgr.Action;

public static class EFlowTemplateTransitionEffectTypeExtensions
{
	public static string ToEnumString(this EFlowTemplateTransitionEffectType value)
	{
		if (value == EFlowTemplateTransitionEffectType.Blur)
		{
			return "Blur";
		}
		return value.ToString();
	}

	public static EFlowTemplateTransitionEffectType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFlowTemplateTransitionEffectType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFlowTemplateTransitionEffectType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFlowTemplateTransitionEffectType.Blur;
			return false;
		}
		if (name == "Blur")
		{
			value = EFlowTemplateTransitionEffectType.Blur;
			return true;
		}
		value = EFlowTemplateTransitionEffectType.Blur;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Blur" };
	}

	public static EFlowTemplateTransitionEffectType[] GetValues()
	{
		return new EFlowTemplateTransitionEffectType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Blur" };
	}
}
