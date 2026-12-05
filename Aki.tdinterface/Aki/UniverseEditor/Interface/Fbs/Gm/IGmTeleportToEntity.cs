using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct IGmTeleportToEntity : IFlatbufferObject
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

	public int PreIncId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGmTeleportToEntity GetRootAsIGmTeleportToEntity(ByteBuffer _bb)
	{
		return GetRootAsIGmTeleportToEntity(_bb, default);
	}

	public static IGmTeleportToEntity GetRootAsIGmTeleportToEntity(ByteBuffer _bb, IGmTeleportToEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGmTeleportToEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGmTeleportToEntity> CreateIGmTeleportToEntity(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, int EntityId = 0, int PreIncId = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPreIncId(builder, PreIncId);
		AddEntityId(builder, EntityId);
		AddType(builder, Type);
		return EndIGmTeleportToEntity(builder);
	}

	public static void StartIGmTeleportToEntity(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddPreIncId(FlatBufferBuilder builder, int preIncId)
	{
		builder.AddInt(2, preIncId, 0);
	}

	public static Offset<IGmTeleportToEntity> EndIGmTeleportToEntity(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGmTeleportToEntity>(builder.EndTable());
	}

	public IGmTeleportToEntityT UnPack()
	{
		IGmTeleportToEntityT gmTeleportToEntityT = new IGmTeleportToEntityT();
		UnPackTo(gmTeleportToEntityT);
		return gmTeleportToEntityT;
	}

	public void UnPackTo(IGmTeleportToEntityT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.PreIncId = PreIncId;
	}

	public static Offset<IGmTeleportToEntity> Pack(FlatBufferBuilder builder, IGmTeleportToEntityT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGmTeleportToEntity(builder, _o.Type, _o.EntityId, _o.PreIncId);
	}
}
