using System;

namespace Aki.TDConfigMgr.Action;

public static class EEnterMovieModeDurationTypeExtensions
{
	public static string ToEnumString(this EEnterMovieModeDurationType value)
	{
		return value switch
		{
			EEnterMovieModeDurationType.BorderAnimFinished => "BorderAnimFinished", 
			EEnterMovieModeDurationType.FixedTime => "FixedTime", 
			_ => value.ToString(), 
		};
	}

	public static EEnterMovieModeDurationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EEnterMovieModeDurationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EEnterMovieModeDurationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EEnterMovieModeDurationType.BorderAnimFinished;
			return false;
		}
		if (!(name == "BorderAnimFinished"))
		{
			if (name == "FixedTime")
			{
				value = EEnterMovieModeDurationType.FixedTime;
				return true;
			}
			value = EEnterMovieModeDurationType.BorderAnimFinished;
			return false;
		}
		value = EEnterMovieModeDurationType.BorderAnimFinished;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "BorderAnimFinished", "FixedTime" };
	}

	public static EEnterMovieModeDurationType[] GetValues()
	{
		return new EEnterMovieModeDurationType[2]
		{
			EEnterMovieModeDurationType.BorderAnimFinished,
			EEnterMovieModeDurationType.FixedTime
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "BorderAnimFinished", "FixedTime" };
	}
}
