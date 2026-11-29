using System;

namespace Aki.TDConfigMgr.Quest;

public static class EProgressBarLeftTypeExtensions
{
	public static string ToEnumString(this EProgressBarLeftType value)
	{
		return value switch
		{
			EProgressBarLeftType.UseCount => "UseCount", 
			EProgressBarLeftType.UseVar => "UseVar", 
			_ => value.ToString(), 
		};
	}

	public static EProgressBarLeftType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EProgressBarLeftType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EProgressBarLeftType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EProgressBarLeftType.UseCount;
			return false;
		}
		if (!(name == "UseCount"))
		{
			if (name == "UseVar")
			{
				value = EProgressBarLeftType.UseVar;
				return true;
			}
			value = EProgressBarLeftType.UseCount;
			return false;
		}
		value = EProgressBarLeftType.UseCount;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "UseCount", "UseVar" };
	}

	public static EProgressBarLeftType[] GetValues()
	{
		return new EProgressBarLeftType[2]
		{
			EProgressBarLeftType.UseCount,
			EProgressBarLeftType.UseVar
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "UseCount", "UseVar" };
	}
}
