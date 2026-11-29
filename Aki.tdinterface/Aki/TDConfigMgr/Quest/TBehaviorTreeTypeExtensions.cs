using System;

namespace Aki.TDConfigMgr.Quest;

public static class TBehaviorTreeTypeExtensions
{
	public static string ToEnumString(this TBehaviorTreeType value)
	{
		return value switch
		{
			TBehaviorTreeType.BehaviorTreeFragment => "BehaviorTreeFragment", 
			TBehaviorTreeType.LevelPlay => "LevelPlay", 
			TBehaviorTreeType.Quest => "Quest", 
			_ => value.ToString(), 
		};
	}

	public static TBehaviorTreeType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 TBehaviorTreeType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out TBehaviorTreeType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = TBehaviorTreeType.BehaviorTreeFragment;
			return false;
		}
		switch (name)
		{
		case "BehaviorTreeFragment":
			value = TBehaviorTreeType.BehaviorTreeFragment;
			return true;
		case "LevelPlay":
			value = TBehaviorTreeType.LevelPlay;
			return true;
		case "Quest":
			value = TBehaviorTreeType.Quest;
			return true;
		default:
			value = TBehaviorTreeType.BehaviorTreeFragment;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "BehaviorTreeFragment", "LevelPlay", "Quest" };
	}

	public static TBehaviorTreeType[] GetValues()
	{
		return new TBehaviorTreeType[3]
		{
			TBehaviorTreeType.BehaviorTreeFragment,
			TBehaviorTreeType.LevelPlay,
			TBehaviorTreeType.Quest
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "BehaviorTreeFragment", "LevelPlay", "Quest" };
	}
}
