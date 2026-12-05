using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IExploreSkillInteractType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IExploreSkillInteractType_Union)typeId switch
		{
			IExploreSkillInteractType_Union.IExploreSkillInteractType => IExploreSkillInteractTypeVerify.Verify(verifier, tablePos), 
			IExploreSkillInteractType_Union.IExploreSkillPullGiant => IExploreSkillPullGiantVerify.Verify(verifier, tablePos), 
			IExploreSkillInteractType_Union.IExploreSkillStatueInteractPoint => IExploreSkillStatueInteractPointVerify.Verify(verifier, tablePos), 
			IExploreSkillInteractType_Union.IExploreSkillPullStatue => IExploreSkillPullStatueVerify.Verify(verifier, tablePos), 
			IExploreSkillInteractType_Union.IExploreSkillRagDollCrushingRock => IExploreSkillRagDollCrushingRockVerify.Verify(verifier, tablePos), 
			IExploreSkillInteractType_Union.IExploreSkillRagDollDestroySolidRock => IExploreSkillRagDollDestroySolidRockVerify.Verify(verifier, tablePos), 
			IExploreSkillInteractType_Union.IExploreSkillLonelyDollPollutant => IExploreSkillLonelyDollPollutantVerify.Verify(verifier, tablePos), 
			IExploreSkillInteractType_Union.IExploreSkillQuantumDiffusion => IExploreSkillQuantumDiffusionVerify.Verify(verifier, tablePos), 
			IExploreSkillInteractType_Union.IExploreSkillCustom => IExploreSkillCustomVerify.Verify(verifier, tablePos), 
			IExploreSkillInteractType_Union.IExploreSkillMechascoutDrag => IExploreSkillMechascoutDragVerify.Verify(verifier, tablePos), 
			IExploreSkillInteractType_Union.IExploreSkillArrowInteractPoint => IExploreSkillArrowInteractPointVerify.Verify(verifier, tablePos), 
			IExploreSkillInteractType_Union.IFollowShooterInteractPoint => IFollowShooterInteractPointVerify.Verify(verifier, tablePos), 
			IExploreSkillInteractType_Union.IFoxJumpInteractPoint => IFoxJumpInteractPointVerify.Verify(verifier, tablePos), 
			IExploreSkillInteractType_Union.IMonsterSummonInteractPoint => IMonsterSummonInteractPointVerify.Verify(verifier, tablePos), 
			IExploreSkillInteractType_Union.IExploreSkillEavesdrop => IExploreSkillEavesdropVerify.Verify(verifier, tablePos), 
			IExploreSkillInteractType_Union.IExploreSkillGraffitiPuzzle => IExploreSkillGraffitiPuzzleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
