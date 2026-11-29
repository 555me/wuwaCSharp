using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOpenGravity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESetTeleControlType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESetTeleControlType.OpenGravity;
			}
			return (ESetTeleControlType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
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

	public int PositionEntityId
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IOpenGravity GetRootAsIOpenGravity(ByteBuffer _bb)
	{
		return GetRootAsIOpenGravity(_bb, default);
	}

	public static IOpenGravity GetRootAsIOpenGravity(ByteBuffer _bb, IOpenGravity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenGravity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IOpenGravity> CreateIOpenGravity(FlatBufferBuilder builder, ESetTeleControlType Type = ESetTeleControlType.OpenGravity, int EntityId = 0, int PositionEntityId = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPositionEntityId(builder, PositionEntityId);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIOpenGravity(builder);
	}

	public static void StartIOpenGravity(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ESetTeleControlType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddPositionEntityId(FlatBufferBuilder builder, int positionEntityId)
	{
		builder.AddInt(2, positionEntityId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IOpenGravity> EndIOpenGravity(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOpenGravity>(builder.EndTable());
	}

	public IOpenGravityT UnPack()
	{
		IOpenGravityT openGravityT = new IOpenGravityT();
		UnPackTo(openGravityT);
		return openGravityT;
	}

	public void UnPackTo(IOpenGravityT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.PositionEntityId = PositionEntityId;
		_o.NullMask = NullMask;
	}

	public static Offset<IOpenGravity> Pack(FlatBufferBuilder builder, IOpenGravityT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIOpenGravity(builder, _o.Type, _o.EntityId, _o.PositionEntityId, _o.NullMask);
	}
}
