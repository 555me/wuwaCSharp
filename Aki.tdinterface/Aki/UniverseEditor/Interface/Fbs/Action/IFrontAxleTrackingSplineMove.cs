using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFrontAxleTrackingSplineMove : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENewSplineMoveType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENewSplineMoveType.FrontAxleTracking;
			}
			return (ENewSplineMoveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float EntityAxisLength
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

	public static IFrontAxleTrackingSplineMove GetRootAsIFrontAxleTrackingSplineMove(ByteBuffer _bb)
	{
		return GetRootAsIFrontAxleTrackingSplineMove(_bb, default);
	}

	public static IFrontAxleTrackingSplineMove GetRootAsIFrontAxleTrackingSplineMove(ByteBuffer _bb, IFrontAxleTrackingSplineMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFrontAxleTrackingSplineMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFrontAxleTrackingSplineMove> CreateIFrontAxleTrackingSplineMove(FlatBufferBuilder builder, ENewSplineMoveType Type = ENewSplineMoveType.FrontAxleTracking, float EntityAxisLength = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEntityAxisLength(builder, EntityAxisLength);
		AddType(builder, Type);
		return EndIFrontAxleTrackingSplineMove(builder);
	}

	public static void StartIFrontAxleTrackingSplineMove(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ENewSplineMoveType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityAxisLength(FlatBufferBuilder builder, float entityAxisLength)
	{
		builder.AddFloat(1, entityAxisLength, 0.0);
	}

	public static Offset<IFrontAxleTrackingSplineMove> EndIFrontAxleTrackingSplineMove(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFrontAxleTrackingSplineMove>(builder.EndTable());
	}

	public IFrontAxleTrackingSplineMoveT UnPack()
	{
		IFrontAxleTrackingSplineMoveT frontAxleTrackingSplineMoveT = new IFrontAxleTrackingSplineMoveT();
		UnPackTo(frontAxleTrackingSplineMoveT);
		return frontAxleTrackingSplineMoveT;
	}

	public void UnPackTo(IFrontAxleTrackingSplineMoveT _o)
	{
		_o.Type = Type;
		_o.EntityAxisLength = EntityAxisLength;
	}

	public static Offset<IFrontAxleTrackingSplineMove> Pack(FlatBufferBuilder builder, IFrontAxleTrackingSplineMoveT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFrontAxleTrackingSplineMove(builder, _o.Type, _o.EntityAxisLength);
	}
}
