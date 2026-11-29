using System;

namespace Aki.TDConfigMgr.Quest;

public static class EWordArtResourceTypeExtensions
{
	public static string ToEnumString(this EWordArtResourceType value)
	{
		if (value == EWordArtResourceType.Default)
		{
			return "Default";
		}
		return value.ToString();
	}

	public static EWordArtResourceType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EWordArtResourceType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EWordArtResourceType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EWordArtResourceType.Default;
			return false;
		}
		if (name == "Default")
		{
			value = EWordArtResourceType.Default;
			return true;
		}
		value = EWordArtResourceType.Default;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Default" };
	}

	public static EWordArtResourceType[] GetValues()
	{
		return new EWordArtResourceType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Default" };
	}
}
