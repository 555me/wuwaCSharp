using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckSystemStateCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TCheckSystemState ConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TCheckSystemState.NONE;
			}
			return (TCheckSystemState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICheckSystemStateCondition GetRootAsICheckSystemStateCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckSystemStateCondition(_bb, default);
	}

	public static ICheckSystemStateCondition GetRootAsICheckSystemStateCondition(ByteBuffer _bb, ICheckSystemStateCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckSystemStateCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Config<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICheckCollectionShopState ConfigAsICheckCollectionShopState()
	{
		return this.Config<ICheckCollectionShopState>().Value;
	}

	public ICheckCoopRoleCoopLevel ConfigAsICheckCoopRoleCoopLevel()
	{
		return this.Config<ICheckCoopRoleCoopLevel>().Value;
	}

	public ICheckDangoBrawlChallengeComplete ConfigAsICheckDangoBrawlChallengeComplete()
	{
		return this.Config<ICheckDangoBrawlChallengeComplete>().Value;
	}

	public ICheckDropCatchGameplayCompleteLevel ConfigAsICheckDropCatchGameplayCompleteLevel()
	{
		return this.Config<ICheckDropCatchGameplayCompleteLevel>().Value;
	}

	public ICheckEncircleLevelComplete ConfigAsICheckEncircleLevelComplete()
	{
		return this.Config<ICheckEncircleLevelComplete>().Value;
	}

	public ICheckHandBookPageComplete ConfigAsICheckHandBookPageComplete()
	{
		return this.Config<ICheckHandBookPageComplete>().Value;
	}

	public ICheckInfrActivityExp ConfigAsICheckInfrActivityExp()
	{
		return this.Config<ICheckInfrActivityExp>().Value;
	}

	public ICheckInfrastructureStage ConfigAsICheckInfrastructureStage()
	{
		return this.Config<ICheckInfrastructureStage>().Value;
	}

	public ICheckMoonBuildingState ConfigAsICheckMoonBuildingState()
	{
		return this.Config<ICheckMoonBuildingState>().Value;
	}

	public ICheckPoolPartyMemoryLevel ConfigAsICheckPoolPartyMemoryLevel()
	{
		return this.Config<ICheckPoolPartyMemoryLevel>().Value;
	}

	public ICheckRhythmSpaceshipReachLevelRank ConfigAsICheckRhythmSpaceshipReachLevelRank()
	{
		return this.Config<ICheckRhythmSpaceshipReachLevelRank>().Value;
	}

	public ICheckRoadBuildState ConfigAsICheckRoadBuildState()
	{
		return this.Config<ICheckRoadBuildState>().Value;
	}

	public ICheckRogueState ConfigAsICheckRogueState()
	{
		return this.Config<ICheckRogueState>().Value;
	}

	public ICheckSpringFestivalAtmosphereLevel ConfigAsICheckSpringFestivalAtmosphereLevel()
	{
		return this.Config<ICheckSpringFestivalAtmosphereLevel>().Value;
	}

	public ICheckSpringFestivalGuessJokerFirstComplete ConfigAsICheckSpringFestivalGuessJokerFirstComplete()
	{
		return this.Config<ICheckSpringFestivalGuessJokerFirstComplete>().Value;
	}

	public ICheckSunSpiritDeliveryLevel ConfigAsICheckSunSpiritDeliveryLevel()
	{
		return this.Config<ICheckSunSpiritDeliveryLevel>().Value;
	}

	public ICheckTrackMoonPopularity ConfigAsICheckTrackMoonPopularity()
	{
		return this.Config<ICheckTrackMoonPopularity>().Value;
	}

	public ICheckVillageInfrLevel ConfigAsICheckVillageInfrLevel()
	{
		return this.Config<ICheckVillageInfrLevel>().Value;
	}

	public ICheckVillageInfrTreeBuildState ConfigAsICheckVillageInfrTreeBuildState()
	{
		return this.Config<ICheckVillageInfrTreeBuildState>().Value;
	}
}
