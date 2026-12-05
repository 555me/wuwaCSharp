using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorLookAtOtherActor : IFlatbufferObject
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

	public int ActorIndex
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

	public static IActorLookAtOtherActor GetRootAsIActorLookAtOtherActor(ByteBuffer _bb)
	{
		return GetRootAsIActorLookAtOtherActor(_bb, default);
	}

	public static IActorLookAtOtherActor GetRootAsIActorLookAtOtherActor(ByteBuffer _bb, IActorLookAtOtherActor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorLookAtOtherActor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IActorLookAtOtherActor> CreateIActorLookAtOtherActor(FlatBufferBuilder builder, EActorLookAtMode Type = EActorLookAtMode.Talker, bool Lock = false, int ActorIndex = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddActorIndex(builder, ActorIndex);
		AddNullMask(builder, NullMask);
		AddLock(builder, Lock);
		AddType(builder, Type);
		return EndIActorLookAtOtherActor(builder);
	}

	public static void StartIActorLookAtOtherActor(FlatBufferBuilder builder)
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

	public static void AddActorIndex(FlatBufferBuilder builder, int actorIndex)
	{
		builder.AddInt(2, actorIndex, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IActorLookAtOtherActor> EndIActorLookAtOtherActor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorLookAtOtherActor>(builder.EndTable());
	}

	public IActorLookAtOtherActorT UnPack()
	{
		IActorLookAtOtherActorT actorLookAtOtherActorT = new IActorLookAtOtherActorT();
		UnPackTo(actorLookAtOtherActorT);
		return actorLookAtOtherActorT;
	}

	public void UnPackTo(IActorLookAtOtherActorT _o)
	{
		_o.Type = Type;
		_o.Lock = Lock;
		_o.ActorIndex = ActorIndex;
		_o.NullMask = NullMask;
	}

	public static Offset<IActorLookAtOtherActor> Pack(FlatBufferBuilder builder, IActorLookAtOtherActorT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIActorLookAtOtherActor(builder, _o.Type, _o.Lock, _o.ActorIndex, _o.NullMask);
	}
}
