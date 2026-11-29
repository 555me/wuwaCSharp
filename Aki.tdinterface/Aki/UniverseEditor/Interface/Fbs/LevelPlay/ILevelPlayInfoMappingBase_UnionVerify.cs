using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class ILevelPlayInfoMappingBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ILevelPlayInfoMappingBase_Union)typeId switch
		{
			ILevelPlayInfoMappingBase_Union.ILevelPlayInfoMappingBase => ILevelPlayInfoMappingBaseVerify.Verify(verifier, tablePos), 
			ILevelPlayInfoMappingBase_Union.ILevelPlayInfoMappingPunishReport => ILevelPlayInfoMappingPunishReportVerify.Verify(verifier, tablePos), 
			ILevelPlayInfoMappingBase_Union.ILevelPlayInfoMappingSoaringChallenge => ILevelPlayInfoMappingSoaringChallengeVerify.Verify(verifier, tablePos), 
			ILevelPlayInfoMappingBase_Union.ILevelPlayInfoMappingNightmareSpawnPoint => ILevelPlayInfoMappingNightmareSpawnPointVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
