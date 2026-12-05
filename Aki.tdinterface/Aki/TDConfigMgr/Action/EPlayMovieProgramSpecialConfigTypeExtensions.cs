using System;

namespace Aki.TDConfigMgr.Action;

public static class EPlayMovieProgramSpecialConfigTypeExtensions
{
	public static string ToEnumString(this EPlayMovieProgramSpecialConfigType value)
	{
		if (value == EPlayMovieProgramSpecialConfigType.Mp4UiReplaceMaterial)
		{
			return "Mp4UiReplaceMaterial";
		}
		return value.ToString();
	}

	public static EPlayMovieProgramSpecialConfigType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPlayMovieProgramSpecialConfigType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPlayMovieProgramSpecialConfigType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPlayMovieProgramSpecialConfigType.Mp4UiReplaceMaterial;
			return false;
		}
		if (name == "Mp4UiReplaceMaterial")
		{
			value = EPlayMovieProgramSpecialConfigType.Mp4UiReplaceMaterial;
			return true;
		}
		value = EPlayMovieProgramSpecialConfigType.Mp4UiReplaceMaterial;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Mp4UiReplaceMaterial" };
	}

	public static EPlayMovieProgramSpecialConfigType[] GetValues()
	{
		return new EPlayMovieProgramSpecialConfigType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Mp4UiReplaceMaterial" };
	}
}
