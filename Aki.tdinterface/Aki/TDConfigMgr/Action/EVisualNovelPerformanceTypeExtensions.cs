using System;

namespace Aki.TDConfigMgr.Action;

public static class EVisualNovelPerformanceTypeExtensions
{
	public static string ToEnumString(this EVisualNovelPerformanceType value)
	{
		return value switch
		{
			EVisualNovelPerformanceType.Enter => "Enter", 
			EVisualNovelPerformanceType.Exit => "Exit", 
			EVisualNovelPerformanceType.Move => "Move", 
			EVisualNovelPerformanceType.ModifyRole => "ModifyRole", 
			EVisualNovelPerformanceType.PortraitEffect => "PortraitEffect", 
			EVisualNovelPerformanceType.BackgroundMove => "BackgroundMove", 
			EVisualNovelPerformanceType.CgMove => "CgMove", 
			EVisualNovelPerformanceType.EnterBlackScreen => "EnterBlackScreen", 
			EVisualNovelPerformanceType.LeaveBlackScreen => "LeaveBlackScreen", 
			EVisualNovelPerformanceType.PlayScreenEffect => "PlayScreenEffect", 
			EVisualNovelPerformanceType.StopScreenEffect => "StopScreenEffect", 
			EVisualNovelPerformanceType.SendAudioEvent => "SendAudioEvent", 
			EVisualNovelPerformanceType.SwitchAudioState => "SwitchAudioState", 
			EVisualNovelPerformanceType.Transition => "Transition", 
			EVisualNovelPerformanceType.RoleIntroduction => "RoleIntroduction", 
			EVisualNovelPerformanceType.ActivityAction => "ActivityAction", 
			_ => value.ToString(), 
		};
	}

	public static EVisualNovelPerformanceType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EVisualNovelPerformanceType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EVisualNovelPerformanceType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EVisualNovelPerformanceType.Enter;
			return false;
		}
		switch (name)
		{
		case "Enter":
			value = EVisualNovelPerformanceType.Enter;
			return true;
		case "Exit":
			value = EVisualNovelPerformanceType.Exit;
			return true;
		case "Move":
			value = EVisualNovelPerformanceType.Move;
			return true;
		case "ModifyRole":
			value = EVisualNovelPerformanceType.ModifyRole;
			return true;
		case "PortraitEffect":
			value = EVisualNovelPerformanceType.PortraitEffect;
			return true;
		case "BackgroundMove":
			value = EVisualNovelPerformanceType.BackgroundMove;
			return true;
		case "CgMove":
			value = EVisualNovelPerformanceType.CgMove;
			return true;
		case "EnterBlackScreen":
			value = EVisualNovelPerformanceType.EnterBlackScreen;
			return true;
		case "LeaveBlackScreen":
			value = EVisualNovelPerformanceType.LeaveBlackScreen;
			return true;
		case "PlayScreenEffect":
			value = EVisualNovelPerformanceType.PlayScreenEffect;
			return true;
		case "StopScreenEffect":
			value = EVisualNovelPerformanceType.StopScreenEffect;
			return true;
		case "SendAudioEvent":
			value = EVisualNovelPerformanceType.SendAudioEvent;
			return true;
		case "SwitchAudioState":
			value = EVisualNovelPerformanceType.SwitchAudioState;
			return true;
		case "Transition":
			value = EVisualNovelPerformanceType.Transition;
			return true;
		case "RoleIntroduction":
			value = EVisualNovelPerformanceType.RoleIntroduction;
			return true;
		case "ActivityAction":
			value = EVisualNovelPerformanceType.ActivityAction;
			return true;
		default:
			value = EVisualNovelPerformanceType.Enter;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[16]
		{
			"Enter", "Exit", "Move", "ModifyRole", "PortraitEffect", "BackgroundMove", "CgMove", "EnterBlackScreen", "LeaveBlackScreen", "PlayScreenEffect",
			"StopScreenEffect", "SendAudioEvent", "SwitchAudioState", "Transition", "RoleIntroduction", "ActivityAction"
		};
	}

	public static EVisualNovelPerformanceType[] GetValues()
	{
		return new EVisualNovelPerformanceType[16]
		{
			EVisualNovelPerformanceType.Enter,
			EVisualNovelPerformanceType.Exit,
			EVisualNovelPerformanceType.Move,
			EVisualNovelPerformanceType.ModifyRole,
			EVisualNovelPerformanceType.PortraitEffect,
			EVisualNovelPerformanceType.BackgroundMove,
			EVisualNovelPerformanceType.CgMove,
			EVisualNovelPerformanceType.EnterBlackScreen,
			EVisualNovelPerformanceType.LeaveBlackScreen,
			EVisualNovelPerformanceType.PlayScreenEffect,
			EVisualNovelPerformanceType.StopScreenEffect,
			EVisualNovelPerformanceType.SendAudioEvent,
			EVisualNovelPerformanceType.SwitchAudioState,
			EVisualNovelPerformanceType.Transition,
			EVisualNovelPerformanceType.RoleIntroduction,
			EVisualNovelPerformanceType.ActivityAction
		};
	}

	public static string[] GetNames()
	{
		return new string[16]
		{
			"Enter", "Exit", "Move", "ModifyRole", "PortraitEffect", "BackgroundMove", "CgMove", "EnterBlackScreen", "LeaveBlackScreen", "PlayScreenEffect",
			"StopScreenEffect", "SendAudioEvent", "SwitchAudioState", "Transition", "RoleIntroduction", "ActivityAction"
		};
	}
}
