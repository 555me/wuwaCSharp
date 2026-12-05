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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<ICheckSystemStateCondition> CreateICheckSystemStateCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, TCheckSystemState Config_type = TCheckSystemState.NONE, int ConfigOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddConfig(builder, ConfigOffset);
		AddConfigType(builder, Config_type);
		AddType(builder, Type);
		return EndICheckSystemStateCondition(builder);
	}

	public static void StartICheckSystemStateCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddConfigType(FlatBufferBuilder builder, TCheckSystemState configType)
	{
		builder.AddByte(1, (byte)configType, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, int configOffset)
	{
		builder.AddOffset(2, configOffset, 0);
	}

	public static Offset<ICheckSystemStateCondition> EndICheckSystemStateCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckSystemStateCondition>(builder.EndTable());
	}

	public ICheckSystemStateConditionT UnPack()
	{
		ICheckSystemStateConditionT checkSystemStateConditionT = new ICheckSystemStateConditionT();
		UnPackTo(checkSystemStateConditionT);
		return checkSystemStateConditionT;
	}

	public void UnPackTo(ICheckSystemStateConditionT _o)
	{
		_o.Type = Type;
		_o.Config = new TCheckSystemStateUnion();
		_o.Config.Type = ConfigType;
		switch (ConfigType)
		{
		case TCheckSystemState.ICheckCollectionShopState:
			_o.Config.Value = (this.Config<ICheckCollectionShopState>().HasValue ? this.Config<ICheckCollectionShopState>().Value.UnPack() : null);
			break;
		case TCheckSystemState.ICheckCoopRoleCoopLevel:
			_o.Config.Value = (this.Config<ICheckCoopRoleCoopLevel>().HasValue ? this.Config<ICheckCoopRoleCoopLevel>().Value.UnPack() : null);
			break;
		case TCheckSystemState.ICheckDangoBrawlChallengeComplete:
			_o.Config.Value = (this.Config<ICheckDangoBrawlChallengeComplete>().HasValue ? this.Config<ICheckDangoBrawlChallengeComplete>().Value.UnPack() : null);
			break;
		case TCheckSystemState.ICheckDropCatchGameplayCompleteLevel:
			_o.Config.Value = (this.Config<ICheckDropCatchGameplayCompleteLevel>().HasValue ? this.Config<ICheckDropCatchGameplayCompleteLevel>().Value.UnPack() : null);
			break;
		case TCheckSystemState.ICheckEncircleLevelComplete:
			_o.Config.Value = (this.Config<ICheckEncircleLevelComplete>().HasValue ? this.Config<ICheckEncircleLevelComplete>().Value.UnPack() : null);
			break;
		case TCheckSystemState.ICheckHandBookPageComplete:
			_o.Config.Value = (this.Config<ICheckHandBookPageComplete>().HasValue ? this.Config<ICheckHandBookPageComplete>().Value.UnPack() : null);
			break;
		case TCheckSystemState.ICheckInfrActivityExp:
			_o.Config.Value = (this.Config<ICheckInfrActivityExp>().HasValue ? this.Config<ICheckInfrActivityExp>().Value.UnPack() : null);
			break;
		case TCheckSystemState.ICheckInfrastructureStage:
			_o.Config.Value = (this.Config<ICheckInfrastructureStage>().HasValue ? this.Config<ICheckInfrastructureStage>().Value.UnPack() : null);
			break;
		case TCheckSystemState.ICheckMoonBuildingState:
			_o.Config.Value = (this.Config<ICheckMoonBuildingState>().HasValue ? this.Config<ICheckMoonBuildingState>().Value.UnPack() : null);
			break;
		case TCheckSystemState.ICheckRhythmSpaceshipReachLevelRank:
			_o.Config.Value = (this.Config<ICheckRhythmSpaceshipReachLevelRank>().HasValue ? this.Config<ICheckRhythmSpaceshipReachLevelRank>().Value.UnPack() : null);
			break;
		case TCheckSystemState.ICheckRoadBuildState:
			_o.Config.Value = (this.Config<ICheckRoadBuildState>().HasValue ? this.Config<ICheckRoadBuildState>().Value.UnPack() : null);
			break;
		case TCheckSystemState.ICheckRogueState:
			_o.Config.Value = (this.Config<ICheckRogueState>().HasValue ? this.Config<ICheckRogueState>().Value.UnPack() : null);
			break;
		case TCheckSystemState.ICheckSpringFestivalAtmosphereLevel:
			_o.Config.Value = (this.Config<ICheckSpringFestivalAtmosphereLevel>().HasValue ? this.Config<ICheckSpringFestivalAtmosphereLevel>().Value.UnPack() : null);
			break;
		case TCheckSystemState.ICheckSpringFestivalGuessJokerFirstComplete:
			_o.Config.Value = (this.Config<ICheckSpringFestivalGuessJokerFirstComplete>().HasValue ? this.Config<ICheckSpringFestivalGuessJokerFirstComplete>().Value.UnPack() : null);
			break;
		case TCheckSystemState.ICheckSunSpiritDeliveryLevel:
			_o.Config.Value = (this.Config<ICheckSunSpiritDeliveryLevel>().HasValue ? this.Config<ICheckSunSpiritDeliveryLevel>().Value.UnPack() : null);
			break;
		case TCheckSystemState.ICheckTrackMoonPopularity:
			_o.Config.Value = (this.Config<ICheckTrackMoonPopularity>().HasValue ? this.Config<ICheckTrackMoonPopularity>().Value.UnPack() : null);
			break;
		case TCheckSystemState.ICheckVillageInfrLevel:
			_o.Config.Value = (this.Config<ICheckVillageInfrLevel>().HasValue ? this.Config<ICheckVillageInfrLevel>().Value.UnPack() : null);
			break;
		case TCheckSystemState.ICheckVillageInfrTreeBuildState:
			_o.Config.Value = (this.Config<ICheckVillageInfrTreeBuildState>().HasValue ? this.Config<ICheckVillageInfrTreeBuildState>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ICheckSystemStateCondition> Pack(FlatBufferBuilder builder, ICheckSystemStateConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TCheckSystemState config_type = ((_o.Config != null) ? _o.Config.Type : TCheckSystemState.NONE);
		int configOffset = ((_o.Config != null) ? TCheckSystemStateUnion.Pack(builder, _o.Config) : 0);
		return CreateICheckSystemStateCondition(builder, _o.Type, config_type, configOffset);
	}
}
