using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IAngleRange : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAngleRange GetRootAsIAngleRange(ByteBuffer _bb)
	{
		return GetRootAsIAngleRange(_bb, default);
	}

	public static IAngleRange GetRootAsIAngleRange(ByteBuffer _bb, IAngleRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAngleRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAngleRange> CreateIAngleRange(FlatBufferBuilder builder, float Min = 0f, float Max = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMax(builder, Max);
		AddMin(builder, Min);
		return EndIAngleRange(builder);
	}

	public static void StartIAngleRange(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMin(FlatBufferBuilder builder, float min)
	{
		builder.AddFloat(0, min, 0.0);
	}

	public static void AddMax(FlatBufferBuilder builder, float max)
	{
		builder.AddFloat(1, max, 0.0);
	}

	public static Offset<IAngleRange> EndIAngleRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAngleRange>(builder.EndTable());
	}

	public IAngleRangeT UnPack()
	{
		IAngleRangeT angleRangeT = new IAngleRangeT();
		UnPackTo(angleRangeT);
		return angleRangeT;
	}

	public void UnPackTo(IAngleRangeT _o)
	{
		_o.Min = Min;
		_o.Max = Max;
	}

	public static Offset<IAngleRange> Pack(FlatBufferBuilder builder, IAngleRangeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAngleRange(builder, _o.Min, _o.Max);
	}
}
