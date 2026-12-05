using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IBvbPlayerOperationType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IBvbPlayerOperationType_Union)typeId switch
		{
			IBvbPlayerOperationType_Union.IBvbPlayerOperationType => IBvbPlayerOperationTypeVerify.Verify(verifier, tablePos), 
			IBvbPlayerOperationType_Union.IBvbDeploy => IBvbDeployVerify.Verify(verifier, tablePos), 
			IBvbPlayerOperationType_Union.IBvbEvolution => IBvbEvolutionVerify.Verify(verifier, tablePos), 
			IBvbPlayerOperationType_Union.IBvbChangeHandCard => IBvbChangeHandCardVerify.Verify(verifier, tablePos), 
			IBvbPlayerOperationType_Union.IBvbChangeBoardCard => IBvbChangeBoardCardVerify.Verify(verifier, tablePos), 
			IBvbPlayerOperationType_Union.IBvbRecycleHandCard => IBvbRecycleHandCardVerify.Verify(verifier, tablePos), 
			IBvbPlayerOperationType_Union.IBvbRecycleBoardCard => IBvbRecycleBoardCardVerify.Verify(verifier, tablePos), 
			IBvbPlayerOperationType_Union.IBvbUseItemCardSkill => IBvbUseItemCardSkillVerify.Verify(verifier, tablePos), 
			IBvbPlayerOperationType_Union.IBvbSelectCard => IBvbSelectCardVerify.Verify(verifier, tablePos), 
			IBvbPlayerOperationType_Union.IBvbUseFieldCardSkill => IBvbUseFieldCardSkillVerify.Verify(verifier, tablePos), 
			IBvbPlayerOperationType_Union.IBvbEndTurn => IBvbEndTurnVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
