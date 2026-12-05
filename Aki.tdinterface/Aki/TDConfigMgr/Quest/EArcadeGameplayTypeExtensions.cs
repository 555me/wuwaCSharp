using System;

namespace Aki.TDConfigMgr.Quest;

public static class EArcadeGameplayTypeExtensions
{
	public static string ToEnumString(this EArcadeGameplayType value)
	{
		return value switch
		{
			EArcadeGameplayType.DropCatch => "DropCatch", 
			EArcadeGameplayType.TetrisBoardGame => "TetrisBoardGame", 
			_ => value.ToString(), 
		};
	}

	public static EArcadeGameplayType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EArcadeGameplayType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EArcadeGameplayType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EArcadeGameplayType.DropCatch;
			return false;
		}
		if (!(name == "DropCatch"))
		{
			if (name == "TetrisBoardGame")
			{
				value = EArcadeGameplayType.TetrisBoardGame;
				return true;
			}
			value = EArcadeGameplayType.DropCatch;
			return false;
		}
		value = EArcadeGameplayType.DropCatch;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "DropCatch", "TetrisBoardGame" };
	}

	public static EArcadeGameplayType[] GetValues()
	{
		return new EArcadeGameplayType[2]
		{
			EArcadeGameplayType.DropCatch,
			EArcadeGameplayType.TetrisBoardGame
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "DropCatch", "TetrisBoardGame" };
	}
}
