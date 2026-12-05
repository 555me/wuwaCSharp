using System;

namespace Aki.TDConfigMgr.Action;

public static class EMovieBackgroundTypeExtensions
{
	public static string ToEnumString(this EMovieBackgroundType value)
	{
		return value switch
		{
			EMovieBackgroundType.White => "White", 
			EMovieBackgroundType.Black => "Black", 
			_ => value.ToString(), 
		};
	}

	public static EMovieBackgroundType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMovieBackgroundType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMovieBackgroundType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMovieBackgroundType.White;
			return false;
		}
		if (!(name == "White"))
		{
			if (name == "Black")
			{
				value = EMovieBackgroundType.Black;
				return true;
			}
			value = EMovieBackgroundType.White;
			return false;
		}
		value = EMovieBackgroundType.White;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "White", "Black" };
	}

	public static EMovieBackgroundType[] GetValues()
	{
		return new EMovieBackgroundType[2]
		{
			EMovieBackgroundType.White,
			EMovieBackgroundType.Black
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "White", "Black" };
	}
}
