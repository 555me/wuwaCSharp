using System;

namespace Aki.TDConfigMgr.Action;

public static class EExecClientBattleActionTypeExtensions
{
	public static string ToEnumString(this EExecClientBattleActionType value)
	{
		return value switch
		{
			EExecClientBattleActionType.SendTagEventToControlCharacter => "SendTagEventToControlCharacter", 
			EExecClientBattleActionType.TriggerHookPointSkill => "TriggerHookPointSkill", 
			EExecClientBattleActionType.TriggerMotorSkill => "TriggerMotorSkill", 
			EExecClientBattleActionType.FollowShooterSkill => "FollowShooterSkill", 
			EExecClientBattleActionType.GroupAiCommunicate => "GroupAiCommunicate", 
			EExecClientBattleActionType.ChangeAnimalEmotionBubble => "ChangeAnimalEmotionBubble", 
			EExecClientBattleActionType.MonsterNpcInteract => "MonsterNpcInteract", 
			EExecClientBattleActionType.RoboSoldierSpecialHookSkill => "RoboSoldierSpecialHookSkill", 
			EExecClientBattleActionType.AssistCharacterMoveToPoint => "AssistCharacterMoveToPoint", 
			EExecClientBattleActionType.AssistCharacterStopMoveToPoint => "AssistCharacterStopMoveToPoint", 
			EExecClientBattleActionType.MechExecute => "MechExecute", 
			_ => value.ToString(), 
		};
	}

	public static EExecClientBattleActionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EExecClientBattleActionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EExecClientBattleActionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EExecClientBattleActionType.SendTagEventToControlCharacter;
			return false;
		}
		switch (name)
		{
		case "SendTagEventToControlCharacter":
			value = EExecClientBattleActionType.SendTagEventToControlCharacter;
			return true;
		case "TriggerHookPointSkill":
			value = EExecClientBattleActionType.TriggerHookPointSkill;
			return true;
		case "TriggerMotorSkill":
			value = EExecClientBattleActionType.TriggerMotorSkill;
			return true;
		case "FollowShooterSkill":
			value = EExecClientBattleActionType.FollowShooterSkill;
			return true;
		case "GroupAiCommunicate":
			value = EExecClientBattleActionType.GroupAiCommunicate;
			return true;
		case "ChangeAnimalEmotionBubble":
			value = EExecClientBattleActionType.ChangeAnimalEmotionBubble;
			return true;
		case "MonsterNpcInteract":
			value = EExecClientBattleActionType.MonsterNpcInteract;
			return true;
		case "RoboSoldierSpecialHookSkill":
			value = EExecClientBattleActionType.RoboSoldierSpecialHookSkill;
			return true;
		case "AssistCharacterMoveToPoint":
			value = EExecClientBattleActionType.AssistCharacterMoveToPoint;
			return true;
		case "AssistCharacterStopMoveToPoint":
			value = EExecClientBattleActionType.AssistCharacterStopMoveToPoint;
			return true;
		case "MechExecute":
			value = EExecClientBattleActionType.MechExecute;
			return true;
		default:
			value = EExecClientBattleActionType.SendTagEventToControlCharacter;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[11]
		{
			"SendTagEventToControlCharacter", "TriggerHookPointSkill", "TriggerMotorSkill", "FollowShooterSkill", "GroupAiCommunicate", "ChangeAnimalEmotionBubble", "MonsterNpcInteract", "RoboSoldierSpecialHookSkill", "AssistCharacterMoveToPoint", "AssistCharacterStopMoveToPoint",
			"MechExecute"
		};
	}

	public static EExecClientBattleActionType[] GetValues()
	{
		return new EExecClientBattleActionType[11]
		{
			EExecClientBattleActionType.SendTagEventToControlCharacter,
			EExecClientBattleActionType.TriggerHookPointSkill,
			EExecClientBattleActionType.TriggerMotorSkill,
			EExecClientBattleActionType.FollowShooterSkill,
			EExecClientBattleActionType.GroupAiCommunicate,
			EExecClientBattleActionType.ChangeAnimalEmotionBubble,
			EExecClientBattleActionType.MonsterNpcInteract,
			EExecClientBattleActionType.RoboSoldierSpecialHookSkill,
			EExecClientBattleActionType.AssistCharacterMoveToPoint,
			EExecClientBattleActionType.AssistCharacterStopMoveToPoint,
			EExecClientBattleActionType.MechExecute
		};
	}

	public static string[] GetNames()
	{
		return new string[11]
		{
			"SendTagEventToControlCharacter", "TriggerHookPointSkill", "TriggerMotorSkill", "FollowShooterSkill", "GroupAiCommunicate", "ChangeAnimalEmotionBubble", "MonsterNpcInteract", "RoboSoldierSpecialHookSkill", "AssistCharacterMoveToPoint", "AssistCharacterStopMoveToPoint",
			"MechExecute"
		};
	}
}
