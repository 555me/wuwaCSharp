using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IExecClientBattleActionType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IExecClientBattleActionType_Union)typeId switch
		{
			IExecClientBattleActionType_Union.IExecClientBattleActionType => IExecClientBattleActionTypeVerify.Verify(verifier, tablePos), 
			IExecClientBattleActionType_Union.IClientSendTagEventToControlCharacter => IClientSendTagEventToControlCharacterVerify.Verify(verifier, tablePos), 
			IExecClientBattleActionType_Union.ITriggerHookPointSkill => ITriggerHookPointSkillVerify.Verify(verifier, tablePos), 
			IExecClientBattleActionType_Union.ITriggerMotorSkill => ITriggerMotorSkillVerify.Verify(verifier, tablePos), 
			IExecClientBattleActionType_Union.IFollowShooterSkillSkill => IFollowShooterSkillSkillVerify.Verify(verifier, tablePos), 
			IExecClientBattleActionType_Union.IClientGroupAiCommunicate => IClientGroupAiCommunicateVerify.Verify(verifier, tablePos), 
			IExecClientBattleActionType_Union.IChangeAnimalEmotionBubble => IChangeAnimalEmotionBubbleVerify.Verify(verifier, tablePos), 
			IExecClientBattleActionType_Union.IMonsterNpcInteract => IMonsterNpcInteractVerify.Verify(verifier, tablePos), 
			IExecClientBattleActionType_Union.IRoboSoldierSpecialTriggerHookSkill => IRoboSoldierSpecialTriggerHookSkillVerify.Verify(verifier, tablePos), 
			IExecClientBattleActionType_Union.IAssistCharacterMoveToPoint => IAssistCharacterMoveToPointVerify.Verify(verifier, tablePos), 
			IExecClientBattleActionType_Union.IAssistCharacterStopMoveToPoint => IAssistCharacterStopMoveToPointVerify.Verify(verifier, tablePos), 
			IExecClientBattleActionType_Union.IMechExecute => IMechExecuteVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
