using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct ITeleportToEntity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGmCommand Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGmCommand.SkipToLevelPlayNode;
			}
			return (EGmCommand)__p.bb.Get(num + __p.bb_pos);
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

	public float Rotation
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

	public static ITeleportToEntity GetRootAsITeleportToEntity(ByteBuffer _bb)
	{
		return GetRootAsITeleportToEntity(_bb, default);
	}

	public static ITeleportToEntity GetRootAsITeleportToEntity(ByteBuffer _bb, ITeleportToEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportToEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITeleportToEntity> CreateITeleportToEntity(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, int EntityId = 0, float Rotation = 0f, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddRotation(builder, Rotation);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndITeleportToEntity(builder);
	}

	public static void StartITeleportToEntity(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddRotation(FlatBufferBuilder builder, float rotation)
	{
		builder.AddFloat(2, rotation, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ITeleportToEntity> EndITeleportToEntity(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportToEntity>(builder.EndTable());
	}

	public ITeleportToEntityT UnPack()
	{
		ITeleportToEntityT teleportToEntityT = new ITeleportToEntityT();
		UnPackTo(teleportToEntityT);
		return teleportToEntityT;
	}

	public void UnPackTo(ITeleportToEntityT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.Rotation = Rotation;
		_o.NullMask = NullMask;
	}

	public static Offset<ITeleportToEntity> Pack(FlatBufferBuilder builder, ITeleportToEntityT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITeleportToEntity(builder, _o.Type, _o.EntityId, _o.Rotation, _o.NullMask);
	}
}
