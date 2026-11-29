using System;

namespace Aki.TDConfigMgr.Action;

public static class EAspectRatioExtensions
{
	public static string ToEnumString(this EAspectRatio value)
	{
		return value switch
		{
			EAspectRatio.Ratio16x9 => "16:9", 
			EAspectRatio.Ratio21x9 => "21:9", 
			_ => value.ToString(), 
		};
	}

	public static EAspectRatio FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAspectRatio 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAspectRatio value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAspectRatio.Ratio16x9;
			return false;
		}
		if (!(name == "16:9"))
		{
			if (name == "21:9")
			{
				value = EAspectRatio.Ratio21x9;
				return true;
			}
			value = EAspectRatio.Ratio16x9;
			return false;
		}
		value = EAspectRatio.Ratio16x9;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "16:9", "21:9" };
	}

	public static EAspectRatio[] GetValues()
	{
		return new EAspectRatio[2]
		{
			EAspectRatio.Ratio16x9,
			EAspectRatio.Ratio21x9
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Ratio16x9", "Ratio21x9" };
	}
}
