using System;

namespace Aki.TDConfigMgr.Action;

public static class EUiStyleTypeOfLevelDExtensions
{
	public static string ToEnumString(this EUiStyleTypeOfLevelD value)
	{
		return value switch
		{
			EUiStyleTypeOfLevelD.GiantSubtitle => "GiantSubtitle", 
			EUiStyleTypeOfLevelD.PlayPiano => "PlayPiano", 
			_ => value.ToString(), 
		};
	}

	public static EUiStyleTypeOfLevelD FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EUiStyleTypeOfLevelD 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EUiStyleTypeOfLevelD value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EUiStyleTypeOfLevelD.GiantSubtitle;
			return false;
		}
		if (!(name == "GiantSubtitle"))
		{
			if (name == "PlayPiano")
			{
				value = EUiStyleTypeOfLevelD.PlayPiano;
				return true;
			}
			value = EUiStyleTypeOfLevelD.GiantSubtitle;
			return false;
		}
		value = EUiStyleTypeOfLevelD.GiantSubtitle;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "GiantSubtitle", "PlayPiano" };
	}

	public static EUiStyleTypeOfLevelD[] GetValues()
	{
		return new EUiStyleTypeOfLevelD[2]
		{
			EUiStyleTypeOfLevelD.GiantSubtitle,
			EUiStyleTypeOfLevelD.PlayPiano
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "GiantSubtitle", "PlayPiano" };
	}
}
