using System;

namespace Aki.TDConfigMgr.Action;

public static class EOverrideAudioLevelExtensions
{
	public static string ToEnumString(this EOverrideAudioLevel value)
	{
		return value switch
		{
			EOverrideAudioLevel.LevelA => "LevelA", 
			EOverrideAudioLevel.LevelB => "LevelB", 
			EOverrideAudioLevel.LevelC => "LevelC", 
			EOverrideAudioLevel.LevelD => "LevelD", 
			_ => value.ToString(), 
		};
	}

	public static EOverrideAudioLevel FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EOverrideAudioLevel 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EOverrideAudioLevel value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EOverrideAudioLevel.LevelA;
			return false;
		}
		switch (name)
		{
		case "LevelA":
			value = EOverrideAudioLevel.LevelA;
			return true;
		case "LevelB":
			value = EOverrideAudioLevel.LevelB;
			return true;
		case "LevelC":
			value = EOverrideAudioLevel.LevelC;
			return true;
		case "LevelD":
			value = EOverrideAudioLevel.LevelD;
			return true;
		default:
			value = EOverrideAudioLevel.LevelA;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "LevelA", "LevelB", "LevelC", "LevelD" };
	}

	public static EOverrideAudioLevel[] GetValues()
	{
		return new EOverrideAudioLevel[4]
		{
			EOverrideAudioLevel.LevelA,
			EOverrideAudioLevel.LevelB,
			EOverrideAudioLevel.LevelC,
			EOverrideAudioLevel.LevelD
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "LevelA", "LevelB", "LevelC", "LevelD" };
	}
}
