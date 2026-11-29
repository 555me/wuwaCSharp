using System;

namespace Aki.TDConfigMgr.Component;

public static class ERefreshContentExtensions
{
	public static string ToEnumString(this ERefreshContent value)
	{
		return value switch
		{
			ERefreshContent.All => "All", 
			ERefreshContent.RandomEntity => "RandomEntity", 
			_ => value.ToString(), 
		};
	}

	public static ERefreshContent FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERefreshContent 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERefreshContent value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERefreshContent.All;
			return false;
		}
		if (!(name == "All"))
		{
			if (name == "RandomEntity")
			{
				value = ERefreshContent.RandomEntity;
				return true;
			}
			value = ERefreshContent.All;
			return false;
		}
		value = ERefreshContent.All;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "All", "RandomEntity" };
	}

	public static ERefreshContent[] GetValues()
	{
		return new ERefreshContent[2]
		{
			ERefreshContent.All,
			ERefreshContent.RandomEntity
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "All", "RandomEntity" };
	}
}
