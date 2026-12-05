using System;

namespace Aki.TDConfigMgr.Action;

public static class ELiveDanmakuLinkTypeExtensions
{
	public static string ToEnumString(this ELiveDanmakuLinkType value)
	{
		return value switch
		{
			ELiveDanmakuLinkType.KeepCurrent => "KeepCurrent", 
			ELiveDanmakuLinkType.ClearAndReload => "ClearAndReload", 
			_ => value.ToString(), 
		};
	}

	public static ELiveDanmakuLinkType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELiveDanmakuLinkType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELiveDanmakuLinkType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELiveDanmakuLinkType.KeepCurrent;
			return false;
		}
		if (!(name == "KeepCurrent"))
		{
			if (name == "ClearAndReload")
			{
				value = ELiveDanmakuLinkType.ClearAndReload;
				return true;
			}
			value = ELiveDanmakuLinkType.KeepCurrent;
			return false;
		}
		value = ELiveDanmakuLinkType.KeepCurrent;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "KeepCurrent", "ClearAndReload" };
	}

	public static ELiveDanmakuLinkType[] GetValues()
	{
		return new ELiveDanmakuLinkType[2]
		{
			ELiveDanmakuLinkType.KeepCurrent,
			ELiveDanmakuLinkType.ClearAndReload
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "KeepCurrent", "ClearAndReload" };
	}
}
