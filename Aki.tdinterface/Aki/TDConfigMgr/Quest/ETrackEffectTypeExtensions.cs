using System;

namespace Aki.TDConfigMgr.Quest;

public static class ETrackEffectTypeExtensions
{
	public static string ToEnumString(this ETrackEffectType value)
	{
		if (value == ETrackEffectType.AutoChange)
		{
			return "AutoChange";
		}
		return value.ToString();
	}

	public static ETrackEffectType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETrackEffectType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETrackEffectType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETrackEffectType.AutoChange;
			return false;
		}
		if (name == "AutoChange")
		{
			value = ETrackEffectType.AutoChange;
			return true;
		}
		value = ETrackEffectType.AutoChange;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "AutoChange" };
	}

	public static ETrackEffectType[] GetValues()
	{
		return new ETrackEffectType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "AutoChange" };
	}
}
