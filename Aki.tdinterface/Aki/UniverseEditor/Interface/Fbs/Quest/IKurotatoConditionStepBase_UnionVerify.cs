using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IKurotatoConditionStepBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IKurotatoConditionStepBase_Union)typeId switch
		{
			IKurotatoConditionStepBase_Union.IKurotatoConditionStepBase => IKurotatoConditionStepBaseVerify.Verify(verifier, tablePos), 
			IKurotatoConditionStepBase_Union.IKurotatoConditionStepPrepare => IKurotatoConditionStepPrepareVerify.Verify(verifier, tablePos), 
			IKurotatoConditionStepBase_Union.IKurotatoConditionStepBattle => IKurotatoConditionStepBattleVerify.Verify(verifier, tablePos), 
			IKurotatoConditionStepBase_Union.IKurotatoConditionStepEnd => IKurotatoConditionStepEndVerify.Verify(verifier, tablePos), 
			IKurotatoConditionStepBase_Union.IKurotatoConditionStepSaveRole => IKurotatoConditionStepSaveRoleVerify.Verify(verifier, tablePos), 
			IKurotatoConditionStepBase_Union.IKurotatoConditionStepChestReward => IKurotatoConditionStepChestRewardVerify.Verify(verifier, tablePos), 
			IKurotatoConditionStepBase_Union.IKurotatoConditionStepUpgradeReward => IKurotatoConditionStepUpgradeRewardVerify.Verify(verifier, tablePos), 
			IKurotatoConditionStepBase_Union.IKurotatoConditionStepShopping => IKurotatoConditionStepShoppingVerify.Verify(verifier, tablePos), 
			IKurotatoConditionStepBase_Union.IKurotatoConditionStepUpdateBatch => IKurotatoConditionStepUpdateBatchVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
