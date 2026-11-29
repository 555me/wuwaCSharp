using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TBvbPlayerOperationTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TBvbPlayerOperationType)typeId switch
		{
			TBvbPlayerOperationType.IBvbChangeBoardCard => IBvbChangeBoardCardVerify.Verify(verifier, tablePos), 
			TBvbPlayerOperationType.IBvbChangeHandCard => IBvbChangeHandCardVerify.Verify(verifier, tablePos), 
			TBvbPlayerOperationType.IBvbDeploy => IBvbDeployVerify.Verify(verifier, tablePos), 
			TBvbPlayerOperationType.IBvbEndTurn => IBvbEndTurnVerify.Verify(verifier, tablePos), 
			TBvbPlayerOperationType.IBvbEvolution => IBvbEvolutionVerify.Verify(verifier, tablePos), 
			TBvbPlayerOperationType.IBvbRecycleBoardCard => IBvbRecycleBoardCardVerify.Verify(verifier, tablePos), 
			TBvbPlayerOperationType.IBvbRecycleHandCard => IBvbRecycleHandCardVerify.Verify(verifier, tablePos), 
			TBvbPlayerOperationType.IBvbSelectCard => IBvbSelectCardVerify.Verify(verifier, tablePos), 
			TBvbPlayerOperationType.IBvbUseFieldCardSkill => IBvbUseFieldCardSkillVerify.Verify(verifier, tablePos), 
			TBvbPlayerOperationType.IBvbUseItemCardSkill => IBvbUseItemCardSkillVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
