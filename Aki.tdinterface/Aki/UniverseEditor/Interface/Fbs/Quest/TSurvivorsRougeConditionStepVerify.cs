using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TSurvivorsRougeConditionStepVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSurvivorsRougeConditionStep)typeId switch
		{
			TSurvivorsRougeConditionStep.ISurvivorsRougeConditionStepBattle => ISurvivorsRougeConditionStepBattleVerify.Verify(verifier, tablePos), 
			TSurvivorsRougeConditionStep.ISurvivorsRougeConditionStepChestReward => ISurvivorsRougeConditionStepChestRewardVerify.Verify(verifier, tablePos), 
			TSurvivorsRougeConditionStep.ISurvivorsRougeConditionStepChooseItem => ISurvivorsRougeConditionStepChooseItemVerify.Verify(verifier, tablePos), 
			TSurvivorsRougeConditionStep.ISurvivorsRougeConditionStepChooseWeapon => ISurvivorsRougeConditionStepChooseWeaponVerify.Verify(verifier, tablePos), 
			TSurvivorsRougeConditionStep.ISurvivorsRougeConditionStepEnd => ISurvivorsRougeConditionStepEndVerify.Verify(verifier, tablePos), 
			TSurvivorsRougeConditionStep.ISurvivorsRougeConditionStepPrepare => ISurvivorsRougeConditionStepPrepareVerify.Verify(verifier, tablePos), 
			TSurvivorsRougeConditionStep.ISurvivorsRougeConditionStepShopping => ISurvivorsRougeConditionStepShoppingVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
