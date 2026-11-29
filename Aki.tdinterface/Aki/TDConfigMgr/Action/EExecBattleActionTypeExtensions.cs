using System;

namespace Aki.TDConfigMgr.Action;

public static class EExecBattleActionTypeExtensions
{
	public static string ToEnumString(this EExecBattleActionType value)
	{
		return value switch
		{
			EExecBattleActionType.SetBattleTags => "SetBattleTags", 
			EExecBattleActionType.SendBattleEvents => "SendBattleEvents", 
			EExecBattleActionType.SendBattleEventsForMonsterSummon => "SendBattleEventsForMonsterSummon", 
			EExecBattleActionType.SetMonsterMoveTarget => "SetMonsterMoveTarget", 
			EExecBattleActionType.ExitMonsterMoveTarget => "ExitMonsterMoveTarget", 
			EExecBattleActionType.SetMonsterMoveWithSpline => "SetMonsterMoveWithSpline", 
			EExecBattleActionType.ExitMonsterMoveWithSpline => "ExitMonsterMoveWithSpline", 
			EExecBattleActionType.AssistCharacterMoveToPoint => "AssistCharacterMoveToPoint", 
			EExecBattleActionType.AssistCharacterStopMoveToPoint => "AssistCharacterStopMoveToPoint", 
			_ => value.ToString(), 
		};
	}

	public static EExecBattleActionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EExecBattleActionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EExecBattleActionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EExecBattleActionType.SetBattleTags;
			return false;
		}
		switch (name)
		{
		case "SetBattleTags":
			value = EExecBattleActionType.SetBattleTags;
			return true;
		case "SendBattleEvents":
			value = EExecBattleActionType.SendBattleEvents;
			return true;
		case "SendBattleEventsForMonsterSummon":
			value = EExecBattleActionType.SendBattleEventsForMonsterSummon;
			return true;
		case "SetMonsterMoveTarget":
			value = EExecBattleActionType.SetMonsterMoveTarget;
			return true;
		case "ExitMonsterMoveTarget":
			value = EExecBattleActionType.ExitMonsterMoveTarget;
			return true;
		case "SetMonsterMoveWithSpline":
			value = EExecBattleActionType.SetMonsterMoveWithSpline;
			return true;
		case "ExitMonsterMoveWithSpline":
			value = EExecBattleActionType.ExitMonsterMoveWithSpline;
			return true;
		case "AssistCharacterMoveToPoint":
			value = EExecBattleActionType.AssistCharacterMoveToPoint;
			return true;
		case "AssistCharacterStopMoveToPoint":
			value = EExecBattleActionType.AssistCharacterStopMoveToPoint;
			return true;
		default:
			value = EExecBattleActionType.SetBattleTags;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[9] { "SetBattleTags", "SendBattleEvents", "SendBattleEventsForMonsterSummon", "SetMonsterMoveTarget", "ExitMonsterMoveTarget", "SetMonsterMoveWithSpline", "ExitMonsterMoveWithSpline", "AssistCharacterMoveToPoint", "AssistCharacterStopMoveToPoint" };
	}

	public static EExecBattleActionType[] GetValues()
	{
		return new EExecBattleActionType[9]
		{
			EExecBattleActionType.SetBattleTags,
			EExecBattleActionType.SendBattleEvents,
			EExecBattleActionType.SendBattleEventsForMonsterSummon,
			EExecBattleActionType.SetMonsterMoveTarget,
			EExecBattleActionType.ExitMonsterMoveTarget,
			EExecBattleActionType.SetMonsterMoveWithSpline,
			EExecBattleActionType.ExitMonsterMoveWithSpline,
			EExecBattleActionType.AssistCharacterMoveToPoint,
			EExecBattleActionType.AssistCharacterStopMoveToPoint
		};
	}

	public static string[] GetNames()
	{
		return new string[9] { "SetBattleTags", "SendBattleEvents", "SendBattleEventsForMonsterSummon", "SetMonsterMoveTarget", "ExitMonsterMoveTarget", "SetMonsterMoveWithSpline", "ExitMonsterMoveWithSpline", "AssistCharacterMoveToPoint", "AssistCharacterStopMoveToPoint" };
	}
}
