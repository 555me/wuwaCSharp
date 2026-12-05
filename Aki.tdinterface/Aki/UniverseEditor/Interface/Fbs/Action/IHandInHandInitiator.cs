using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHandInHandInitiator : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public THandInHandInitiator InitiatorType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return THandInHandInitiator.NONE;
			}
			return (THandInHandInitiator)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EHandType HandType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EHandType.Left;
			}
			return (EHandType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHandInHandInitiator GetRootAsIHandInHandInitiator(ByteBuffer _bb)
	{
		return GetRootAsIHandInHandInitiator(_bb, default);
	}

	public static IHandInHandInitiator GetRootAsIHandInHandInitiator(ByteBuffer _bb, IHandInHandInitiator obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHandInHandInitiator __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Initiator<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IEntityHandInHandInitiator InitiatorAsIEntityHandInHandInitiator()
	{
		return this.Initiator<IEntityHandInHandInitiator>().Value;
	}

	public IPlayerHandInHandInitiator InitiatorAsIPlayerHandInHandInitiator()
	{
		return this.Initiator<IPlayerHandInHandInitiator>().Value;
	}

	public static Offset<IHandInHandInitiator> CreateIHandInHandInitiator(FlatBufferBuilder builder, THandInHandInitiator Initiator_type = THandInHandInitiator.NONE, int InitiatorOffset = 0, EHandType HandType = EHandType.Left)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddInitiator(builder, InitiatorOffset);
		AddHandType(builder, HandType);
		AddInitiatorType(builder, Initiator_type);
		return EndIHandInHandInitiator(builder);
	}

	public static void StartIHandInHandInitiator(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddInitiatorType(FlatBufferBuilder builder, THandInHandInitiator initiatorType)
	{
		builder.AddByte(0, (byte)initiatorType, (byte)0);
	}

	public static void AddInitiator(FlatBufferBuilder builder, int initiatorOffset)
	{
		builder.AddOffset(1, initiatorOffset, 0);
	}

	public static void AddHandType(FlatBufferBuilder builder, EHandType handType)
	{
		builder.AddByte(2, (byte)handType, (byte)0);
	}

	public static Offset<IHandInHandInitiator> EndIHandInHandInitiator(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHandInHandInitiator>(builder.EndTable());
	}

	public IHandInHandInitiatorT UnPack()
	{
		IHandInHandInitiatorT handInHandInitiatorT = new IHandInHandInitiatorT();
		UnPackTo(handInHandInitiatorT);
		return handInHandInitiatorT;
	}

	public void UnPackTo(IHandInHandInitiatorT _o)
	{
		_o.Initiator = new THandInHandInitiatorUnion();
		_o.Initiator.Type = InitiatorType;
		switch (InitiatorType)
		{
		case THandInHandInitiator.IEntityHandInHandInitiator:
			_o.Initiator.Value = (this.Initiator<IEntityHandInHandInitiator>().HasValue ? this.Initiator<IEntityHandInHandInitiator>().Value.UnPack() : null);
			break;
		case THandInHandInitiator.IPlayerHandInHandInitiator:
			_o.Initiator.Value = (this.Initiator<IPlayerHandInHandInitiator>().HasValue ? this.Initiator<IPlayerHandInHandInitiator>().Value.UnPack() : null);
			break;
		}
		_o.HandType = HandType;
	}

	public static Offset<IHandInHandInitiator> Pack(FlatBufferBuilder builder, IHandInHandInitiatorT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		THandInHandInitiator initiator_type = ((_o.Initiator != null) ? _o.Initiator.Type : THandInHandInitiator.NONE);
		int initiatorOffset = ((_o.Initiator != null) ? THandInHandInitiatorUnion.Pack(builder, _o.Initiator) : 0);
		return CreateIHandInHandInitiator(builder, initiator_type, initiatorOffset, _o.HandType);
	}
}
