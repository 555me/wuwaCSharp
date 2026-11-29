using System;

namespace Aki.TDConfigMgr.Action;

public static class EScreenTypeExtensions
{
	public static string ToEnumString(this EScreenType value)
	{
		return value switch
		{
			EScreenType.Main => "Main", 
			EScreenType.Sub => "Sub", 
			_ => value.ToString(), 
		};
	}

	public static EScreenType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EScreenType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EScreenType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EScreenType.Main;
			return false;
		}
		if (!(name == "Main"))
		{
			if (name == "Sub")
			{
				value = EScreenType.Sub;
				return true;
			}
			value = EScreenType.Main;
			return false;
		}
		value = EScreenType.Main;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Main", "Sub" };
	}

	public static EScreenType[] GetValues()
	{
		return new EScreenType[2]
		{
			EScreenType.Main,
			EScreenType.Sub
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Main", "Sub" };
	}
}
