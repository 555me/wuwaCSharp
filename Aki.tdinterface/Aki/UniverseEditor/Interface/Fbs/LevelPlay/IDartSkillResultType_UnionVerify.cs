using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class IDartSkillResultType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDartSkillResultType_Union)typeId switch
		{
			IDartSkillResultType_Union.IDartSkillResultType => IDartSkillResultTypeVerify.Verify(verifier, tablePos), 
			IDartSkillResultType_Union.INoBustResult => INoBustResultVerify.Verify(verifier, tablePos), 
			IDartSkillResultType_Union.IHitZoneTimesResult => IHitZoneTimesResultVerify.Verify(verifier, tablePos), 
			IDartSkillResultType_Union.IHitRemainScoreZoneResult => IHitRemainScoreZoneResultVerify.Verify(verifier, tablePos), 
			IDartSkillResultType_Union.IHitNoScoreResult => IHitNoScoreResultVerify.Verify(verifier, tablePos), 
			IDartSkillResultType_Union.ITripleZoneHitResult => ITripleZoneHitResultVerify.Verify(verifier, tablePos), 
			IDartSkillResultType_Union.IHitPlayerLastZoneResult => IHitPlayerLastZoneResultVerify.Verify(verifier, tablePos), 
			IDartSkillResultType_Union.IBlockFinishRouteResult => IBlockFinishRouteResultVerify.Verify(verifier, tablePos), 
			IDartSkillResultType_Union.IHoldBreathResult => IHoldBreathResultVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
