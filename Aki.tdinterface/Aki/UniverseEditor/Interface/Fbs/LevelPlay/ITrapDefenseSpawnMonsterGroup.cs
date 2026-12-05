using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ITrapDefenseSpawnMonsterGroup : IFlatbufferObject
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

	public int RepeatTimes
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

	public float RepeatDelayTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float IntervalTime
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITrapDefenseSpawnMonsterGroup GetRootAsITrapDefenseSpawnMonsterGroup(ByteBuffer _bb)
	{
		return GetRootAsITrapDefenseSpawnMonsterGroup(_bb, default);
	}

	public static ITrapDefenseSpawnMonsterGroup GetRootAsITrapDefenseSpawnMonsterGroup(ByteBuffer _bb, ITrapDefenseSpawnMonsterGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrapDefenseSpawnMonsterGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITrapDefenseSpawnMonsterGroup> CreateITrapDefenseSpawnMonsterGroup(FlatBufferBuilder builder, int Id = 0, int RepeatTimes = 0, float RepeatDelayTime = 0f, float IntervalTime = 0f)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddIntervalTime(builder, IntervalTime);
		AddRepeatDelayTime(builder, RepeatDelayTime);
		AddRepeatTimes(builder, RepeatTimes);
		AddId(builder, Id);
		return EndITrapDefenseSpawnMonsterGroup(builder);
	}

	public static void StartITrapDefenseSpawnMonsterGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddRepeatTimes(FlatBufferBuilder builder, int repeatTimes)
	{
		builder.AddInt(1, repeatTimes, 0);
	}

	public static void AddRepeatDelayTime(FlatBufferBuilder builder, float repeatDelayTime)
	{
		builder.AddFloat(2, repeatDelayTime, 0.0);
	}

	public static void AddIntervalTime(FlatBufferBuilder builder, float intervalTime)
	{
		builder.AddFloat(3, intervalTime, 0.0);
	}

	public static Offset<ITrapDefenseSpawnMonsterGroup> EndITrapDefenseSpawnMonsterGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrapDefenseSpawnMonsterGroup>(builder.EndTable());
	}

	public ITrapDefenseSpawnMonsterGroupT UnPack()
	{
		ITrapDefenseSpawnMonsterGroupT trapDefenseSpawnMonsterGroupT = new ITrapDefenseSpawnMonsterGroupT();
		UnPackTo(trapDefenseSpawnMonsterGroupT);
		return trapDefenseSpawnMonsterGroupT;
	}

	public void UnPackTo(ITrapDefenseSpawnMonsterGroupT _o)
	{
		_o.Id = Id;
		_o.RepeatTimes = RepeatTimes;
		_o.RepeatDelayTime = RepeatDelayTime;
		_o.IntervalTime = IntervalTime;
	}

	public static Offset<ITrapDefenseSpawnMonsterGroup> Pack(FlatBufferBuilder builder, ITrapDefenseSpawnMonsterGroupT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITrapDefenseSpawnMonsterGroup(builder, _o.Id, _o.RepeatTimes, _o.RepeatDelayTime, _o.IntervalTime);
	}
}
