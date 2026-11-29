using System;

namespace Aki.TDConfigMgr.Action;

public static class EVisualNovelSubTypeExtensions
{
	public static string ToEnumString(this EVisualNovelSubType value)
	{
		if (value == EVisualNovelSubType.SolarSchool)
		{
			return "SolarSchool";
		}
		return value.ToString();
	}

	public static EVisualNovelSubType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EVisualNovelSubType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EVisualNovelSubType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EVisualNovelSubType.SolarSchool;
			return false;
		}
		if (name == "SolarSchool")
		{
			value = EVisualNovelSubType.SolarSchool;
			return true;
		}
		value = EVisualNovelSubType.SolarSchool;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "SolarSchool" };
	}

	public static EVisualNovelSubType[] GetValues()
	{
		return new EVisualNovelSubType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "SolarSchool" };
	}
}
