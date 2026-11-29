using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class ITrapDefenseConditionStepBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITrapDefenseConditionStepBase_Union)typeId switch
		{
			ITrapDefenseConditionStepBase_Union.ITrapDefenseConditionStepBase => ITrapDefenseConditionStepBaseVerify.Verify(verifier, tablePos), 
			ITrapDefenseConditionStepBase_Union.ITrapDefenseConditionStepReward => ITrapDefenseConditionStepRewardVerify.Verify(verifier, tablePos), 
			ITrapDefenseConditionStepBase_Union.ITrapDefenseConditionStepMapChange => ITrapDefenseConditionStepMapChangeVerify.Verify(verifier, tablePos), 
			ITrapDefenseConditionStepBase_Union.ITrapDefenseConditionStepPreview => ITrapDefenseConditionStepPreviewVerify.Verify(verifier, tablePos), 
			ITrapDefenseConditionStepBase_Union.ITrapDefenseConditionStepSpawnMonster => ITrapDefenseConditionStepSpawnMonsterVerify.Verify(verifier, tablePos), 
			ITrapDefenseConditionStepBase_Union.ITrapDefenseConditionStepLoadAndRestoreMap => ITrapDefenseConditionStepLoadAndRestoreMapVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
