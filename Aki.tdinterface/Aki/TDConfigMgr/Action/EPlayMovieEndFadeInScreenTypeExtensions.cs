using System;

namespace Aki.TDConfigMgr.Action;

public static class EPlayMovieEndFadeInScreenTypeExtensions
{
	public static string ToEnumString(this EPlayMovieEndFadeInScreenType value)
	{
		if (value == EPlayMovieEndFadeInScreenType.Black)
		{
			return "Black";
		}
		return value.ToString();
	}

	public static EPlayMovieEndFadeInScreenType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPlayMovieEndFadeInScreenType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPlayMovieEndFadeInScreenType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPlayMovieEndFadeInScreenType.Black;
			return false;
		}
		if (name == "Black")
		{
			value = EPlayMovieEndFadeInScreenType.Black;
			return true;
		}
		value = EPlayMovieEndFadeInScreenType.Black;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Black" };
	}

	public static EPlayMovieEndFadeInScreenType[] GetValues()
	{
		return new EPlayMovieEndFadeInScreenType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Black" };
	}
}
