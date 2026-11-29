using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPathLineFacingCurrentDirection : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPathLineFacingType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPathLineFacingType.Current;
			}
			return (EPathLineFacingType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float YawOffset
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

	public static IPathLineFacingCurrentDirection GetRootAsIPathLineFacingCurrentDirection(ByteBuffer _bb)
	{
		return GetRootAsIPathLineFacingCurrentDirection(_bb, default);
	}

	public static IPathLineFacingCurrentDirection GetRootAsIPathLineFacingCurrentDirection(ByteBuffer _bb, IPathLineFacingCurrentDirection obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPathLineFacingCurrentDirection __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPathLineFacingCurrentDirection> CreateIPathLineFacingCurrentDirection(FlatBufferBuilder builder, EPathLineFacingType Type = EPathLineFacingType.Current, float YawOffset = 0f, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddYawOffset(builder, YawOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIPathLineFacingCurrentDirection(builder);
	}

	public static void StartIPathLineFacingCurrentDirection(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EPathLineFacingType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddYawOffset(FlatBufferBuilder builder, float yawOffset)
	{
		builder.AddFloat(1, yawOffset, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IPathLineFacingCurrentDirection> EndIPathLineFacingCurrentDirection(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPathLineFacingCurrentDirection>(builder.EndTable());
	}

	public IPathLineFacingCurrentDirectionT UnPack()
	{
		IPathLineFacingCurrentDirectionT pathLineFacingCurrentDirectionT = new IPathLineFacingCurrentDirectionT();
		UnPackTo(pathLineFacingCurrentDirectionT);
		return pathLineFacingCurrentDirectionT;
	}

	public void UnPackTo(IPathLineFacingCurrentDirectionT _o)
	{
		_o.Type = Type;
		_o.YawOffset = YawOffset;
		_o.NullMask = NullMask;
	}

	public static Offset<IPathLineFacingCurrentDirection> Pack(FlatBufferBuilder builder, IPathLineFacingCurrentDirectionT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPathLineFacingCurrentDirection(builder, _o.Type, _o.YawOffset, _o.NullMask);
	}
}
