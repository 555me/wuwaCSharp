using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICloseTraceSpline : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICloseTraceSpline GetRootAsICloseTraceSpline(ByteBuffer _bb)
	{
		return GetRootAsICloseTraceSpline(_bb, default);
	}

	public static ICloseTraceSpline GetRootAsICloseTraceSpline(ByteBuffer _bb, ICloseTraceSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICloseTraceSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICloseTraceSpline> CreateICloseTraceSpline(FlatBufferBuilder builder, ETraceSplineOptionType Type = ETraceSplineOptionType.Open, int SplineEntityId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSplineEntityId(builder, SplineEntityId);
		AddType(builder, Type);
		return EndICloseTraceSpline(builder);
	}

	public static void StartICloseTraceSpline(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETraceSplineOptionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(1, splineEntityId, 0);
	}

	public static Offset<ICloseTraceSpline> EndICloseTraceSpline(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICloseTraceSpline>(builder.EndTable());
	}

	public ICloseTraceSplineT UnPack()
	{
		ICloseTraceSplineT closeTraceSplineT = new ICloseTraceSplineT();
		UnPackTo(closeTraceSplineT);
		return closeTraceSplineT;
	}

	public void UnPackTo(ICloseTraceSplineT _o)
	{
		_o.Type = Type;
		_o.SplineEntityId = SplineEntityId;
	}

	public static Offset<ICloseTraceSpline> Pack(FlatBufferBuilder builder, ICloseTraceSplineT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICloseTraceSpline(builder, _o.Type, _o.SplineEntityId);
	}
}
