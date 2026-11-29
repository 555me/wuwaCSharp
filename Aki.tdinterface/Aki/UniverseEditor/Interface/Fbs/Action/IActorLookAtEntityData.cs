using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorLookAtEntityData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EActorLookAtMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EActorLookAtMode.Talker;
			}
			return (EActorLookAtMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool Lock
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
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

	public static IActorLookAtEntityData GetRootAsIActorLookAtEntityData(ByteBuffer _bb)
	{
		return GetRootAsIActorLookAtEntityData(_bb, default);
	}

	public static IActorLookAtEntityData GetRootAsIActorLookAtEntityData(ByteBuffer _bb, IActorLookAtEntityData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorLookAtEntityData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IActorLookAtEntityData> CreateIActorLookAtEntityData(FlatBufferBuilder builder, EActorLookAtMode Type = EActorLookAtMode.Talker, bool Lock = false, int EntityId = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddLock(builder, Lock);
		AddType(builder, Type);
		return EndIActorLookAtEntityData(builder);
	}

	public static void StartIActorLookAtEntityData(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EActorLookAtMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLock(FlatBufferBuilder builder, bool @lock)
	{
		builder.AddBool(1, @lock, false);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(2, entityId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IActorLookAtEntityData> EndIActorLookAtEntityData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorLookAtEntityData>(builder.EndTable());
	}

	public IActorLookAtEntityDataT UnPack()
	{
		IActorLookAtEntityDataT actorLookAtEntityDataT = new IActorLookAtEntityDataT();
		UnPackTo(actorLookAtEntityDataT);
		return actorLookAtEntityDataT;
	}

	public void UnPackTo(IActorLookAtEntityDataT _o)
	{
		_o.Type = Type;
		_o.Lock = Lock;
		_o.EntityId = EntityId;
		_o.NullMask = NullMask;
	}

	public static Offset<IActorLookAtEntityData> Pack(FlatBufferBuilder builder, IActorLookAtEntityDataT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIActorLookAtEntityData(builder, _o.Type, _o.Lock, _o.EntityId, _o.NullMask);
	}
}
