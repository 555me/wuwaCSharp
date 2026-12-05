using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientEventUiPlayPiano : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EClientEventUiType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EClientEventUiType.PlayPiano;
			}
			return (EClientEventUiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TClientEventPianoEvent EventTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TClientEventPianoEvent.NONE;
			}
			return (TClientEventPianoEvent)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClientEventUiPlayPiano GetRootAsIClientEventUiPlayPiano(ByteBuffer _bb)
	{
		return GetRootAsIClientEventUiPlayPiano(_bb, default);
	}

	public static IClientEventUiPlayPiano GetRootAsIClientEventUiPlayPiano(ByteBuffer _bb, IClientEventUiPlayPiano obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientEventUiPlayPiano __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EventType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IClientEventPianoSwitchPhase EventTypeAsIClientEventPianoSwitchPhase()
	{
		return this.EventType<IClientEventPianoSwitchPhase>().Value;
	}

	public IClientEventPianoUpdateSubtitle EventTypeAsIClientEventPianoUpdateSubtitle()
	{
		return this.EventType<IClientEventPianoUpdateSubtitle>().Value;
	}

	public static Offset<IClientEventUiPlayPiano> CreateIClientEventUiPlayPiano(FlatBufferBuilder builder, EClientEventUiType Type = EClientEventUiType.PlayPiano, TClientEventPianoEvent EventType_type = TClientEventPianoEvent.NONE, int EventTypeOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEventType(builder, EventTypeOffset);
		AddEventTypeType(builder, EventType_type);
		AddType(builder, Type);
		return EndIClientEventUiPlayPiano(builder);
	}

	public static void StartIClientEventUiPlayPiano(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EClientEventUiType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEventTypeType(FlatBufferBuilder builder, TClientEventPianoEvent eventTypeType)
	{
		builder.AddByte(1, (byte)eventTypeType, (byte)0);
	}

	public static void AddEventType(FlatBufferBuilder builder, int eventTypeOffset)
	{
		builder.AddOffset(2, eventTypeOffset, 0);
	}

	public static Offset<IClientEventUiPlayPiano> EndIClientEventUiPlayPiano(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientEventUiPlayPiano>(builder.EndTable());
	}

	public IClientEventUiPlayPianoT UnPack()
	{
		IClientEventUiPlayPianoT clientEventUiPlayPianoT = new IClientEventUiPlayPianoT();
		UnPackTo(clientEventUiPlayPianoT);
		return clientEventUiPlayPianoT;
	}

	public void UnPackTo(IClientEventUiPlayPianoT _o)
	{
		_o.Type = Type;
		_o.EventType = new TClientEventPianoEventUnion();
		_o.EventType.Type = EventTypeType;
		switch (EventTypeType)
		{
		case TClientEventPianoEvent.IClientEventPianoSwitchPhase:
			_o.EventType.Value = (this.EventType<IClientEventPianoSwitchPhase>().HasValue ? this.EventType<IClientEventPianoSwitchPhase>().Value.UnPack() : null);
			break;
		case TClientEventPianoEvent.IClientEventPianoUpdateSubtitle:
			_o.EventType.Value = (this.EventType<IClientEventPianoUpdateSubtitle>().HasValue ? this.EventType<IClientEventPianoUpdateSubtitle>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IClientEventUiPlayPiano> Pack(FlatBufferBuilder builder, IClientEventUiPlayPianoT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TClientEventPianoEvent eventType_type = ((_o.EventType != null) ? _o.EventType.Type : TClientEventPianoEvent.NONE);
		int eventTypeOffset = ((_o.EventType != null) ? TClientEventPianoEventUnion.Pack(builder, _o.EventType) : 0);
		return CreateIClientEventUiPlayPiano(builder, _o.Type, eventType_type, eventTypeOffset);
	}
}
