using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class TCheckSystemStateUnion
{
	public TCheckSystemState Type { get; set; }

	public object Value { get; set; }

	public TCheckSystemStateUnion()
	{
		Type = TCheckSystemState.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckCollectionShopStateT AsICheckCollectionShopState()
	{
		return As<ICheckCollectionShopStateT>();
	}

	public static TCheckSystemStateUnion FromICheckCollectionShopState(ICheckCollectionShopStateT _icheckcollectionshopstate)
	{
		return new TCheckSystemStateUnion
		{
			Type = TCheckSystemState.ICheckCollectionShopState,
			Value = _icheckcollectionshopstate
		};
	}

	public ICheckCoopRoleCoopLevelT AsICheckCoopRoleCoopLevel()
	{
		return As<ICheckCoopRoleCoopLevelT>();
	}

	public static TCheckSystemStateUnion FromICheckCoopRoleCoopLevel(ICheckCoopRoleCoopLevelT _icheckcooprolecooplevel)
	{
		return new TCheckSystemStateUnion
		{
			Type = TCheckSystemState.ICheckCoopRoleCoopLevel,
			Value = _icheckcooprolecooplevel
		};
	}

	public ICheckDangoBrawlChallengeCompleteT AsICheckDangoBrawlChallengeComplete()
	{
		return As<ICheckDangoBrawlChallengeCompleteT>();
	}

	public static TCheckSystemStateUnion FromICheckDangoBrawlChallengeComplete(ICheckDangoBrawlChallengeCompleteT _icheckdangobrawlchallengecomplete)
	{
		return new TCheckSystemStateUnion
		{
			Type = TCheckSystemState.ICheckDangoBrawlChallengeComplete,
			Value = _icheckdangobrawlchallengecomplete
		};
	}

	public ICheckDropCatchGameplayCompleteLevelT AsICheckDropCatchGameplayCompleteLevel()
	{
		return As<ICheckDropCatchGameplayCompleteLevelT>();
	}

	public static TCheckSystemStateUnion FromICheckDropCatchGameplayCompleteLevel(ICheckDropCatchGameplayCompleteLevelT _icheckdropcatchgameplaycompletelevel)
	{
		return new TCheckSystemStateUnion
		{
			Type = TCheckSystemState.ICheckDropCatchGameplayCompleteLevel,
			Value = _icheckdropcatchgameplaycompletelevel
		};
	}

	public ICheckEncircleLevelCompleteT AsICheckEncircleLevelComplete()
	{
		return As<ICheckEncircleLevelCompleteT>();
	}

	public static TCheckSystemStateUnion FromICheckEncircleLevelComplete(ICheckEncircleLevelCompleteT _icheckencirclelevelcomplete)
	{
		return new TCheckSystemStateUnion
		{
			Type = TCheckSystemState.ICheckEncircleLevelComplete,
			Value = _icheckencirclelevelcomplete
		};
	}

	public ICheckHandBookPageCompleteT AsICheckHandBookPageComplete()
	{
		return As<ICheckHandBookPageCompleteT>();
	}

	public static TCheckSystemStateUnion FromICheckHandBookPageComplete(ICheckHandBookPageCompleteT _icheckhandbookpagecomplete)
	{
		return new TCheckSystemStateUnion
		{
			Type = TCheckSystemState.ICheckHandBookPageComplete,
			Value = _icheckhandbookpagecomplete
		};
	}

	public ICheckInfrActivityExpT AsICheckInfrActivityExp()
	{
		return As<ICheckInfrActivityExpT>();
	}

	public static TCheckSystemStateUnion FromICheckInfrActivityExp(ICheckInfrActivityExpT _icheckinfractivityexp)
	{
		return new TCheckSystemStateUnion
		{
			Type = TCheckSystemState.ICheckInfrActivityExp,
			Value = _icheckinfractivityexp
		};
	}

	public ICheckInfrastructureStageT AsICheckInfrastructureStage()
	{
		return As<ICheckInfrastructureStageT>();
	}

	public static TCheckSystemStateUnion FromICheckInfrastructureStage(ICheckInfrastructureStageT _icheckinfrastructurestage)
	{
		return new TCheckSystemStateUnion
		{
			Type = TCheckSystemState.ICheckInfrastructureStage,
			Value = _icheckinfrastructurestage
		};
	}

	public ICheckMoonBuildingStateT AsICheckMoonBuildingState()
	{
		return As<ICheckMoonBuildingStateT>();
	}

	public static TCheckSystemStateUnion FromICheckMoonBuildingState(ICheckMoonBuildingStateT _icheckmoonbuildingstate)
	{
		return new TCheckSystemStateUnion
		{
			Type = TCheckSystemState.ICheckMoonBuildingState,
			Value = _icheckmoonbuildingstate
		};
	}

	public ICheckRhythmSpaceshipReachLevelRankT AsICheckRhythmSpaceshipReachLevelRank()
	{
		return As<ICheckRhythmSpaceshipReachLevelRankT>();
	}

	public static TCheckSystemStateUnion FromICheckRhythmSpaceshipReachLevelRank(ICheckRhythmSpaceshipReachLevelRankT _icheckrhythmspaceshipreachlevelrank)
	{
		return new TCheckSystemStateUnion
		{
			Type = TCheckSystemState.ICheckRhythmSpaceshipReachLevelRank,
			Value = _icheckrhythmspaceshipreachlevelrank
		};
	}

	public ICheckRoadBuildStateT AsICheckRoadBuildState()
	{
		return As<ICheckRoadBuildStateT>();
	}

	public static TCheckSystemStateUnion FromICheckRoadBuildState(ICheckRoadBuildStateT _icheckroadbuildstate)
	{
		return new TCheckSystemStateUnion
		{
			Type = TCheckSystemState.ICheckRoadBuildState,
			Value = _icheckroadbuildstate
		};
	}

	public ICheckRogueStateT AsICheckRogueState()
	{
		return As<ICheckRogueStateT>();
	}

	public static TCheckSystemStateUnion FromICheckRogueState(ICheckRogueStateT _icheckroguestate)
	{
		return new TCheckSystemStateUnion
		{
			Type = TCheckSystemState.ICheckRogueState,
			Value = _icheckroguestate
		};
	}

	public ICheckSpringFestivalAtmosphereLevelT AsICheckSpringFestivalAtmosphereLevel()
	{
		return As<ICheckSpringFestivalAtmosphereLevelT>();
	}

	public static TCheckSystemStateUnion FromICheckSpringFestivalAtmosphereLevel(ICheckSpringFestivalAtmosphereLevelT _icheckspringfestivalatmospherelevel)
	{
		return new TCheckSystemStateUnion
		{
			Type = TCheckSystemState.ICheckSpringFestivalAtmosphereLevel,
			Value = _icheckspringfestivalatmospherelevel
		};
	}

	public ICheckSpringFestivalGuessJokerFirstCompleteT AsICheckSpringFestivalGuessJokerFirstComplete()
	{
		return As<ICheckSpringFestivalGuessJokerFirstCompleteT>();
	}

	public static TCheckSystemStateUnion FromICheckSpringFestivalGuessJokerFirstComplete(ICheckSpringFestivalGuessJokerFirstCompleteT _icheckspringfestivalguessjokerfirstcomplete)
	{
		return new TCheckSystemStateUnion
		{
			Type = TCheckSystemState.ICheckSpringFestivalGuessJokerFirstComplete,
			Value = _icheckspringfestivalguessjokerfirstcomplete
		};
	}

	public ICheckSunSpiritDeliveryLevelT AsICheckSunSpiritDeliveryLevel()
	{
		return As<ICheckSunSpiritDeliveryLevelT>();
	}

	public static TCheckSystemStateUnion FromICheckSunSpiritDeliveryLevel(ICheckSunSpiritDeliveryLevelT _ichecksunspiritdeliverylevel)
	{
		return new TCheckSystemStateUnion
		{
			Type = TCheckSystemState.ICheckSunSpiritDeliveryLevel,
			Value = _ichecksunspiritdeliverylevel
		};
	}

	public ICheckTrackMoonPopularityT AsICheckTrackMoonPopularity()
	{
		return As<ICheckTrackMoonPopularityT>();
	}

	public static TCheckSystemStateUnion FromICheckTrackMoonPopularity(ICheckTrackMoonPopularityT _ichecktrackmoonpopularity)
	{
		return new TCheckSystemStateUnion
		{
			Type = TCheckSystemState.ICheckTrackMoonPopularity,
			Value = _ichecktrackmoonpopularity
		};
	}

	public ICheckVillageInfrLevelT AsICheckVillageInfrLevel()
	{
		return As<ICheckVillageInfrLevelT>();
	}

	public static TCheckSystemStateUnion FromICheckVillageInfrLevel(ICheckVillageInfrLevelT _icheckvillageinfrlevel)
	{
		return new TCheckSystemStateUnion
		{
			Type = TCheckSystemState.ICheckVillageInfrLevel,
			Value = _icheckvillageinfrlevel
		};
	}

	public ICheckVillageInfrTreeBuildStateT AsICheckVillageInfrTreeBuildState()
	{
		return As<ICheckVillageInfrTreeBuildStateT>();
	}

	public static TCheckSystemStateUnion FromICheckVillageInfrTreeBuildState(ICheckVillageInfrTreeBuildStateT _icheckvillageinfrtreebuildstate)
	{
		return new TCheckSystemStateUnion
		{
			Type = TCheckSystemState.ICheckVillageInfrTreeBuildState,
			Value = _icheckvillageinfrtreebuildstate
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCheckSystemStateUnion _o)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCheckSystemState.ICheckCollectionShopState => ICheckCollectionShopState.Pack(builder, _o.AsICheckCollectionShopState()).Value, 
			TCheckSystemState.ICheckCoopRoleCoopLevel => ICheckCoopRoleCoopLevel.Pack(builder, _o.AsICheckCoopRoleCoopLevel()).Value, 
			TCheckSystemState.ICheckDangoBrawlChallengeComplete => ICheckDangoBrawlChallengeComplete.Pack(builder, _o.AsICheckDangoBrawlChallengeComplete()).Value, 
			TCheckSystemState.ICheckDropCatchGameplayCompleteLevel => ICheckDropCatchGameplayCompleteLevel.Pack(builder, _o.AsICheckDropCatchGameplayCompleteLevel()).Value, 
			TCheckSystemState.ICheckEncircleLevelComplete => ICheckEncircleLevelComplete.Pack(builder, _o.AsICheckEncircleLevelComplete()).Value, 
			TCheckSystemState.ICheckHandBookPageComplete => ICheckHandBookPageComplete.Pack(builder, _o.AsICheckHandBookPageComplete()).Value, 
			TCheckSystemState.ICheckInfrActivityExp => ICheckInfrActivityExp.Pack(builder, _o.AsICheckInfrActivityExp()).Value, 
			TCheckSystemState.ICheckInfrastructureStage => ICheckInfrastructureStage.Pack(builder, _o.AsICheckInfrastructureStage()).Value, 
			TCheckSystemState.ICheckMoonBuildingState => ICheckMoonBuildingState.Pack(builder, _o.AsICheckMoonBuildingState()).Value, 
			TCheckSystemState.ICheckRhythmSpaceshipReachLevelRank => ICheckRhythmSpaceshipReachLevelRank.Pack(builder, _o.AsICheckRhythmSpaceshipReachLevelRank()).Value, 
			TCheckSystemState.ICheckRoadBuildState => ICheckRoadBuildState.Pack(builder, _o.AsICheckRoadBuildState()).Value, 
			TCheckSystemState.ICheckRogueState => ICheckRogueState.Pack(builder, _o.AsICheckRogueState()).Value, 
			TCheckSystemState.ICheckSpringFestivalAtmosphereLevel => ICheckSpringFestivalAtmosphereLevel.Pack(builder, _o.AsICheckSpringFestivalAtmosphereLevel()).Value, 
			TCheckSystemState.ICheckSpringFestivalGuessJokerFirstComplete => ICheckSpringFestivalGuessJokerFirstComplete.Pack(builder, _o.AsICheckSpringFestivalGuessJokerFirstComplete()).Value, 
			TCheckSystemState.ICheckSunSpiritDeliveryLevel => ICheckSunSpiritDeliveryLevel.Pack(builder, _o.AsICheckSunSpiritDeliveryLevel()).Value, 
			TCheckSystemState.ICheckTrackMoonPopularity => ICheckTrackMoonPopularity.Pack(builder, _o.AsICheckTrackMoonPopularity()).Value, 
			TCheckSystemState.ICheckVillageInfrLevel => ICheckVillageInfrLevel.Pack(builder, _o.AsICheckVillageInfrLevel()).Value, 
			TCheckSystemState.ICheckVillageInfrTreeBuildState => ICheckVillageInfrTreeBuildState.Pack(builder, _o.AsICheckVillageInfrTreeBuildState()).Value, 
			_ => 0, 
		};
	}
}
