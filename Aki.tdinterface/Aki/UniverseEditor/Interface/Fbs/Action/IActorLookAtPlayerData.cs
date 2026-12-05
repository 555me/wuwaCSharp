using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorLookAtPlayerData : IFlatbufferObject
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

	public static IActorLookAtPlayerData GetRootAsIActorLookAtPlayerData(ByteBuffer _bb)
	{
		return GetRootAsIActorLookAtPlayerData(_bb, default);
	}

	public static IActorLookAtPlayerData GetRootAsIActorLookAtPlayerData(ByteBuffer _bb, IActorLookAtPlayerData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorLookAtPlayerData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IActorLookAtPlayerData> CreateIActorLookAtPlayerData(FlatBufferBuilder builder, EActorLookAtMode Type = EActorLookAtMode.Talker, bool Lock = false, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNullMask(builder, NullMask);
		AddLock(builder, Lock);
		AddType(builder, Type);
		return EndIActorLookAtPlayerData(builder);
	}

	public static void StartIActorLookAtPlayerData(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EActorLookAtMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLock(FlatBufferBuilder builder, bool @lock)
	{
		builder.AddBool(1, @lock, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IActorLookAtPlayerData> EndIActorLookAtPlayerData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorLookAtPlayerData>(builder.EndTable());
	}

	public IActorLookAtPlayerDataT UnPack()
	{
		IActorLookAtPlayerDataT actorLookAtPlayerDataT = new IActorLookAtPlayerDataT();
		UnPackTo(actorLookAtPlayerDataT);
		return actorLookAtPlayerDataT;
	}

	public void UnPackTo(IActorLookAtPlayerDataT _o)
	{
		_o.Type = Type;
		_o.Lock = Lock;
		_o.NullMask = NullMask;
	}

	public static Offset<IActorLookAtPlayerData> Pack(FlatBufferBuilder builder, IActorLookAtPlayerDataT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIActorLookAtPlayerData(builder, _o.Type, _o.Lock, _o.NullMask);
	}
}
