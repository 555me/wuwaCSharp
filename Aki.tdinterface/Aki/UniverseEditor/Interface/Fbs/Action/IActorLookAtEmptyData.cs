using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorLookAtEmptyData : IFlatbufferObject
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

	public static IActorLookAtEmptyData GetRootAsIActorLookAtEmptyData(ByteBuffer _bb)
	{
		return GetRootAsIActorLookAtEmptyData(_bb, default);
	}

	public static IActorLookAtEmptyData GetRootAsIActorLookAtEmptyData(ByteBuffer _bb, IActorLookAtEmptyData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorLookAtEmptyData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IActorLookAtEmptyData> CreateIActorLookAtEmptyData(FlatBufferBuilder builder, EActorLookAtMode Type = EActorLookAtMode.Talker, bool Lock = false, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNullMask(builder, NullMask);
		AddLock(builder, Lock);
		AddType(builder, Type);
		return EndIActorLookAtEmptyData(builder);
	}

	public static void StartIActorLookAtEmptyData(FlatBufferBuilder builder)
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

	public static Offset<IActorLookAtEmptyData> EndIActorLookAtEmptyData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorLookAtEmptyData>(builder.EndTable());
	}

	public IActorLookAtEmptyDataT UnPack()
	{
		IActorLookAtEmptyDataT actorLookAtEmptyDataT = new IActorLookAtEmptyDataT();
		UnPackTo(actorLookAtEmptyDataT);
		return actorLookAtEmptyDataT;
	}

	public void UnPackTo(IActorLookAtEmptyDataT _o)
	{
		_o.Type = Type;
		_o.Lock = Lock;
		_o.NullMask = NullMask;
	}

	public static Offset<IActorLookAtEmptyData> Pack(FlatBufferBuilder builder, IActorLookAtEmptyDataT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIActorLookAtEmptyData(builder, _o.Type, _o.Lock, _o.NullMask);
	}
}
