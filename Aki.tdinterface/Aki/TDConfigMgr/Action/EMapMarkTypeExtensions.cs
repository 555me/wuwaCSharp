using System;

namespace Aki.TDConfigMgr.Action;

public static class EMapMarkTypeExtensions
{
	public static string ToEnumString(this EMapMarkType value)
	{
		return value switch
		{
			EMapMarkType.Custom => "Custom", 
			EMapMarkType.Quest => "Quest", 
			_ => value.ToString(), 
		};
	}

	public static EMapMarkType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMapMarkType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMapMarkType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMapMarkType.Custom;
			return false;
		}
		if (!(name == "Custom"))
		{
			if (name == "Quest")
			{
				value = EMapMarkType.Quest;
				return true;
			}
			value = EMapMarkType.Custom;
			return false;
		}
		value = EMapMarkType.Custom;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Custom", "Quest" };
	}

	public static EMapMarkType[] GetValues()
	{
		return new EMapMarkType[2]
		{
			EMapMarkType.Custom,
			EMapMarkType.Quest
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Custom", "Quest" };
	}
}
