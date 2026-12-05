using System;

namespace Aki.TDConfigMgr.Action;

public static class EPostAkEventExtensions
{
	public static string ToEnumString(this EPostAkEvent value)
	{
		return value switch
		{
			EPostAkEvent.Global => "Global", 
			EPostAkEvent.Target => "Target", 
			EPostAkEvent.Map => "Map", 
			EPostAkEvent.MusicSubtitle => "MusicSubtitle", 
			_ => value.ToString(), 
		};
	}

	public static EPostAkEvent FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPostAkEvent 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPostAkEvent value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPostAkEvent.Global;
			return false;
		}
		switch (name)
		{
		case "Global":
			value = EPostAkEvent.Global;
			return true;
		case "Target":
			value = EPostAkEvent.Target;
			return true;
		case "Map":
			value = EPostAkEvent.Map;
			return true;
		case "MusicSubtitle":
			value = EPostAkEvent.MusicSubtitle;
			return true;
		default:
			value = EPostAkEvent.Global;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Global", "Target", "Map", "MusicSubtitle" };
	}

	public static EPostAkEvent[] GetValues()
	{
		return new EPostAkEvent[4]
		{
			EPostAkEvent.Global,
			EPostAkEvent.Target,
			EPostAkEvent.Map,
			EPostAkEvent.MusicSubtitle
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Global", "Target", "Map", "MusicSubtitle" };
	}
}
