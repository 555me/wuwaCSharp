using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcFixIntervalSpawn : IFlatbufferObject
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

	public float Interval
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

	public static IPasserbyNpcFixIntervalSpawn GetRootAsIPasserbyNpcFixIntervalSpawn(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcFixIntervalSpawn(_bb, default);
	}

	public static IPasserbyNpcFixIntervalSpawn GetRootAsIPasserbyNpcFixIntervalSpawn(ByteBuffer _bb, IPasserbyNpcFixIntervalSpawn obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcFixIntervalSpawn __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPasserbyNpcFixIntervalSpawn> CreateIPasserbyNpcFixIntervalSpawn(FlatBufferBuilder builder, EPasserbyNpcSpawnType Type = EPasserbyNpcSpawnType.FixInterval, int MaxSpawnCount = 0, int MinDistance = 0, float Interval = 0f, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddInterval(builder, Interval);
		AddMinDistance(builder, MinDistance);
		AddMaxSpawnCount(builder, MaxSpawnCount);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIPasserbyNpcFixIntervalSpawn(builder);
	}

	public static void StartIPasserbyNpcFixIntervalSpawn(FlatBufferBuilder builder)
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

	public static void AddInterval(FlatBufferBuilder builder, float interval)
	{
		builder.AddFloat(3, interval, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IPasserbyNpcFixIntervalSpawn> EndIPasserbyNpcFixIntervalSpawn(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcFixIntervalSpawn>(builder.EndTable());
	}

	public IPasserbyNpcFixIntervalSpawnT UnPack()
	{
		IPasserbyNpcFixIntervalSpawnT passerbyNpcFixIntervalSpawnT = new IPasserbyNpcFixIntervalSpawnT();
		UnPackTo(passerbyNpcFixIntervalSpawnT);
		return passerbyNpcFixIntervalSpawnT;
	}

	public void UnPackTo(IPasserbyNpcFixIntervalSpawnT _o)
	{
		_o.Type = Type;
		_o.MaxSpawnCount = MaxSpawnCount;
		_o.MinDistance = MinDistance;
		_o.Interval = Interval;
		_o.NullMask = NullMask;
	}

	public static Offset<IPasserbyNpcFixIntervalSpawn> Pack(FlatBufferBuilder builder, IPasserbyNpcFixIntervalSpawnT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPasserbyNpcFixIntervalSpawn(builder, _o.Type, _o.MaxSpawnCount, _o.MinDistance, _o.Interval, _o.NullMask);
	}
}
