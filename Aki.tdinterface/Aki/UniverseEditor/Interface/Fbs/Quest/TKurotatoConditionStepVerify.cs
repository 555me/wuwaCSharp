using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TKurotatoConditionStepVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TKurotatoConditionStep)typeId switch
		{
			TKurotatoConditionStep.IKurotatoConditionStepBattle => IKurotatoConditionStepBattleVerify.Verify(verifier, tablePos), 
			TKurotatoConditionStep.IKurotatoConditionStepChestReward => IKurotatoConditionStepChestRewardVerify.Verify(verifier, tablePos), 
			TKurotatoConditionStep.IKurotatoConditionStepEnd => IKurotatoConditionStepEndVerify.Verify(verifier, tablePos), 
			TKurotatoConditionStep.IKurotatoConditionStepPrepare => IKurotatoConditionStepPrepareVerify.Verify(verifier, tablePos), 
			TKurotatoConditionStep.IKurotatoConditionStepSaveRole => IKurotatoConditionStepSaveRoleVerify.Verify(verifier, tablePos), 
			TKurotatoConditionStep.IKurotatoConditionStepShopping => IKurotatoConditionStepShoppingVerify.Verify(verifier, tablePos), 
			TKurotatoConditionStep.IKurotatoConditionStepUpdateBatch => IKurotatoConditionStepUpdateBatchVerify.Verify(verifier, tablePos), 
			TKurotatoConditionStep.IKurotatoConditionStepUpgradeReward => IKurotatoConditionStepUpgradeRewardVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
