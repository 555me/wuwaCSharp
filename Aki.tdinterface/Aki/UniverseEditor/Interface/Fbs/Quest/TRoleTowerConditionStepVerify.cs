using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TRoleTowerConditionStepVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TRoleTowerConditionStep)typeId switch
		{
			TRoleTowerConditionStep.IRoleTowerConditionStepBattle => IRoleTowerConditionStepBattleVerify.Verify(verifier, tablePos), 
			TRoleTowerConditionStep.IRoleTowerConditionStepLoadSubLevel => IRoleTowerConditionStepLoadSubLevelVerify.Verify(verifier, tablePos), 
			TRoleTowerConditionStep.IRoleTowerConditionStepPrepare => IRoleTowerConditionStepPrepareVerify.Verify(verifier, tablePos), 
			TRoleTowerConditionStep.IRoleTowerConditionStepSettle => IRoleTowerConditionStepSettleVerify.Verify(verifier, tablePos), 
			TRoleTowerConditionStep.IRoleTowerConditionStepTeamUpgrade => IRoleTowerConditionStepTeamUpgradeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
