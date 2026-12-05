using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorFxEmoteStop : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EActorFxEmoteType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EActorFxEmoteType.Play;
			}
			return (EActorFxEmoteType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TActorFxEmoteStopSubType StopTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TActorFxEmoteStopSubType.NONE;
			}
			return (TActorFxEmoteStopSubType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float DelayTime
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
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

	public static IActorFxEmoteStop GetRootAsIActorFxEmoteStop(ByteBuffer _bb)
	{
		return GetRootAsIActorFxEmoteStop(_bb, default);
	}

	public static IActorFxEmoteStop GetRootAsIActorFxEmoteStop(ByteBuffer _bb, IActorFxEmoteStop obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorFxEmoteStop __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? StopType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActorFxEmoteStopAll StopTypeAsIActorFxEmoteStopAll()
	{
		return this.StopType<IActorFxEmoteStopAll>().Value;
	}

	public IActorFxEmoteStopSockets StopTypeAsIActorFxEmoteStopSockets()
	{
		return this.StopType<IActorFxEmoteStopSockets>().Value;
	}

	public static Offset<IActorFxEmoteStop> CreateIActorFxEmoteStop(FlatBufferBuilder builder, EActorFxEmoteType Type = EActorFxEmoteType.Play, TActorFxEmoteStopSubType StopType_type = TActorFxEmoteStopSubType.NONE, int StopTypeOffset = 0, float DelayTime = 0f, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddDelayTime(builder, DelayTime);
		AddStopType(builder, StopTypeOffset);
		AddNullMask(builder, NullMask);
		AddStopTypeType(builder, StopType_type);
		AddType(builder, Type);
		return EndIActorFxEmoteStop(builder);
	}

	public static void StartIActorFxEmoteStop(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EActorFxEmoteType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStopTypeType(FlatBufferBuilder builder, TActorFxEmoteStopSubType stopTypeType)
	{
		builder.AddByte(1, (byte)stopTypeType, (byte)0);
	}

	public static void AddStopType(FlatBufferBuilder builder, int stopTypeOffset)
	{
		builder.AddOffset(2, stopTypeOffset, 0);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(3, delayTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IActorFxEmoteStop> EndIActorFxEmoteStop(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorFxEmoteStop>(builder.EndTable());
	}

	public IActorFxEmoteStopT UnPack()
	{
		IActorFxEmoteStopT actorFxEmoteStopT = new IActorFxEmoteStopT();
		UnPackTo(actorFxEmoteStopT);
		return actorFxEmoteStopT;
	}

	public void UnPackTo(IActorFxEmoteStopT _o)
	{
		_o.Type = Type;
		_o.StopType = new TActorFxEmoteStopSubTypeUnion();
		_o.StopType.Type = StopTypeType;
		switch (StopTypeType)
		{
		case TActorFxEmoteStopSubType.IActorFxEmoteStopAll:
			_o.StopType.Value = (this.StopType<IActorFxEmoteStopAll>().HasValue ? this.StopType<IActorFxEmoteStopAll>().Value.UnPack() : null);
			break;
		case TActorFxEmoteStopSubType.IActorFxEmoteStopSockets:
			_o.StopType.Value = (this.StopType<IActorFxEmoteStopSockets>().HasValue ? this.StopType<IActorFxEmoteStopSockets>().Value.UnPack() : null);
			break;
		}
		_o.DelayTime = DelayTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IActorFxEmoteStop> Pack(FlatBufferBuilder builder, IActorFxEmoteStopT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TActorFxEmoteStopSubType stopType_type = ((_o.StopType != null) ? _o.StopType.Type : TActorFxEmoteStopSubType.NONE);
		int stopTypeOffset = ((_o.StopType != null) ? TActorFxEmoteStopSubTypeUnion.Pack(builder, _o.StopType) : 0);
		return CreateIActorFxEmoteStop(builder, _o.Type, stopType_type, stopTypeOffset, _o.DelayTime, _o.NullMask);
	}
}
