using System;

namespace Aki.TDConfigMgr.Action;

public static class ESlidePerformTypeExtensions
{
	public static string ToEnumString(this ESlidePerformType value)
	{
		if (value == ESlidePerformType.SlopeSlide)
		{
			return "SlopeSlide";
		}
		return value.ToString();
	}

	public static ESlidePerformType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESlidePerformType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESlidePerformType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESlidePerformType.SlopeSlide;
			return false;
		}
		if (name == "SlopeSlide")
		{
			value = ESlidePerformType.SlopeSlide;
			return true;
		}
		value = ESlidePerformType.SlopeSlide;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "SlopeSlide" };
	}

	public static ESlidePerformType[] GetValues()
	{
		return new ESlidePerformType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "SlopeSlide" };
	}
}
