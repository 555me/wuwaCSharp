using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IRoleTowerConditionStepBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRoleTowerConditionStepBase_Union)typeId switch
		{
			IRoleTowerConditionStepBase_Union.IRoleTowerConditionStepBase => IRoleTowerConditionStepBaseVerify.Verify(verifier, tablePos), 
			IRoleTowerConditionStepBase_Union.IRoleTowerConditionStepPrepare => IRoleTowerConditionStepPrepareVerify.Verify(verifier, tablePos), 
			IRoleTowerConditionStepBase_Union.IRoleTowerConditionStepBattle => IRoleTowerConditionStepBattleVerify.Verify(verifier, tablePos), 
			IRoleTowerConditionStepBase_Union.IRoleTowerConditionStepSettle => IRoleTowerConditionStepSettleVerify.Verify(verifier, tablePos), 
			IRoleTowerConditionStepBase_Union.IRoleTowerConditionStepTeamUpgrade => IRoleTowerConditionStepTeamUpgradeVerify.Verify(verifier, tablePos), 
			IRoleTowerConditionStepBase_Union.IRoleTowerConditionStepLoadSubLevel => IRoleTowerConditionStepLoadSubLevelVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
