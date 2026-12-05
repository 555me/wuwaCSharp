using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class TBvbCardFilterVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TBvbCardFilter)typeId switch
		{
			TBvbCardFilter.IBvbCardFilterCheckHasBattleFactor => IBvbCardFilterCheckHasBattleFactorVerify.Verify(verifier, tablePos), 
			TBvbCardFilter.IBvbCardFilterCheckHasOptimalFactor => IBvbCardFilterCheckHasOptimalFactorVerify.Verify(verifier, tablePos), 
			TBvbCardFilter.IBvbCardFilterCheckIsCapableToEvolve => IBvbCardFilterCheckIsCapableToEvolveVerify.Verify(verifier, tablePos), 
			TBvbCardFilter.IBvbCardFilterCheckIsCore => IBvbCardFilterCheckIsCoreVerify.Verify(verifier, tablePos), 
			TBvbCardFilter.IBvbCardFilterCompareActiveSkillTag => IBvbCardFilterCompareActiveSkillTagVerify.Verify(verifier, tablePos), 
			TBvbCardFilter.IBvbCardFilterCompareCardType => IBvbCardFilterCompareCardTypeVerify.Verify(verifier, tablePos), 
			TBvbCardFilter.IBvbCardFilterCompareCost => IBvbCardFilterCompareCostVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
