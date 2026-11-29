using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class ISurvivorsRougeConditionStepBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISurvivorsRougeConditionStepBase_Union)typeId switch
		{
			ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepBase => ISurvivorsRougeConditionStepBaseVerify.Verify(verifier, tablePos), 
			ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepPrepare => ISurvivorsRougeConditionStepPrepareVerify.Verify(verifier, tablePos), 
			ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepBattle => ISurvivorsRougeConditionStepBattleVerify.Verify(verifier, tablePos), 
			ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepEnd => ISurvivorsRougeConditionStepEndVerify.Verify(verifier, tablePos), 
			ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepChestReward => ISurvivorsRougeConditionStepChestRewardVerify.Verify(verifier, tablePos), 
			ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepChooseWeapon => ISurvivorsRougeConditionStepChooseWeaponVerify.Verify(verifier, tablePos), 
			ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepChooseItem => ISurvivorsRougeConditionStepChooseItemVerify.Verify(verifier, tablePos), 
			ISurvivorsRougeConditionStepBase_Union.ISurvivorsRougeConditionStepShopping => ISurvivorsRougeConditionStepShoppingVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
