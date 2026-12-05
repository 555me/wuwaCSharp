using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOpenTraceSpline : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETraceSplineOptionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETraceSplineOptionType.Open;
			}
			return (ETraceSplineOptionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SplineEntityId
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

	public float Duration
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IOpenTraceSpline GetRootAsIOpenTraceSpline(ByteBuffer _bb)
	{
		return GetRootAsIOpenTraceSpline(_bb, default);
	}

	public static IOpenTraceSpline GetRootAsIOpenTraceSpline(ByteBuffer _bb, IOpenTraceSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenTraceSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOpenTraceSpline> CreateIOpenTraceSpline(FlatBufferBuilder builder, ETraceSplineOptionType Type = ETraceSplineOptionType.Open, int SplineEntityId = 0, float Duration = 0f)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDuration(builder, Duration);
		AddSplineEntityId(builder, SplineEntityId);
		AddType(builder, Type);
		return EndIOpenTraceSpline(builder);
	}

	public static void StartIOpenTraceSpline(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ETraceSplineOptionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(1, splineEntityId, 0);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(2, duration, 0.0);
	}

	public static Offset<IOpenTraceSpline> EndIOpenTraceSpline(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOpenTraceSpline>(builder.EndTable());
	}

	public IOpenTraceSplineT UnPack()
	{
		IOpenTraceSplineT openTraceSplineT = new IOpenTraceSplineT();
		UnPackTo(openTraceSplineT);
		return openTraceSplineT;
	}

	public void UnPackTo(IOpenTraceSplineT _o)
	{
		_o.Type = Type;
		_o.SplineEntityId = SplineEntityId;
		_o.Duration = Duration;
	}

	public static Offset<IOpenTraceSpline> Pack(FlatBufferBuilder builder, IOpenTraceSplineT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIOpenTraceSpline(builder, _o.Type, _o.SplineEntityId, _o.Duration);
	}
}
