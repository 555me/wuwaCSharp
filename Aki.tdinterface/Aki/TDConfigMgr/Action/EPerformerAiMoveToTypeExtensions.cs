using System;

namespace Aki.TDConfigMgr.Action;

public static class EPerformerAiMoveToTypeExtensions
{
	public static string ToEnumString(this EPerformerAiMoveToType value)
	{
		return value switch
		{
			EPerformerAiMoveToType.Position => "Position", 
			EPerformerAiMoveToType.Entity => "Entity", 
			EPerformerAiMoveToType.Player => "Player", 
			_ => value.ToString(), 
		};
	}

	public static EPerformerAiMoveToType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPerformerAiMoveToType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPerformerAiMoveToType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPerformerAiMoveToType.Position;
			return false;
		}
		switch (name)
		{
		case "Position":
			value = EPerformerAiMoveToType.Position;
			return true;
		case "Entity":
			value = EPerformerAiMoveToType.Entity;
			return true;
		case "Player":
			value = EPerformerAiMoveToType.Player;
			return true;
		default:
			value = EPerformerAiMoveToType.Position;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Position", "Entity", "Player" };
	}

	public static EPerformerAiMoveToType[] GetValues()
	{
		return new EPerformerAiMoveToType[3]
		{
			EPerformerAiMoveToType.Position,
			EPerformerAiMoveToType.Entity,
			EPerformerAiMoveToType.Player
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Position", "Entity", "Player" };
	}
}
