using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum EExecClientBattleActionType
{
	SendTagEventToControlCharacter,
	TriggerHookPointSkill,
	TriggerMotorSkill,
	FollowShooterSkill,
	GroupAiCommunicate,
	ChangeAnimalEmotionBubble,
	MonsterNpcInteract,
	RoboSoldierSpecialHookSkill,
	SetMonsterMoveWithSpline,
	MechExecute
}
