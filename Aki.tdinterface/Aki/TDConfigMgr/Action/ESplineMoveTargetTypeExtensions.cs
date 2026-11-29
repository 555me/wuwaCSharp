using System;

namespace Aki.TDConfigMgr.Action;

public static class ESplineMoveTargetTypeExtensions
{
	public static string ToEnumString(this ESplineMoveTargetType value)
	{
		return value switch
		{
			ESplineMoveTargetType.Entity => "Entity", 
			ESplineMoveTargetType.Player => "Player", 
			ESplineMoveTargetType.AssistCharacter => "AssistCharacter", 
			_ => value.ToString(), 
		};
	}

	public static ESplineMoveTargetType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESplineMoveTargetType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESplineMoveTargetType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESplineMoveTargetType.Entity;
			return false;
		}
		switch (name)
		{
		case "Entity":
			value = ESplineMoveTargetType.Entity;
			return true;
		case "Player":
			value = ESplineMoveTargetType.Player;
			return true;
		case "AssistCharacter":
			value = ESplineMoveTargetType.AssistCharacter;
			return true;
		default:
			value = ESplineMoveTargetType.Entity;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Entity", "Player", "AssistCharacter" };
	}

	public static ESplineMoveTargetType[] GetValues()
	{
		return new ESplineMoveTargetType[3]
		{
			ESplineMoveTargetType.Entity,
			ESplineMoveTargetType.Player,
			ESplineMoveTargetType.AssistCharacter
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Entity", "Player", "AssistCharacter" };
	}
}
