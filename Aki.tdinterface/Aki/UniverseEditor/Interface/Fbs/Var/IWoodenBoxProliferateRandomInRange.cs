using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IWoodenBoxProliferateRandomInRange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWoodenBoxProliferateSpawnType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWoodenBoxProliferateSpawnType.RandomInRange;
			}
			return (EWoodenBoxProliferateSpawnType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float RangeRadius
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int Count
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWoodenBoxProliferateRandomInRange GetRootAsIWoodenBoxProliferateRandomInRange(ByteBuffer _bb)
	{
		return GetRootAsIWoodenBoxProliferateRandomInRange(_bb, default);
	}

	public static IWoodenBoxProliferateRandomInRange GetRootAsIWoodenBoxProliferateRandomInRange(ByteBuffer _bb, IWoodenBoxProliferateRandomInRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWoodenBoxProliferateRandomInRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWoodenBoxProliferateRandomInRange> CreateIWoodenBoxProliferateRandomInRange(FlatBufferBuilder builder, EWoodenBoxProliferateSpawnType Type = EWoodenBoxProliferateSpawnType.RandomInRange, float RangeRadius = 0f, int Count = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCount(builder, Count);
		AddRangeRadius(builder, RangeRadius);
		AddType(builder, Type);
		return EndIWoodenBoxProliferateRandomInRange(builder);
	}

	public static void StartIWoodenBoxProliferateRandomInRange(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EWoodenBoxProliferateSpawnType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRangeRadius(FlatBufferBuilder builder, float rangeRadius)
	{
		builder.AddFloat(1, rangeRadius, 0.0);
	}

	public static void AddCount(FlatBufferBuilder builder, int count)
	{
		builder.AddInt(2, count, 0);
	}

	public static Offset<IWoodenBoxProliferateRandomInRange> EndIWoodenBoxProliferateRandomInRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWoodenBoxProliferateRandomInRange>(builder.EndTable());
	}

	public IWoodenBoxProliferateRandomInRangeT UnPack()
	{
		IWoodenBoxProliferateRandomInRangeT woodenBoxProliferateRandomInRangeT = new IWoodenBoxProliferateRandomInRangeT();
		UnPackTo(woodenBoxProliferateRandomInRangeT);
		return woodenBoxProliferateRandomInRangeT;
	}

	public void UnPackTo(IWoodenBoxProliferateRandomInRangeT _o)
	{
		_o.Type = Type;
		_o.RangeRadius = RangeRadius;
		_o.Count = Count;
	}

	public static Offset<IWoodenBoxProliferateRandomInRange> Pack(FlatBufferBuilder builder, IWoodenBoxProliferateRandomInRangeT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWoodenBoxProliferateRandomInRange(builder, _o.Type, _o.RangeRadius, _o.Count);
	}
}
