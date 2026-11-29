using System;

namespace Aki.TDConfigMgr.Action;

public static class ELiveDanmakuClearTypeExtensions
{
	public static string ToEnumString(this ELiveDanmakuClearType value)
	{
		return value switch
		{
			ELiveDanmakuClearType.FinishCurrent => "FinishCurrent", 
			ELiveDanmakuClearType.ClearScreen => "ClearScreen", 
			_ => value.ToString(), 
		};
	}

	public static ELiveDanmakuClearType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELiveDanmakuClearType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELiveDanmakuClearType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELiveDanmakuClearType.FinishCurrent;
			return false;
		}
		if (!(name == "FinishCurrent"))
		{
			if (name == "ClearScreen")
			{
				value = ELiveDanmakuClearType.ClearScreen;
				return true;
			}
			value = ELiveDanmakuClearType.FinishCurrent;
			return false;
		}
		value = ELiveDanmakuClearType.FinishCurrent;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "FinishCurrent", "ClearScreen" };
	}

	public static ELiveDanmakuClearType[] GetValues()
	{
		return new ELiveDanmakuClearType[2]
		{
			ELiveDanmakuClearType.FinishCurrent,
			ELiveDanmakuClearType.ClearScreen
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "FinishCurrent", "ClearScreen" };
	}
}
