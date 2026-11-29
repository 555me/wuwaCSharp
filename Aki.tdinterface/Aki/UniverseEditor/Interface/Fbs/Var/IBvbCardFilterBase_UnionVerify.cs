using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class IBvbCardFilterBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IBvbCardFilterBase_Union)typeId switch
		{
			IBvbCardFilterBase_Union.IBvbCardFilterBase => IBvbCardFilterBaseVerify.Verify(verifier, tablePos), 
			IBvbCardFilterBase_Union.IBvbCardFilterCompareCost => IBvbCardFilterCompareCostVerify.Verify(verifier, tablePos), 
			IBvbCardFilterBase_Union.IBvbCardFilterCompareCardType => IBvbCardFilterCompareCardTypeVerify.Verify(verifier, tablePos), 
			IBvbCardFilterBase_Union.IBvbCardFilterCheckIsCore => IBvbCardFilterCheckIsCoreVerify.Verify(verifier, tablePos), 
			IBvbCardFilterBase_Union.IBvbCardFilterCompareActiveSkillTag => IBvbCardFilterCompareActiveSkillTagVerify.Verify(verifier, tablePos), 
			IBvbCardFilterBase_Union.IBvbCardFilterCheckHasBattleFactor => IBvbCardFilterCheckHasBattleFactorVerify.Verify(verifier, tablePos), 
			IBvbCardFilterBase_Union.IBvbCardFilterCheckHasOptimalFactor => IBvbCardFilterCheckHasOptimalFactorVerify.Verify(verifier, tablePos), 
			IBvbCardFilterBase_Union.IBvbCardFilterCheckIsCapableToEvolve => IBvbCardFilterCheckIsCapableToEvolveVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
