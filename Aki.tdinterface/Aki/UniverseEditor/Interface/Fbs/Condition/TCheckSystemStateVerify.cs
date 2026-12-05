using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class TCheckSystemStateVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TCheckSystemState)typeId switch
		{
			TCheckSystemState.ICheckCollectionShopState => ICheckCollectionShopStateVerify.Verify(verifier, tablePos), 
			TCheckSystemState.ICheckCoopRoleCoopLevel => ICheckCoopRoleCoopLevelVerify.Verify(verifier, tablePos), 
			TCheckSystemState.ICheckDangoBrawlChallengeComplete => ICheckDangoBrawlChallengeCompleteVerify.Verify(verifier, tablePos), 
			TCheckSystemState.ICheckDropCatchGameplayCompleteLevel => ICheckDropCatchGameplayCompleteLevelVerify.Verify(verifier, tablePos), 
			TCheckSystemState.ICheckEncircleLevelComplete => ICheckEncircleLevelCompleteVerify.Verify(verifier, tablePos), 
			TCheckSystemState.ICheckHandBookPageComplete => ICheckHandBookPageCompleteVerify.Verify(verifier, tablePos), 
			TCheckSystemState.ICheckInfrActivityExp => ICheckInfrActivityExpVerify.Verify(verifier, tablePos), 
			TCheckSystemState.ICheckInfrastructureStage => ICheckInfrastructureStageVerify.Verify(verifier, tablePos), 
			TCheckSystemState.ICheckMoonBuildingState => ICheckMoonBuildingStateVerify.Verify(verifier, tablePos), 
			TCheckSystemState.ICheckRhythmSpaceshipReachLevelRank => ICheckRhythmSpaceshipReachLevelRankVerify.Verify(verifier, tablePos), 
			TCheckSystemState.ICheckRoadBuildState => ICheckRoadBuildStateVerify.Verify(verifier, tablePos), 
			TCheckSystemState.ICheckRogueState => ICheckRogueStateVerify.Verify(verifier, tablePos), 
			TCheckSystemState.ICheckSpringFestivalAtmosphereLevel => ICheckSpringFestivalAtmosphereLevelVerify.Verify(verifier, tablePos), 
			TCheckSystemState.ICheckSpringFestivalGuessJokerFirstComplete => ICheckSpringFestivalGuessJokerFirstCompleteVerify.Verify(verifier, tablePos), 
			TCheckSystemState.ICheckSunSpiritDeliveryLevel => ICheckSunSpiritDeliveryLevelVerify.Verify(verifier, tablePos), 
			TCheckSystemState.ICheckTrackMoonPopularity => ICheckTrackMoonPopularityVerify.Verify(verifier, tablePos), 
			TCheckSystemState.ICheckVillageInfrLevel => ICheckVillageInfrLevelVerify.Verify(verifier, tablePos), 
			TCheckSystemState.ICheckVillageInfrTreeBuildState => ICheckVillageInfrTreeBuildStateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
