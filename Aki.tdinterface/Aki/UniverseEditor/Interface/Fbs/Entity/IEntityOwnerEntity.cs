using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IEntityOwnerEntity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEntityOwnerType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEntityOwnerType.Quest;
			}
			return (EEntityOwnerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LevelId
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

	public int EntityId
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

	public string FromFlowUid
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityOwnerEntity GetRootAsIEntityOwnerEntity(ByteBuffer _bb)
	{
		return GetRootAsIEntityOwnerEntity(_bb, default);
	}

	public static IEntityOwnerEntity GetRootAsIEntityOwnerEntity(ByteBuffer _bb, IEntityOwnerEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityOwnerEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetFromFlowUidBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetFromFlowUidArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IEntityOwnerEntity> CreateIEntityOwnerEntity(FlatBufferBuilder builder, EEntityOwnerType Type = EEntityOwnerType.Quest, int LevelId = 0, int EntityId = 0, StringOffset FromFlowUidOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddFromFlowUid(builder, FromFlowUidOffset);
		AddEntityId(builder, EntityId);
		AddLevelId(builder, LevelId);
		AddType(builder, Type);
		return EndIEntityOwnerEntity(builder);
	}

	public static void StartIEntityOwnerEntity(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EEntityOwnerType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLevelId(FlatBufferBuilder builder, int levelId)
	{
		builder.AddInt(1, levelId, 0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(2, entityId, 0);
	}

	public static void AddFromFlowUid(FlatBufferBuilder builder, StringOffset fromFlowUidOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, fromFlowUidOffset.Value, 0);
	}

	public static Offset<IEntityOwnerEntity> EndIEntityOwnerEntity(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityOwnerEntity>(builder.EndTable());
	}

	public IEntityOwnerEntityT UnPack()
	{
		IEntityOwnerEntityT entityOwnerEntityT = new IEntityOwnerEntityT();
		UnPackTo(entityOwnerEntityT);
		return entityOwnerEntityT;
	}

	public void UnPackTo(IEntityOwnerEntityT _o)
	{
		_o.Type = Type;
		_o.LevelId = LevelId;
		_o.EntityId = EntityId;
		_o.FromFlowUid = FromFlowUid;
	}

	public static Offset<IEntityOwnerEntity> Pack(FlatBufferBuilder builder, IEntityOwnerEntityT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset fromFlowUidOffset = ((_o.FromFlowUid == null) ? default(StringOffset) : builder.CreateString(_o.FromFlowUid));
		return CreateIEntityOwnerEntity(builder, _o.Type, _o.LevelId, _o.EntityId, fromFlowUidOffset);
	}
}
