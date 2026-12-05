using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TTrapDefenseConditionStepVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTrapDefenseConditionStep)typeId switch
		{
			TTrapDefenseConditionStep.ITrapDefenseConditionStepLoadAndRestoreMap => ITrapDefenseConditionStepLoadAndRestoreMapVerify.Verify(verifier, tablePos), 
			TTrapDefenseConditionStep.ITrapDefenseConditionStepMapChange => ITrapDefenseConditionStepMapChangeVerify.Verify(verifier, tablePos), 
			TTrapDefenseConditionStep.ITrapDefenseConditionStepPreview => ITrapDefenseConditionStepPreviewVerify.Verify(verifier, tablePos), 
			TTrapDefenseConditionStep.ITrapDefenseConditionStepReward => ITrapDefenseConditionStepRewardVerify.Verify(verifier, tablePos), 
			TTrapDefenseConditionStep.ITrapDefenseConditionStepSpawnMonster => ITrapDefenseConditionStepSpawnMonsterVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
