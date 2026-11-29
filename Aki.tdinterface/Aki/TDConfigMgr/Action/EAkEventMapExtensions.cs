using System;

namespace Aki.TDConfigMgr.Action;

public static class EAkEventMapExtensions
{
	public static string ToEnumString(this EAkEventMap value)
	{
		if (value == EAkEventMap.PlayMapMusic)
		{
			return "PlayMapMusic";
		}
		return value.ToString();
	}

	public static EAkEventMap FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAkEventMap 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAkEventMap value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAkEventMap.PlayMapMusic;
			return false;
		}
		if (name == "PlayMapMusic")
		{
			value = EAkEventMap.PlayMapMusic;
			return true;
		}
		value = EAkEventMap.PlayMapMusic;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "PlayMapMusic" };
	}

	public static EAkEventMap[] GetValues()
	{
		return new EAkEventMap[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "PlayMapMusic" };
	}
}
