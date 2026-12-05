using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckSystemStateType_UnionUnion
{
	public ICheckSystemStateType_Union Type { get; set; }

	public object Value { get; set; }

	public ICheckSystemStateType_UnionUnion()
	{
		Type = ICheckSystemStateType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckSystemStateTypeT AsICheckSystemStateType()
	{
		return As<ICheckSystemStateTypeT>();
	}

	public static ICheckSystemStateType_UnionUnion FromICheckSystemStateType(ICheckSystemStateTypeT _ichecksystemstatetype)
	{
		return new ICheckSystemStateType_UnionUnion
		{
			Type = ICheckSystemStateType_Union.ICheckSystemStateType,
			Value = _ichecksystemstatetype
		};
	}

	public ICheckMoonBuildingStateT AsICheckMoonBuildingState()
	{
		return As<ICheckMoonBuildingStateT>();
	}

	public static ICheckSystemStateType_UnionUnion FromICheckMoonBuildingState(ICheckMoonBuildingStateT _icheckmoonbuildingstate)
	{
		return new ICheckSystemStateType_UnionUnion
		{
			Type = ICheckSystemStateType_Union.ICheckMoonBuildingState,
			Value = _icheckmoonbuildingstate
		};
	}

	public ICheckCollectionShopStateT AsICheckCollectionShopState()
	{
		return As<ICheckCollectionShopStateT>();
	}

	public static ICheckSystemStateType_UnionUnion FromICheckCollectionShopState(ICheckCollectionShopStateT _icheckcollectionshopstate)
	{
		return new ICheckSystemStateType_UnionUnion
		{
			Type = ICheckSystemStateType_Union.ICheckCollectionShopState,
			Value = _icheckcollectionshopstate
		};
	}

	public ICheckTrackMoonPopularityT AsICheckTrackMoonPopularity()
	{
		return As<ICheckTrackMoonPopularityT>();
	}

	public static ICheckSystemStateType_UnionUnion FromICheckTrackMoonPopularity(ICheckTrackMoonPopularityT _ichecktrackmoonpopularity)
	{
		return new ICheckSystemStateType_UnionUnion
		{
			Type = ICheckSystemStateType_Union.ICheckTrackMoonPopularity,
			Value = _ichecktrackmoonpopularity
		};
	}

	public ICheckInfrastructureStageT AsICheckInfrastructureStage()
	{
		return As<ICheckInfrastructureStageT>();
	}

	public static ICheckSystemStateType_UnionUnion FromICheckInfrastructureStage(ICheckInfrastructureStageT _icheckinfrastructurestage)
	{
		return new ICheckSystemStateType_UnionUnion
		{
			Type = ICheckSystemStateType_Union.ICheckInfrastructureStage,
			Value = _icheckinfrastructurestage
		};
	}

	public ICheckRoadBuildStateT AsICheckRoadBuildState()
	{
		return As<ICheckRoadBuildStateT>();
	}

	public static ICheckSystemStateType_UnionUnion FromICheckRoadBuildState(ICheckRoadBuildStateT _icheckroadbuildstate)
	{
		return new ICheckSystemStateType_UnionUnion
		{
			Type = ICheckSystemStateType_Union.ICheckRoadBuildState,
			Value = _icheckroadbuildstate
		};
	}

	public ICheckInfrActivityExpT AsICheckInfrActivityExp()
	{
		return As<ICheckInfrActivityExpT>();
	}

	public static ICheckSystemStateType_UnionUnion FromICheckInfrActivityExp(ICheckInfrActivityExpT _icheckinfractivityexp)
	{
		return new ICheckSystemStateType_UnionUnion
		{
			Type = ICheckSystemStateType_Union.ICheckInfrActivityExp,
			Value = _icheckinfractivityexp
		};
	}

	public ICheckVillageInfrLevelT AsICheckVillageInfrLevel()
	{
		return As<ICheckVillageInfrLevelT>();
	}

	public static ICheckSystemStateType_UnionUnion FromICheckVillageInfrLevel(ICheckVillageInfrLevelT _icheckvillageinfrlevel)
	{
		return new ICheckSystemStateType_UnionUnion
		{
			Type = ICheckSystemStateType_Union.ICheckVillageInfrLevel,
			Value = _icheckvillageinfrlevel
		};
	}

	public ICheckEncircleLevelCompleteT AsICheckEncircleLevelComplete()
	{
		return As<ICheckEncircleLevelCompleteT>();
	}

	public static ICheckSystemStateType_UnionUnion FromICheckEncircleLevelComplete(ICheckEncircleLevelCompleteT _icheckencirclelevelcomplete)
	{
		return new ICheckSystemStateType_UnionUnion
		{
			Type = ICheckSystemStateType_Union.ICheckEncircleLevelComplete,
			Value = _icheckencirclelevelcomplete
		};
	}

	public ICheckSpringFestivalAtmosphereLevelT AsICheckSpringFestivalAtmosphereLevel()
	{
		return As<ICheckSpringFestivalAtmosphereLevelT>();
	}

	public static ICheckSystemStateType_UnionUnion FromICheckSpringFestivalAtmosphereLevel(ICheckSpringFestivalAtmosphereLevelT _icheckspringfestivalatmospherelevel)
	{
		return new ICheckSystemStateType_UnionUnion
		{
			Type = ICheckSystemStateType_Union.ICheckSpringFestivalAtmosphereLevel,
			Value = _icheckspringfestivalatmospherelevel
		};
	}

	public ICheckSpringFestivalGuessJokerFirstCompleteT AsICheckSpringFestivalGuessJokerFirstComplete()
	{
		return As<ICheckSpringFestivalGuessJokerFirstCompleteT>();
	}

	public static ICheckSystemStateType_UnionUnion FromICheckSpringFestivalGuessJokerFirstComplete(ICheckSpringFestivalGuessJokerFirstCompleteT _icheckspringfestivalguessjokerfirstcomplete)
	{
		return new ICheckSystemStateType_UnionUnion
		{
			Type = ICheckSystemStateType_Union.ICheckSpringFestivalGuessJokerFirstComplete,
			Value = _icheckspringfestivalguessjokerfirstcomplete
		};
	}

	public ICheckCoopRoleCoopLevelT AsICheckCoopRoleCoopLevel()
	{
		return As<ICheckCoopRoleCoopLevelT>();
	}

	public static ICheckSystemStateType_UnionUnion FromICheckCoopRoleCoopLevel(ICheckCoopRoleCoopLevelT _icheckcooprolecooplevel)
	{
		return new ICheckSystemStateType_UnionUnion
		{
			Type = ICheckSystemStateType_Union.ICheckCoopRoleCoopLevel,
			Value = _icheckcooprolecooplevel
		};
	}

	public ICheckSunSpiritDeliveryLevelT AsICheckSunSpiritDeliveryLevel()
	{
		return As<ICheckSunSpiritDeliveryLevelT>();
	}

	public static ICheckSystemStateType_UnionUnion FromICheckSunSpiritDeliveryLevel(ICheckSunSpiritDeliveryLevelT _ichecksunspiritdeliverylevel)
	{
		return new ICheckSystemStateType_UnionUnion
		{
			Type = ICheckSystemStateType_Union.ICheckSunSpiritDeliveryLevel,
			Value = _ichecksunspiritdeliverylevel
		};
	}

	public ICheckRhythmSpaceshipReachLevelRankT AsICheckRhythmSpaceshipReachLevelRank()
	{
		return As<ICheckRhythmSpaceshipReachLevelRankT>();
	}

	public static ICheckSystemStateType_UnionUnion FromICheckRhythmSpaceshipReachLevelRank(ICheckRhythmSpaceshipReachLevelRankT _icheckrhythmspaceshipreachlevelrank)
	{
		return new ICheckSystemStateType_UnionUnion
		{
			Type = ICheckSystemStateType_Union.ICheckRhythmSpaceshipReachLevelRank,
			Value = _icheckrhythmspaceshipreachlevelrank
		};
	}

	public ICheckDropCatchGameplayCompleteLevelT AsICheckDropCatchGameplayCompleteLevel()
	{
		return As<ICheckDropCatchGameplayCompleteLevelT>();
	}

	public static ICheckSystemStateType_UnionUnion FromICheckDropCatchGameplayCompleteLevel(ICheckDropCatchGameplayCompleteLevelT _icheckdropcatchgameplaycompletelevel)
	{
		return new ICheckSystemStateType_UnionUnion
		{
			Type = ICheckSystemStateType_Union.ICheckDropCatchGameplayCompleteLevel,
			Value = _icheckdropcatchgameplaycompletelevel
		};
	}

	public ICheckDangoBrawlChallengeCompleteT AsICheckDangoBrawlChallengeComplete()
	{
		return As<ICheckDangoBrawlChallengeCompleteT>();
	}

	public static ICheckSystemStateType_UnionUnion FromICheckDangoBrawlChallengeComplete(ICheckDangoBrawlChallengeCompleteT _icheckdangobrawlchallengecomplete)
	{
		return new ICheckSystemStateType_UnionUnion
		{
			Type = ICheckSystemStateType_Union.ICheckDangoBrawlChallengeComplete,
			Value = _icheckdangobrawlchallengecomplete
		};
	}

	public ICheckHandBookPageCompleteT AsICheckHandBookPageComplete()
	{
		return As<ICheckHandBookPageCompleteT>();
	}

	public static ICheckSystemStateType_UnionUnion FromICheckHandBookPageComplete(ICheckHandBookPageCompleteT _icheckhandbookpagecomplete)
	{
		return new ICheckSystemStateType_UnionUnion
		{
			Type = ICheckSystemStateType_Union.ICheckHandBookPageComplete,
			Value = _icheckhandbookpagecomplete
		};
	}

	public ICheckRogueStateT AsICheckRogueState()
	{
		return As<ICheckRogueStateT>();
	}

	public static ICheckSystemStateType_UnionUnion FromICheckRogueState(ICheckRogueStateT _icheckroguestate)
	{
		return new ICheckSystemStateType_UnionUnion
		{
			Type = ICheckSystemStateType_Union.ICheckRogueState,
			Value = _icheckroguestate
		};
	}

	public ICheckVillageInfrTreeBuildStateT AsICheckVillageInfrTreeBuildState()
	{
		return As<ICheckVillageInfrTreeBuildStateT>();
	}

	public static ICheckSystemStateType_UnionUnion FromICheckVillageInfrTreeBuildState(ICheckVillageInfrTreeBuildStateT _icheckvillageinfrtreebuildstate)
	{
		return new ICheckSystemStateType_UnionUnion
		{
			Type = ICheckSystemStateType_Union.ICheckVillageInfrTreeBuildState,
			Value = _icheckvillageinfrtreebuildstate
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICheckSystemStateType_UnionUnion _o)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICheckSystemStateType_Union.ICheckSystemStateType => ICheckSystemStateType.Pack(builder, _o.AsICheckSystemStateType()).Value, 
			ICheckSystemStateType_Union.ICheckMoonBuildingState => ICheckMoonBuildingState.Pack(builder, _o.AsICheckMoonBuildingState()).Value, 
			ICheckSystemStateType_Union.ICheckCollectionShopState => ICheckCollectionShopState.Pack(builder, _o.AsICheckCollectionShopState()).Value, 
			ICheckSystemStateType_Union.ICheckTrackMoonPopularity => ICheckTrackMoonPopularity.Pack(builder, _o.AsICheckTrackMoonPopularity()).Value, 
			ICheckSystemStateType_Union.ICheckInfrastructureStage => ICheckInfrastructureStage.Pack(builder, _o.AsICheckInfrastructureStage()).Value, 
			ICheckSystemStateType_Union.ICheckRoadBuildState => ICheckRoadBuildState.Pack(builder, _o.AsICheckRoadBuildState()).Value, 
			ICheckSystemStateType_Union.ICheckInfrActivityExp => ICheckInfrActivityExp.Pack(builder, _o.AsICheckInfrActivityExp()).Value, 
			ICheckSystemStateType_Union.ICheckVillageInfrLevel => ICheckVillageInfrLevel.Pack(builder, _o.AsICheckVillageInfrLevel()).Value, 
			ICheckSystemStateType_Union.ICheckEncircleLevelComplete => ICheckEncircleLevelComplete.Pack(builder, _o.AsICheckEncircleLevelComplete()).Value, 
			ICheckSystemStateType_Union.ICheckSpringFestivalAtmosphereLevel => ICheckSpringFestivalAtmosphereLevel.Pack(builder, _o.AsICheckSpringFestivalAtmosphereLevel()).Value, 
			ICheckSystemStateType_Union.ICheckSpringFestivalGuessJokerFirstComplete => ICheckSpringFestivalGuessJokerFirstComplete.Pack(builder, _o.AsICheckSpringFestivalGuessJokerFirstComplete()).Value, 
			ICheckSystemStateType_Union.ICheckCoopRoleCoopLevel => ICheckCoopRoleCoopLevel.Pack(builder, _o.AsICheckCoopRoleCoopLevel()).Value, 
			ICheckSystemStateType_Union.ICheckSunSpiritDeliveryLevel => ICheckSunSpiritDeliveryLevel.Pack(builder, _o.AsICheckSunSpiritDeliveryLevel()).Value, 
			ICheckSystemStateType_Union.ICheckRhythmSpaceshipReachLevelRank => ICheckRhythmSpaceshipReachLevelRank.Pack(builder, _o.AsICheckRhythmSpaceshipReachLevelRank()).Value, 
			ICheckSystemStateType_Union.ICheckDropCatchGameplayCompleteLevel => ICheckDropCatchGameplayCompleteLevel.Pack(builder, _o.AsICheckDropCatchGameplayCompleteLevel()).Value, 
			ICheckSystemStateType_Union.ICheckDangoBrawlChallengeComplete => ICheckDangoBrawlChallengeComplete.Pack(builder, _o.AsICheckDangoBrawlChallengeComplete()).Value, 
			ICheckSystemStateType_Union.ICheckHandBookPageComplete => ICheckHandBookPageComplete.Pack(builder, _o.AsICheckHandBookPageComplete()).Value, 
			ICheckSystemStateType_Union.ICheckRogueState => ICheckRogueState.Pack(builder, _o.AsICheckRogueState()).Value, 
			ICheckSystemStateType_Union.ICheckVillageInfrTreeBuildState => ICheckVillageInfrTreeBuildState.Pack(builder, _o.AsICheckVillageInfrTreeBuildState()).Value, 
			_ => 0, 
		};
	}
}
