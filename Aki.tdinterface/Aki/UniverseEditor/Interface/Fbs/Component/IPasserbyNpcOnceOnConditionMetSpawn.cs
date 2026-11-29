using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcOnceOnConditionMetSpawn : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPasserbyNpcSpawnType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPasserbyNpcSpawnType.FixInterval;
			}
			return (EPasserbyNpcSpawnType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MaxSpawnCount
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

	public int MinDistance
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IPasserbyNpcRandomStandGenerate? SpawnPos
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IPasserbyNpcRandomStandGenerate).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IPasserbyNpcOnceOnConditionMetSpawn GetRootAsIPasserbyNpcOnceOnConditionMetSpawn(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcOnceOnConditionMetSpawn(_bb, default);
	}

	public static IPasserbyNpcOnceOnConditionMetSpawn GetRootAsIPasserbyNpcOnceOnConditionMetSpawn(ByteBuffer _bb, IPasserbyNpcOnceOnConditionMetSpawn obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcOnceOnConditionMetSpawn __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPasserbyNpcOnceOnConditionMetSpawn> CreateIPasserbyNpcOnceOnConditionMetSpawn(FlatBufferBuilder builder, EPasserbyNpcSpawnType Type = EPasserbyNpcSpawnType.FixInterval, int MaxSpawnCount = 0, int MinDistance = 0, Offset<IPasserbyNpcRandomStandGenerate> SpawnPosOffset = default(Offset<IPasserbyNpcRandomStandGenerate>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddSpawnPos(builder, SpawnPosOffset);
		AddMinDistance(builder, MinDistance);
		AddMaxSpawnCount(builder, MaxSpawnCount);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIPasserbyNpcOnceOnConditionMetSpawn(builder);
	}

	public static void StartIPasserbyNpcOnceOnConditionMetSpawn(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EPasserbyNpcSpawnType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMaxSpawnCount(FlatBufferBuilder builder, int maxSpawnCount)
	{
		builder.AddInt(1, maxSpawnCount, 0);
	}

	public static void AddMinDistance(FlatBufferBuilder builder, int minDistance)
	{
		builder.AddInt(2, minDistance, 0);
	}

	public static void AddSpawnPos(FlatBufferBuilder builder, Offset<IPasserbyNpcRandomStandGenerate> spawnPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, spawnPosOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IPasserbyNpcOnceOnConditionMetSpawn> EndIPasserbyNpcOnceOnConditionMetSpawn(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcOnceOnConditionMetSpawn>(builder.EndTable());
	}

	public IPasserbyNpcOnceOnConditionMetSpawnT UnPack()
	{
		IPasserbyNpcOnceOnConditionMetSpawnT passerbyNpcOnceOnConditionMetSpawnT = new IPasserbyNpcOnceOnConditionMetSpawnT();
		UnPackTo(passerbyNpcOnceOnConditionMetSpawnT);
		return passerbyNpcOnceOnConditionMetSpawnT;
	}

	public void UnPackTo(IPasserbyNpcOnceOnConditionMetSpawnT _o)
	{
		_o.Type = Type;
		_o.MaxSpawnCount = MaxSpawnCount;
		_o.MinDistance = MinDistance;
		_o.SpawnPos = (SpawnPos.HasValue ? SpawnPos.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IPasserbyNpcOnceOnConditionMetSpawn> Pack(FlatBufferBuilder builder, IPasserbyNpcOnceOnConditionMetSpawnT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPasserbyNpcRandomStandGenerate> spawnPosOffset = ((_o.SpawnPos == null) ? default(Offset<IPasserbyNpcRandomStandGenerate>) : IPasserbyNpcRandomStandGenerate.Pack(builder, _o.SpawnPos));
		return CreateIPasserbyNpcOnceOnConditionMetSpawn(builder, _o.Type, _o.MaxSpawnCount, _o.MinDistance, spawnPosOffset, _o.NullMask);
	}
}
