using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class TLevelPlayInfoMappingConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TLevelPlayInfoMappingConfig)typeId switch
		{
			TLevelPlayInfoMappingConfig.ILevelPlayInfoMappingNightmareSpawnPoint => ILevelPlayInfoMappingNightmareSpawnPointVerify.Verify(verifier, tablePos), 
			TLevelPlayInfoMappingConfig.ILevelPlayInfoMappingPunishReport => ILevelPlayInfoMappingPunishReportVerify.Verify(verifier, tablePos), 
			TLevelPlayInfoMappingConfig.ILevelPlayInfoMappingSoaringChallenge => ILevelPlayInfoMappingSoaringChallengeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
