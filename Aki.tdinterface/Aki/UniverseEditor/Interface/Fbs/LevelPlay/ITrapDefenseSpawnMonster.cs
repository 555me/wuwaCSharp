using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ITrapDefenseSpawnMonster : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ITrapDefenseSpawnMonsterGroup? MonsterGroup
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ITrapDefenseSpawnMonsterGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITrapDefenseSpawnMonsterConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ITrapDefenseSpawnMonsterConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string SplineEntityId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float DelayTime
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int EndingCountdown
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Desc
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITrapDefenseSpawnMonster GetRootAsITrapDefenseSpawnMonster(ByteBuffer _bb)
	{
		return GetRootAsITrapDefenseSpawnMonster(_bb, default);
	}

	public static ITrapDefenseSpawnMonster GetRootAsITrapDefenseSpawnMonster(ByteBuffer _bb, ITrapDefenseSpawnMonster obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrapDefenseSpawnMonster __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSplineEntityIdBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetSplineEntityIdArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public static Offset<ITrapDefenseSpawnMonster> CreateITrapDefenseSpawnMonster(FlatBufferBuilder builder, int Id = 0, Offset<ITrapDefenseSpawnMonsterGroup> MonsterGroupOffset = default(Offset<ITrapDefenseSpawnMonsterGroup>), Offset<ITrapDefenseSpawnMonsterConditionGroup> ConditionOffset = default(Offset<ITrapDefenseSpawnMonsterConditionGroup>), StringOffset SplineEntityIdOffset = default(StringOffset), float DelayTime = 0f, int EndingCountdown = 0, StringOffset DescOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddDesc(builder, DescOffset);
		AddEndingCountdown(builder, EndingCountdown);
		AddDelayTime(builder, DelayTime);
		AddSplineEntityId(builder, SplineEntityIdOffset);
		AddCondition(builder, ConditionOffset);
		AddMonsterGroup(builder, MonsterGroupOffset);
		AddId(builder, Id);
		return EndITrapDefenseSpawnMonster(builder);
	}

	public static void StartITrapDefenseSpawnMonster(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddMonsterGroup(FlatBufferBuilder builder, Offset<ITrapDefenseSpawnMonsterGroup> monsterGroupOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, monsterGroupOffset.Value, 0);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<ITrapDefenseSpawnMonsterConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, conditionOffset.Value, 0);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, StringOffset splineEntityIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, splineEntityIdOffset.Value, 0);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(4, delayTime, 0.0);
	}

	public static void AddEndingCountdown(FlatBufferBuilder builder, int endingCountdown)
	{
		builder.AddInt(5, endingCountdown, 0);
	}

	public static void AddDesc(FlatBufferBuilder builder, StringOffset descOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, descOffset.Value, 0);
	}

	public static Offset<ITrapDefenseSpawnMonster> EndITrapDefenseSpawnMonster(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrapDefenseSpawnMonster>(builder.EndTable());
	}

	public ITrapDefenseSpawnMonsterT UnPack()
	{
		ITrapDefenseSpawnMonsterT trapDefenseSpawnMonsterT = new ITrapDefenseSpawnMonsterT();
		UnPackTo(trapDefenseSpawnMonsterT);
		return trapDefenseSpawnMonsterT;
	}

	public void UnPackTo(ITrapDefenseSpawnMonsterT _o)
	{
		_o.Id = Id;
		_o.MonsterGroup = (MonsterGroup.HasValue ? MonsterGroup.Value.UnPack() : null);
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.SplineEntityId = SplineEntityId;
		_o.DelayTime = DelayTime;
		_o.EndingCountdown = EndingCountdown;
		_o.Desc = Desc;
	}

	public static Offset<ITrapDefenseSpawnMonster> Pack(FlatBufferBuilder builder, ITrapDefenseSpawnMonsterT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITrapDefenseSpawnMonsterGroup> monsterGroupOffset = ((_o.MonsterGroup == null) ? default(Offset<ITrapDefenseSpawnMonsterGroup>) : ITrapDefenseSpawnMonsterGroup.Pack(builder, _o.MonsterGroup));
		Offset<ITrapDefenseSpawnMonsterConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<ITrapDefenseSpawnMonsterConditionGroup>) : ITrapDefenseSpawnMonsterConditionGroup.Pack(builder, _o.Condition));
		StringOffset splineEntityIdOffset = ((_o.SplineEntityId == null) ? default(StringOffset) : builder.CreateString(_o.SplineEntityId));
		StringOffset descOffset = ((_o.Desc == null) ? default(StringOffset) : builder.CreateString(_o.Desc));
		return CreateITrapDefenseSpawnMonster(builder, _o.Id, monsterGroupOffset, conditionOffset, splineEntityIdOffset, _o.DelayTime, _o.EndingCountdown, descOffset);
	}
}
