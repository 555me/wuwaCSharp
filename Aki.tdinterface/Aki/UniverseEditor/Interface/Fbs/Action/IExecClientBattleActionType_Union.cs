namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum IExecClientBattleActionType_Union : byte
{
	NONE,
	IExecClientBattleActionType,
	IClientSendTagEventToControlCharacter,
	ITriggerHookPointSkill,
	ITriggerMotorSkill,
	IFollowShooterSkillSkill,
	IClientGroupAiCommunicate,
	IChangeAnimalEmotionBubble,
	IMonsterNpcInteract,
	IRoboSoldierSpecialTriggerHookSkill,
	IAssistCharacterMoveToPoint,
	IAssistCharacterStopMoveToPoint,
	IMechExecute
}
