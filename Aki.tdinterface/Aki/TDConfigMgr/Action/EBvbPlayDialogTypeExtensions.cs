using System;

namespace Aki.TDConfigMgr.Action;

public static class EBvbPlayDialogTypeExtensions
{
	public static string ToEnumString(this EBvbPlayDialogType value)
	{
		return value switch
		{
			EBvbPlayDialogType.DungeonBegin => "DungeonBegin", 
			EBvbPlayDialogType.PlayerBattleWin => "PlayerBattleWin", 
			EBvbPlayDialogType.PlayerWin => "PlayerWin", 
			EBvbPlayDialogType.PlayerLose => "PlayerLose", 
			EBvbPlayDialogType.NewTurnBegin => "NewTurnBegin", 
			_ => value.ToString(), 
		};
	}

	public static EBvbPlayDialogType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EBvbPlayDialogType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EBvbPlayDialogType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EBvbPlayDialogType.DungeonBegin;
			return false;
		}
		switch (name)
		{
		case "DungeonBegin":
			value = EBvbPlayDialogType.DungeonBegin;
			return true;
		case "PlayerBattleWin":
			value = EBvbPlayDialogType.PlayerBattleWin;
			return true;
		case "PlayerWin":
			value = EBvbPlayDialogType.PlayerWin;
			return true;
		case "PlayerLose":
			value = EBvbPlayDialogType.PlayerLose;
			return true;
		case "NewTurnBegin":
			value = EBvbPlayDialogType.NewTurnBegin;
			return true;
		default:
			value = EBvbPlayDialogType.DungeonBegin;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "DungeonBegin", "PlayerBattleWin", "PlayerWin", "PlayerLose", "NewTurnBegin" };
	}

	public static EBvbPlayDialogType[] GetValues()
	{
		return new EBvbPlayDialogType[5]
		{
			EBvbPlayDialogType.DungeonBegin,
			EBvbPlayDialogType.PlayerBattleWin,
			EBvbPlayDialogType.PlayerWin,
			EBvbPlayDialogType.PlayerLose,
			EBvbPlayDialogType.NewTurnBegin
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "DungeonBegin", "PlayerBattleWin", "PlayerWin", "PlayerLose", "NewTurnBegin" };
	}
}
