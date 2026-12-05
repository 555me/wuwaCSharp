using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICloseMotorcycleTrackMove : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESplineMovePattern Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESplineMovePattern.PathLine;
			}
			return (ESplineMovePattern)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float GravitySwitchAngularVelocity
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

	public static ICloseMotorcycleTrackMove GetRootAsICloseMotorcycleTrackMove(ByteBuffer _bb)
	{
		return GetRootAsICloseMotorcycleTrackMove(_bb, default);
	}

	public static ICloseMotorcycleTrackMove GetRootAsICloseMotorcycleTrackMove(ByteBuffer _bb, ICloseMotorcycleTrackMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICloseMotorcycleTrackMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICloseMotorcycleTrackMove> CreateICloseMotorcycleTrackMove(FlatBufferBuilder builder, ESplineMovePattern Type = ESplineMovePattern.PathLine, float GravitySwitchAngularVelocity = 0f, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddGravitySwitchAngularVelocity(builder, GravitySwitchAngularVelocity);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndICloseMotorcycleTrackMove(builder);
	}

	public static void StartICloseMotorcycleTrackMove(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESplineMovePattern type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddGravitySwitchAngularVelocity(FlatBufferBuilder builder, float gravitySwitchAngularVelocity)
	{
		builder.AddFloat(1, gravitySwitchAngularVelocity, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ICloseMotorcycleTrackMove> EndICloseMotorcycleTrackMove(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICloseMotorcycleTrackMove>(builder.EndTable());
	}

	public ICloseMotorcycleTrackMoveT UnPack()
	{
		ICloseMotorcycleTrackMoveT closeMotorcycleTrackMoveT = new ICloseMotorcycleTrackMoveT();
		UnPackTo(closeMotorcycleTrackMoveT);
		return closeMotorcycleTrackMoveT;
	}

	public void UnPackTo(ICloseMotorcycleTrackMoveT _o)
	{
		_o.Type = Type;
		_o.GravitySwitchAngularVelocity = GravitySwitchAngularVelocity;
		_o.NullMask = NullMask;
	}

	public static Offset<ICloseMotorcycleTrackMove> Pack(FlatBufferBuilder builder, ICloseMotorcycleTrackMoveT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICloseMotorcycleTrackMove(builder, _o.Type, _o.GravitySwitchAngularVelocity, _o.NullMask);
	}
}
