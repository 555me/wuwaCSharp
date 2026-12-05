using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorLookAtPositionData : IFlatbufferObject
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

	public IVectorInfo? Pos
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IActorLookAtPositionData GetRootAsIActorLookAtPositionData(ByteBuffer _bb)
	{
		return GetRootAsIActorLookAtPositionData(_bb, default);
	}

	public static IActorLookAtPositionData GetRootAsIActorLookAtPositionData(ByteBuffer _bb, IActorLookAtPositionData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorLookAtPositionData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IActorLookAtPositionData> CreateIActorLookAtPositionData(FlatBufferBuilder builder, EActorLookAtMode Type = EActorLookAtMode.Talker, bool Lock = false, Offset<IVectorInfo> PosOffset = default(Offset<IVectorInfo>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPos(builder, PosOffset);
		AddNullMask(builder, NullMask);
		AddLock(builder, Lock);
		AddType(builder, Type);
		return EndIActorLookAtPositionData(builder);
	}

	public static void StartIActorLookAtPositionData(FlatBufferBuilder builder)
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

	public static void AddPos(FlatBufferBuilder builder, Offset<IVectorInfo> posOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, posOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IActorLookAtPositionData> EndIActorLookAtPositionData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorLookAtPositionData>(builder.EndTable());
	}

	public IActorLookAtPositionDataT UnPack()
	{
		IActorLookAtPositionDataT actorLookAtPositionDataT = new IActorLookAtPositionDataT();
		UnPackTo(actorLookAtPositionDataT);
		return actorLookAtPositionDataT;
	}

	public void UnPackTo(IActorLookAtPositionDataT _o)
	{
		_o.Type = Type;
		_o.Lock = Lock;
		_o.Pos = (Pos.HasValue ? Pos.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IActorLookAtPositionData> Pack(FlatBufferBuilder builder, IActorLookAtPositionDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> posOffset = ((_o.Pos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Pos));
		return CreateIActorLookAtPositionData(builder, _o.Type, _o.Lock, posOffset, _o.NullMask);
	}
}
