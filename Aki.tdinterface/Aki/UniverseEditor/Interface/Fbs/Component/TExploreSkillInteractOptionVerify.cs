using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TExploreSkillInteractOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TExploreSkillInteractOption)typeId switch
		{
			TExploreSkillInteractOption.IExploreSkillArrowInteractPoint => IExploreSkillArrowInteractPointVerify.Verify(verifier, tablePos), 
			TExploreSkillInteractOption.IExploreSkillCustom => IExploreSkillCustomVerify.Verify(verifier, tablePos), 
			TExploreSkillInteractOption.IExploreSkillEavesdrop => IExploreSkillEavesdropVerify.Verify(verifier, tablePos), 
			TExploreSkillInteractOption.IExploreSkillGraffitiPuzzle => IExploreSkillGraffitiPuzzleVerify.Verify(verifier, tablePos), 
			TExploreSkillInteractOption.IExploreSkillLonelyDollPollutant => IExploreSkillLonelyDollPollutantVerify.Verify(verifier, tablePos), 
			TExploreSkillInteractOption.IExploreSkillMechascoutDrag => IExploreSkillMechascoutDragVerify.Verify(verifier, tablePos), 
			TExploreSkillInteractOption.IExploreSkillPullGiant => IExploreSkillPullGiantVerify.Verify(verifier, tablePos), 
			TExploreSkillInteractOption.IExploreSkillPullStatue => IExploreSkillPullStatueVerify.Verify(verifier, tablePos), 
			TExploreSkillInteractOption.IExploreSkillQuantumDiffusion => IExploreSkillQuantumDiffusionVerify.Verify(verifier, tablePos), 
			TExploreSkillInteractOption.IExploreSkillRagDollCrushingRock => IExploreSkillRagDollCrushingRockVerify.Verify(verifier, tablePos), 
			TExploreSkillInteractOption.IExploreSkillRagDollDestroySolidRock => IExploreSkillRagDollDestroySolidRockVerify.Verify(verifier, tablePos), 
			TExploreSkillInteractOption.IExploreSkillStatueInteractPoint => IExploreSkillStatueInteractPointVerify.Verify(verifier, tablePos), 
			TExploreSkillInteractOption.IFollowShooterInteractPoint => IFollowShooterInteractPointVerify.Verify(verifier, tablePos), 
			TExploreSkillInteractOption.IFoxJumpInteractPoint => IFoxJumpInteractPointVerify.Verify(verifier, tablePos), 
			TExploreSkillInteractOption.IMonsterSummonInteractPoint => IMonsterSummonInteractPointVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
