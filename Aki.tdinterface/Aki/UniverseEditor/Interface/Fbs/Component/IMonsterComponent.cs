using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMonsterComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int FightConfigId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IBossStateViewConfig? BossViewConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IBossStateViewConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int InitGasTagLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SpecialHateAndSenseConfig
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IMonsterPerformConfig? PerformConfig
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IMonsterPerformConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ShareLifeSubMonsterIdsLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int LifeMaxCustomizationId
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IMonsterNpcInteractionEnableConfig? EnableMonsterNpcInteraction
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IMonsterNpcInteractionEnableConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int EnableMonsterCombatInteractionTypeLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int EnableMonsterCombatInteractionLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IMonsterCommunicationGroupConfig? MonsterCommunicationGroup
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return default(IMonsterCommunicationGroupConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ExtraMovementAbilitiesLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMonsterComponent GetRootAsIMonsterComponent(ByteBuffer _bb)
	{
		return GetRootAsIMonsterComponent(_bb, default);
	}

	public static IMonsterComponent GetRootAsIMonsterComponent(ByteBuffer _bb, IMonsterComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string InitGasTag(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int ShareLifeSubMonsterIds(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetShareLifeSubMonsterIdsBytes()
	{
		return __p.__vector_as_span<int>(16, 4);
	}

	public int[] GetShareLifeSubMonsterIdsArray()
	{
		return __p.__vector_as_array<int>(16);
	}

	public TMonsterCombatInteractionConfig EnableMonsterCombatInteractionType(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return TMonsterCombatInteractionConfig.NONE;
		}
		return (TMonsterCombatInteractionConfig)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TMonsterCombatInteractionConfig> GetEnableMonsterCombatInteractionTypeBytes()
	{
		return __p.__vector_as_span<TMonsterCombatInteractionConfig>(22, 1);
	}

	public TMonsterCombatInteractionConfig[] GetEnableMonsterCombatInteractionTypeArray()
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TMonsterCombatInteractionConfig[] array = new TMonsterCombatInteractionConfig[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TMonsterCombatInteractionConfig)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? EnableMonsterCombatInteraction<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public EExtraMovementAbility ExtraMovementAbilities(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return EExtraMovementAbility.Diving;
		}
		return (EExtraMovementAbility)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<EExtraMovementAbility> GetExtraMovementAbilitiesBytes()
	{
		return __p.__vector_as_span<EExtraMovementAbility>(28, 1);
	}

	public EExtraMovementAbility[] GetExtraMovementAbilitiesArray()
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		EExtraMovementAbility[] array = new EExtraMovementAbility[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (EExtraMovementAbility)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public static Offset<IMonsterComponent> CreateIMonsterComponent(FlatBufferBuilder builder, bool Disabled = false, int FightConfigId = 0, Offset<IBossStateViewConfig> BossViewConfigOffset = default(Offset<IBossStateViewConfig>), VectorOffset InitGasTagOffset = default(VectorOffset), int SpecialHateAndSenseConfig = 0, Offset<IMonsterPerformConfig> PerformConfigOffset = default(Offset<IMonsterPerformConfig>), VectorOffset ShareLifeSubMonsterIdsOffset = default(VectorOffset), int LifeMaxCustomizationId = 0, Offset<IMonsterNpcInteractionEnableConfig> EnableMonsterNpcInteractionOffset = default(Offset<IMonsterNpcInteractionEnableConfig>), VectorOffset EnableMonsterCombatInteraction_typeOffset = default(VectorOffset), VectorOffset EnableMonsterCombatInteractionOffset = default(VectorOffset), Offset<IMonsterCommunicationGroupConfig> MonsterCommunicationGroupOffset = default(Offset<IMonsterCommunicationGroupConfig>), VectorOffset ExtraMovementAbilitiesOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(14);
		AddExtraMovementAbilities(builder, ExtraMovementAbilitiesOffset);
		AddMonsterCommunicationGroup(builder, MonsterCommunicationGroupOffset);
		AddEnableMonsterCombatInteraction(builder, EnableMonsterCombatInteractionOffset);
		AddEnableMonsterCombatInteractionType(builder, EnableMonsterCombatInteraction_typeOffset);
		AddEnableMonsterNpcInteraction(builder, EnableMonsterNpcInteractionOffset);
		AddLifeMaxCustomizationId(builder, LifeMaxCustomizationId);
		AddShareLifeSubMonsterIds(builder, ShareLifeSubMonsterIdsOffset);
		AddPerformConfig(builder, PerformConfigOffset);
		AddSpecialHateAndSenseConfig(builder, SpecialHateAndSenseConfig);
		AddInitGasTag(builder, InitGasTagOffset);
		AddBossViewConfig(builder, BossViewConfigOffset);
		AddFightConfigId(builder, FightConfigId);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIMonsterComponent(builder);
	}

	public static void StartIMonsterComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(14);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddFightConfigId(FlatBufferBuilder builder, int fightConfigId)
	{
		builder.AddInt(1, fightConfigId, 0);
	}

	public static void AddBossViewConfig(FlatBufferBuilder builder, Offset<IBossStateViewConfig> bossViewConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, bossViewConfigOffset.Value, 0);
	}

	public static void AddInitGasTag(FlatBufferBuilder builder, VectorOffset initGasTagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, initGasTagOffset.Value, 0);
	}

	public static VectorOffset CreateInitGasTagVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInitGasTagVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitGasTagVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitGasTagVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInitGasTagVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSpecialHateAndSenseConfig(FlatBufferBuilder builder, int specialHateAndSenseConfig)
	{
		builder.AddInt(4, specialHateAndSenseConfig, 0);
	}

	public static void AddPerformConfig(FlatBufferBuilder builder, Offset<IMonsterPerformConfig> performConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, performConfigOffset.Value, 0);
	}

	public static void AddShareLifeSubMonsterIds(FlatBufferBuilder builder, VectorOffset shareLifeSubMonsterIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, shareLifeSubMonsterIdsOffset.Value, 0);
	}

	public static VectorOffset CreateShareLifeSubMonsterIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateShareLifeSubMonsterIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateShareLifeSubMonsterIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateShareLifeSubMonsterIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartShareLifeSubMonsterIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddLifeMaxCustomizationId(FlatBufferBuilder builder, int lifeMaxCustomizationId)
	{
		builder.AddInt(7, lifeMaxCustomizationId, 0);
	}

	public static void AddEnableMonsterNpcInteraction(FlatBufferBuilder builder, Offset<IMonsterNpcInteractionEnableConfig> enableMonsterNpcInteractionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, enableMonsterNpcInteractionOffset.Value, 0);
	}

	public static void AddEnableMonsterCombatInteractionType(FlatBufferBuilder builder, VectorOffset enableMonsterCombatInteractionTypeOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, enableMonsterCombatInteractionTypeOffset.Value, 0);
	}

	public static VectorOffset CreateEnableMonsterCombatInteractionTypeVector(FlatBufferBuilder builder, TMonsterCombatInteractionConfig[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEnableMonsterCombatInteractionTypeVectorBlock(FlatBufferBuilder builder, TMonsterCombatInteractionConfig[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TMonsterCombatInteractionConfig>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEnableMonsterCombatInteractionTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TMonsterCombatInteractionConfig> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TMonsterCombatInteractionConfig>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEnableMonsterCombatInteractionTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TMonsterCombatInteractionConfig>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEnableMonsterCombatInteractionTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddEnableMonsterCombatInteraction(FlatBufferBuilder builder, VectorOffset enableMonsterCombatInteractionOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, enableMonsterCombatInteractionOffset.Value, 0);
	}

	public static VectorOffset CreateEnableMonsterCombatInteractionVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEnableMonsterCombatInteractionVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEnableMonsterCombatInteractionVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEnableMonsterCombatInteractionVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEnableMonsterCombatInteractionVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddMonsterCommunicationGroup(FlatBufferBuilder builder, Offset<IMonsterCommunicationGroupConfig> monsterCommunicationGroupOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, monsterCommunicationGroupOffset.Value, 0);
	}

	public static void AddExtraMovementAbilities(FlatBufferBuilder builder, VectorOffset extraMovementAbilitiesOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(12, extraMovementAbilitiesOffset.Value, 0);
	}

	public static VectorOffset CreateExtraMovementAbilitiesVector(FlatBufferBuilder builder, EExtraMovementAbility[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateExtraMovementAbilitiesVectorBlock(FlatBufferBuilder builder, EExtraMovementAbility[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<EExtraMovementAbility>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExtraMovementAbilitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<EExtraMovementAbility> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<EExtraMovementAbility>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExtraMovementAbilitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<EExtraMovementAbility>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartExtraMovementAbilitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(13, nullMask, (byte)0);
	}

	public static Offset<IMonsterComponent> EndIMonsterComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterComponent>(builder.EndTable());
	}

	public IMonsterComponentT UnPack()
	{
		IMonsterComponentT monsterComponentT = new IMonsterComponentT();
		UnPackTo(monsterComponentT);
		return monsterComponentT;
	}

	public void UnPackTo(IMonsterComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.FightConfigId = FightConfigId;
		_o.BossViewConfig = (BossViewConfig.HasValue ? BossViewConfig.Value.UnPack() : null);
		_o.InitGasTag = new List<string>();
		for (int i = 0; i < InitGasTagLength; i++)
		{
			_o.InitGasTag.Add(InitGasTag(i));
		}
		_o.SpecialHateAndSenseConfig = SpecialHateAndSenseConfig;
		_o.PerformConfig = (PerformConfig.HasValue ? PerformConfig.Value.UnPack() : null);
		_o.ShareLifeSubMonsterIds = new List<int>();
		for (int j = 0; j < ShareLifeSubMonsterIdsLength; j++)
		{
			_o.ShareLifeSubMonsterIds.Add(ShareLifeSubMonsterIds(j));
		}
		_o.LifeMaxCustomizationId = LifeMaxCustomizationId;
		_o.EnableMonsterNpcInteraction = (EnableMonsterNpcInteraction.HasValue ? EnableMonsterNpcInteraction.Value.UnPack() : null);
		_o.EnableMonsterCombatInteraction = new List<TMonsterCombatInteractionConfigUnion>();
		for (int k = 0; k < EnableMonsterCombatInteractionLength; k++)
		{
			TMonsterCombatInteractionConfigUnion tMonsterCombatInteractionConfigUnion = new TMonsterCombatInteractionConfigUnion();
			tMonsterCombatInteractionConfigUnion.Type = EnableMonsterCombatInteractionType(k);
			switch (EnableMonsterCombatInteractionType(k))
			{
			case TMonsterCombatInteractionConfig.IMonsterCombatInteractionFrequencyPaint:
				tMonsterCombatInteractionConfigUnion.Value = (this.EnableMonsterCombatInteraction<IMonsterCombatInteractionFrequencyPaint>(k).HasValue ? this.EnableMonsterCombatInteraction<IMonsterCombatInteractionFrequencyPaint>(k).Value.UnPack() : null);
				break;
			case TMonsterCombatInteractionConfig.IMonsterCombatInteractionWaterBoxStagnation:
				tMonsterCombatInteractionConfigUnion.Value = (this.EnableMonsterCombatInteraction<IMonsterCombatInteractionWaterBoxStagnation>(k).HasValue ? this.EnableMonsterCombatInteraction<IMonsterCombatInteractionWaterBoxStagnation>(k).Value.UnPack() : null);
				break;
			}
			_o.EnableMonsterCombatInteraction.Add(tMonsterCombatInteractionConfigUnion);
		}
		_o.MonsterCommunicationGroup = (MonsterCommunicationGroup.HasValue ? MonsterCommunicationGroup.Value.UnPack() : null);
		_o.ExtraMovementAbilities = new List<EExtraMovementAbility>();
		for (int l = 0; l < ExtraMovementAbilitiesLength; l++)
		{
			_o.ExtraMovementAbilities.Add(ExtraMovementAbilities(l));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IMonsterComponent> Pack(FlatBufferBuilder builder, IMonsterComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IBossStateViewConfig> bossViewConfigOffset = ((_o.BossViewConfig == null) ? default(Offset<IBossStateViewConfig>) : IBossStateViewConfig.Pack(builder, _o.BossViewConfig));
		VectorOffset initGasTagOffset = default;
		if (_o.InitGasTag != null)
		{
			StringOffset[] array = new StringOffset[_o.InitGasTag.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.InitGasTag[i]);
			}
			initGasTagOffset = CreateInitGasTagVector(builder, array);
		}
		Offset<IMonsterPerformConfig> performConfigOffset = ((_o.PerformConfig == null) ? default(Offset<IMonsterPerformConfig>) : IMonsterPerformConfig.Pack(builder, _o.PerformConfig));
		VectorOffset shareLifeSubMonsterIdsOffset = default;
		if (_o.ShareLifeSubMonsterIds != null)
		{
			int[] data = _o.ShareLifeSubMonsterIds.ToArray();
			shareLifeSubMonsterIdsOffset = CreateShareLifeSubMonsterIdsVector(builder, data);
		}
		Offset<IMonsterNpcInteractionEnableConfig> enableMonsterNpcInteractionOffset = ((_o.EnableMonsterNpcInteraction == null) ? default(Offset<IMonsterNpcInteractionEnableConfig>) : IMonsterNpcInteractionEnableConfig.Pack(builder, _o.EnableMonsterNpcInteraction));
		VectorOffset enableMonsterCombatInteraction_typeOffset = default;
		if (_o.EnableMonsterCombatInteraction != null)
		{
			TMonsterCombatInteractionConfig[] array2 = new TMonsterCombatInteractionConfig[_o.EnableMonsterCombatInteraction.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = _o.EnableMonsterCombatInteraction[j].Type;
			}
			enableMonsterCombatInteraction_typeOffset = CreateEnableMonsterCombatInteractionTypeVector(builder, array2);
		}
		VectorOffset enableMonsterCombatInteractionOffset = default;
		if (_o.EnableMonsterCombatInteraction != null)
		{
			int[] array3 = new int[_o.EnableMonsterCombatInteraction.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = TMonsterCombatInteractionConfigUnion.Pack(builder, _o.EnableMonsterCombatInteraction[k]);
			}
			enableMonsterCombatInteractionOffset = CreateEnableMonsterCombatInteractionVector(builder, array3);
		}
		Offset<IMonsterCommunicationGroupConfig> monsterCommunicationGroupOffset = ((_o.MonsterCommunicationGroup == null) ? default(Offset<IMonsterCommunicationGroupConfig>) : IMonsterCommunicationGroupConfig.Pack(builder, _o.MonsterCommunicationGroup));
		VectorOffset extraMovementAbilitiesOffset = default;
		if (_o.ExtraMovementAbilities != null)
		{
			EExtraMovementAbility[] data2 = _o.ExtraMovementAbilities.ToArray();
			extraMovementAbilitiesOffset = CreateExtraMovementAbilitiesVector(builder, data2);
		}
		return CreateIMonsterComponent(builder, _o.Disabled, _o.FightConfigId, bossViewConfigOffset, initGasTagOffset, _o.SpecialHateAndSenseConfig, performConfigOffset, shareLifeSubMonsterIdsOffset, _o.LifeMaxCustomizationId, enableMonsterNpcInteractionOffset, enableMonsterCombatInteraction_typeOffset, enableMonsterCombatInteractionOffset, monsterCommunicationGroupOffset, extraMovementAbilitiesOffset, _o.NullMask);
	}
}
