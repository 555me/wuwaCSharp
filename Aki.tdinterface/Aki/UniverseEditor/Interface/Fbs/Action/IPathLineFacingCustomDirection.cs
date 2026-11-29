using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPathLineFacingCustomDirection : IFlatbufferObject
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

	public float Yaw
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

	public static IPathLineFacingCustomDirection GetRootAsIPathLineFacingCustomDirection(ByteBuffer _bb)
	{
		return GetRootAsIPathLineFacingCustomDirection(_bb, default);
	}

	public static IPathLineFacingCustomDirection GetRootAsIPathLineFacingCustomDirection(ByteBuffer _bb, IPathLineFacingCustomDirection obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPathLineFacingCustomDirection __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPathLineFacingCustomDirection> CreateIPathLineFacingCustomDirection(FlatBufferBuilder builder, EPathLineFacingType Type = EPathLineFacingType.Current, float Yaw = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddYaw(builder, Yaw);
		AddType(builder, Type);
		return EndIPathLineFacingCustomDirection(builder);
	}

	public static void StartIPathLineFacingCustomDirection(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EPathLineFacingType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddYaw(FlatBufferBuilder builder, float yaw)
	{
		builder.AddFloat(1, yaw, 0.0);
	}

	public static Offset<IPathLineFacingCustomDirection> EndIPathLineFacingCustomDirection(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPathLineFacingCustomDirection>(builder.EndTable());
	}

	public IPathLineFacingCustomDirectionT UnPack()
	{
		IPathLineFacingCustomDirectionT pathLineFacingCustomDirectionT = new IPathLineFacingCustomDirectionT();
		UnPackTo(pathLineFacingCustomDirectionT);
		return pathLineFacingCustomDirectionT;
	}

	public void UnPackTo(IPathLineFacingCustomDirectionT _o)
	{
		_o.Type = Type;
		_o.Yaw = Yaw;
	}

	public static Offset<IPathLineFacingCustomDirection> Pack(FlatBufferBuilder builder, IPathLineFacingCustomDirectionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPathLineFacingCustomDirection(builder, _o.Type, _o.Yaw);
	}
}
