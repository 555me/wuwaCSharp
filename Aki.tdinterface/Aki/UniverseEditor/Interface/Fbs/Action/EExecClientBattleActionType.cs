namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum EExecClientBattleActionType : byte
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
