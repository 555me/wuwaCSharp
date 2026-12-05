using System;

namespace Aki.TDConfigMgr.Component;

public static class ENoRenderPortalTypeExtensions
{
	public static string ToEnumString(this ENoRenderPortalType value)
	{
		if (value == ENoRenderPortalType.Static)
		{
			return "Static";
		}
		return value.ToString();
	}

	public static ENoRenderPortalType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ENoRenderPortalType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ENoRenderPortalType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ENoRenderPortalType.Static;
			return false;
		}
		if (name == "Static")
		{
			value = ENoRenderPortalType.Static;
			return true;
		}
		value = ENoRenderPortalType.Static;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Static" };
	}

	public static ENoRenderPortalType[] GetValues()
	{
		return new ENoRenderPortalType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Static" };
	}
}
