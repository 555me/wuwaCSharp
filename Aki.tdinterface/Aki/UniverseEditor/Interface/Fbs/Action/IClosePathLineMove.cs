using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClosePathLineMove : IFlatbufferObject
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

	public static IClosePathLineMove GetRootAsIClosePathLineMove(ByteBuffer _bb)
	{
		return GetRootAsIClosePathLineMove(_bb, default);
	}

	public static IClosePathLineMove GetRootAsIClosePathLineMove(ByteBuffer _bb, IClosePathLineMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClosePathLineMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClosePathLineMove> CreateIClosePathLineMove(FlatBufferBuilder builder, ESplineMovePattern Type = ESplineMovePattern.PathLine, float GravitySwitchAngularVelocity = 0f, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddGravitySwitchAngularVelocity(builder, GravitySwitchAngularVelocity);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIClosePathLineMove(builder);
	}

	public static void StartIClosePathLineMove(FlatBufferBuilder builder)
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

	public static Offset<IClosePathLineMove> EndIClosePathLineMove(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClosePathLineMove>(builder.EndTable());
	}

	public IClosePathLineMoveT UnPack()
	{
		IClosePathLineMoveT closePathLineMoveT = new IClosePathLineMoveT();
		UnPackTo(closePathLineMoveT);
		return closePathLineMoveT;
	}

	public void UnPackTo(IClosePathLineMoveT _o)
	{
		_o.Type = Type;
		_o.GravitySwitchAngularVelocity = GravitySwitchAngularVelocity;
		_o.NullMask = NullMask;
	}

	public static Offset<IClosePathLineMove> Pack(FlatBufferBuilder builder, IClosePathLineMoveT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIClosePathLineMove(builder, _o.Type, _o.GravitySwitchAngularVelocity, _o.NullMask);
	}
}
