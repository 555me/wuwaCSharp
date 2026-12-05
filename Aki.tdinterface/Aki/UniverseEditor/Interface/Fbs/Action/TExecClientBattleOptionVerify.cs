using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TExecClientBattleOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TExecClientBattleOption)typeId switch
		{
			TExecClientBattleOption.IAssistCharacterMoveToPoint => IAssistCharacterMoveToPointVerify.Verify(verifier, tablePos), 
			TExecClientBattleOption.IAssistCharacterStopMoveToPoint => IAssistCharacterStopMoveToPointVerify.Verify(verifier, tablePos), 
			TExecClientBattleOption.IChangeAnimalEmotionBubble => IChangeAnimalEmotionBubbleVerify.Verify(verifier, tablePos), 
			TExecClientBattleOption.IClientGroupAiCommunicate => IClientGroupAiCommunicateVerify.Verify(verifier, tablePos), 
			TExecClientBattleOption.IClientSendTagEventToControlCharacter => IClientSendTagEventToControlCharacterVerify.Verify(verifier, tablePos), 
			TExecClientBattleOption.IFollowShooterSkillSkill => IFollowShooterSkillSkillVerify.Verify(verifier, tablePos), 
			TExecClientBattleOption.IMechExecute => IMechExecuteVerify.Verify(verifier, tablePos), 
			TExecClientBattleOption.IMonsterNpcInteract => IMonsterNpcInteractVerify.Verify(verifier, tablePos), 
			TExecClientBattleOption.IRoboSoldierSpecialTriggerHookSkill => IRoboSoldierSpecialTriggerHookSkillVerify.Verify(verifier, tablePos), 
			TExecClientBattleOption.ITriggerHookPointSkill => ITriggerHookPointSkillVerify.Verify(verifier, tablePos), 
			TExecClientBattleOption.ITriggerMotorSkill => ITriggerMotorSkillVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
