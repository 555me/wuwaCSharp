using System;

namespace Aki.TDConfigMgr.Action;

public static class EPlayLevelSequenceTypeExtensions
{
	public static string ToEnumString(this EPlayLevelSequenceType value)
	{
		return value switch
		{
			EPlayLevelSequenceType.Direct => "direct", 
			EPlayLevelSequenceType.ShortestPath => "shortestPath", 
			EPlayLevelSequenceType.Loop => "loop", 
			EPlayLevelSequenceType.Instant => "instant", 
			_ => value.ToString(), 
		};
	}

	public static EPlayLevelSequenceType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPlayLevelSequenceType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPlayLevelSequenceType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPlayLevelSequenceType.Direct;
			return false;
		}
		switch (name)
		{
		case "direct":
			value = EPlayLevelSequenceType.Direct;
			return true;
		case "shortestPath":
			value = EPlayLevelSequenceType.ShortestPath;
			return true;
		case "loop":
			value = EPlayLevelSequenceType.Loop;
			return true;
		case "instant":
			value = EPlayLevelSequenceType.Instant;
			return true;
		default:
			value = EPlayLevelSequenceType.Direct;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "direct", "shortestPath", "loop", "instant" };
	}

	public static EPlayLevelSequenceType[] GetValues()
	{
		return new EPlayLevelSequenceType[4]
		{
			EPlayLevelSequenceType.Direct,
			EPlayLevelSequenceType.ShortestPath,
			EPlayLevelSequenceType.Loop,
			EPlayLevelSequenceType.Instant
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Direct", "ShortestPath", "Loop", "Instant" };
	}
}
