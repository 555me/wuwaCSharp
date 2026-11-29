using System;

namespace Aki.TDConfigMgr.Component;

public static class EPortalTypeExtensions
{
	public static string ToEnumString(this EPortalType value)
	{
		return value switch
		{
			EPortalType.Static => "Static", 
			EPortalType.Dynamic => "Dynamic", 
			_ => value.ToString(), 
		};
	}

	public static EPortalType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPortalType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPortalType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPortalType.Static;
			return false;
		}
		if (!(name == "Static"))
		{
			if (name == "Dynamic")
			{
				value = EPortalType.Dynamic;
				return true;
			}
			value = EPortalType.Static;
			return false;
		}
		value = EPortalType.Static;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Static", "Dynamic" };
	}

	public static EPortalType[] GetValues()
	{
		return new EPortalType[2]
		{
			EPortalType.Static,
			EPortalType.Dynamic
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Static", "Dynamic" };
	}
}
