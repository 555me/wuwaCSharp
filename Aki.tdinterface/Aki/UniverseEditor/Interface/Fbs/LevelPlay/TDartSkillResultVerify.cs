using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class TDartSkillResultVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TDartSkillResult)typeId switch
		{
			TDartSkillResult.IBlockFinishRouteResult => IBlockFinishRouteResultVerify.Verify(verifier, tablePos), 
			TDartSkillResult.IHitNoScoreResult => IHitNoScoreResultVerify.Verify(verifier, tablePos), 
			TDartSkillResult.IHitPlayerLastZoneResult => IHitPlayerLastZoneResultVerify.Verify(verifier, tablePos), 
			TDartSkillResult.IHitRemainScoreZoneResult => IHitRemainScoreZoneResultVerify.Verify(verifier, tablePos), 
			TDartSkillResult.IHitZoneTimesResult => IHitZoneTimesResultVerify.Verify(verifier, tablePos), 
			TDartSkillResult.IHoldBreathResult => IHoldBreathResultVerify.Verify(verifier, tablePos), 
			TDartSkillResult.INoBustResult => INoBustResultVerify.Verify(verifier, tablePos), 
			TDartSkillResult.ITripleZoneHitResult => ITripleZoneHitResultVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
