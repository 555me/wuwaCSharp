using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDynamicSpawnMonsterGroup : IFlatbufferObject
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

	public int Weight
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDynamicSpawnMonsterGroup GetRootAsIDynamicSpawnMonsterGroup(ByteBuffer _bb)
	{
		return GetRootAsIDynamicSpawnMonsterGroup(_bb, default);
	}

	public static IDynamicSpawnMonsterGroup GetRootAsIDynamicSpawnMonsterGroup(ByteBuffer _bb, IDynamicSpawnMonsterGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicSpawnMonsterGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDynamicSpawnMonsterGroup> CreateIDynamicSpawnMonsterGroup(FlatBufferBuilder builder, int Id = 0, int Weight = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddWeight(builder, Weight);
		AddId(builder, Id);
		return EndIDynamicSpawnMonsterGroup(builder);
	}

	public static void StartIDynamicSpawnMonsterGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddWeight(FlatBufferBuilder builder, int weight)
	{
		builder.AddInt(1, weight, 0);
	}

	public static Offset<IDynamicSpawnMonsterGroup> EndIDynamicSpawnMonsterGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicSpawnMonsterGroup>(builder.EndTable());
	}

	public IDynamicSpawnMonsterGroupT UnPack()
	{
		IDynamicSpawnMonsterGroupT dynamicSpawnMonsterGroupT = new IDynamicSpawnMonsterGroupT();
		UnPackTo(dynamicSpawnMonsterGroupT);
		return dynamicSpawnMonsterGroupT;
	}

	public void UnPackTo(IDynamicSpawnMonsterGroupT _o)
	{
		_o.Id = Id;
		_o.Weight = Weight;
	}

	public static Offset<IDynamicSpawnMonsterGroup> Pack(FlatBufferBuilder builder, IDynamicSpawnMonsterGroupT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDynamicSpawnMonsterGroup(builder, _o.Id, _o.Weight);
	}
}
