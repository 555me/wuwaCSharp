using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class ICheckSystemStateType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICheckSystemStateType_Union)typeId switch
		{
			ICheckSystemStateType_Union.ICheckSystemStateType => ICheckSystemStateTypeVerify.Verify(verifier, tablePos), 
			ICheckSystemStateType_Union.ICheckMoonBuildingState => ICheckMoonBuildingStateVerify.Verify(verifier, tablePos), 
			ICheckSystemStateType_Union.ICheckCollectionShopState => ICheckCollectionShopStateVerify.Verify(verifier, tablePos), 
			ICheckSystemStateType_Union.ICheckTrackMoonPopularity => ICheckTrackMoonPopularityVerify.Verify(verifier, tablePos), 
			ICheckSystemStateType_Union.ICheckInfrastructureStage => ICheckInfrastructureStageVerify.Verify(verifier, tablePos), 
			ICheckSystemStateType_Union.ICheckRoadBuildState => ICheckRoadBuildStateVerify.Verify(verifier, tablePos), 
			ICheckSystemStateType_Union.ICheckInfrActivityExp => ICheckInfrActivityExpVerify.Verify(verifier, tablePos), 
			ICheckSystemStateType_Union.ICheckVillageInfrLevel => ICheckVillageInfrLevelVerify.Verify(verifier, tablePos), 
			ICheckSystemStateType_Union.ICheckEncircleLevelComplete => ICheckEncircleLevelCompleteVerify.Verify(verifier, tablePos), 
			ICheckSystemStateType_Union.ICheckSpringFestivalAtmosphereLevel => ICheckSpringFestivalAtmosphereLevelVerify.Verify(verifier, tablePos), 
			ICheckSystemStateType_Union.ICheckSpringFestivalGuessJokerFirstComplete => ICheckSpringFestivalGuessJokerFirstCompleteVerify.Verify(verifier, tablePos), 
			ICheckSystemStateType_Union.ICheckCoopRoleCoopLevel => ICheckCoopRoleCoopLevelVerify.Verify(verifier, tablePos), 
			ICheckSystemStateType_Union.ICheckSunSpiritDeliveryLevel => ICheckSunSpiritDeliveryLevelVerify.Verify(verifier, tablePos), 
			ICheckSystemStateType_Union.ICheckRhythmSpaceshipReachLevelRank => ICheckRhythmSpaceshipReachLevelRankVerify.Verify(verifier, tablePos), 
			ICheckSystemStateType_Union.ICheckDropCatchGameplayCompleteLevel => ICheckDropCatchGameplayCompleteLevelVerify.Verify(verifier, tablePos), 
			ICheckSystemStateType_Union.ICheckDangoBrawlChallengeComplete => ICheckDangoBrawlChallengeCompleteVerify.Verify(verifier, tablePos), 
			ICheckSystemStateType_Union.ICheckHandBookPageComplete => ICheckHandBookPageCompleteVerify.Verify(verifier, tablePos), 
			ICheckSystemStateType_Union.ICheckRogueState => ICheckRogueStateVerify.Verify(verifier, tablePos), 
			ICheckSystemStateType_Union.ICheckVillageInfrTreeBuildState => ICheckVillageInfrTreeBuildStateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
