using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IDistanceRange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Min
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Max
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IDistanceRange GetRootAsIDistanceRange(ByteBuffer _bb)
	{
		return GetRootAsIDistanceRange(_bb, default);
	}

	public static IDistanceRange GetRootAsIDistanceRange(ByteBuffer _bb, IDistanceRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDistanceRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDistanceRange> CreateIDistanceRange(FlatBufferBuilder builder, float Min = 0f, float Max = 0f, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMax(builder, Max);
		AddMin(builder, Min);
		AddNullMask(builder, NullMask);
		return EndIDistanceRange(builder);
	}

	public static void StartIDistanceRange(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddMin(FlatBufferBuilder builder, float min)
	{
		builder.AddFloat(0, min, 0.0);
	}

	public static void AddMax(FlatBufferBuilder builder, float max)
	{
		builder.AddFloat(1, max, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IDistanceRange> EndIDistanceRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDistanceRange>(builder.EndTable());
	}

	public IDistanceRangeT UnPack()
	{
		IDistanceRangeT distanceRangeT = new IDistanceRangeT();
		UnPackTo(distanceRangeT);
		return distanceRangeT;
	}

	public void UnPackTo(IDistanceRangeT _o)
	{
		_o.Min = Min;
		_o.Max = Max;
		_o.NullMask = NullMask;
	}

	public static Offset<IDistanceRange> Pack(FlatBufferBuilder builder, IDistanceRangeT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDistanceRange(builder, _o.Min, _o.Max, _o.NullMask);
	}
}
