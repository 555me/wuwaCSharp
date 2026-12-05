using System;

namespace Aki.TDConfigMgr.Component;

public static class ERotationTypeExtensions
{
	public static string ToEnumString(this ERotationType value)
	{
		return value switch
		{
			ERotationType.Relative => "Relative", 
			ERotationType.Absolute => "Absolute", 
			_ => value.ToString(), 
		};
	}

	public static ERotationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERotationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERotationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERotationType.Relative;
			return false;
		}
		if (!(name == "Relative"))
		{
			if (name == "Absolute")
			{
				value = ERotationType.Absolute;
				return true;
			}
			value = ERotationType.Relative;
			return false;
		}
		value = ERotationType.Relative;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Relative", "Absolute" };
	}

	public static ERotationType[] GetValues()
	{
		return new ERotationType[2]
		{
			ERotationType.Relative,
			ERotationType.Absolute
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Relative", "Absolute" };
	}
}
