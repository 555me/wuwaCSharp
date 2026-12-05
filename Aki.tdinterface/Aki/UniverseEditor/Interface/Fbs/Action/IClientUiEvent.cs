using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientUiEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EClientEventTarget Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EClientEventTarget.Self;
			}
			return (EClientEventTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TClientEventUi UiType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TClientEventUi.NONE;
			}
			return (TClientEventUi)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClientUiEvent GetRootAsIClientUiEvent(ByteBuffer _bb)
	{
		return GetRootAsIClientUiEvent(_bb, default);
	}

	public static IClientUiEvent GetRootAsIClientUiEvent(ByteBuffer _bb, IClientUiEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientUiEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Ui<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IClientEventUiFlyingFlower UiAsIClientEventUiFlyingFlower()
	{
		return this.Ui<IClientEventUiFlyingFlower>().Value;
	}

	public IClientEventUiPlayPiano UiAsIClientEventUiPlayPiano()
	{
		return this.Ui<IClientEventUiPlayPiano>().Value;
	}

	public static Offset<IClientUiEvent> CreateIClientUiEvent(FlatBufferBuilder builder, EClientEventTarget Type = EClientEventTarget.Self, TClientEventUi Ui_type = TClientEventUi.NONE, int UiOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddUi(builder, UiOffset);
		AddUiType(builder, Ui_type);
		AddType(builder, Type);
		return EndIClientUiEvent(builder);
	}

	public static void StartIClientUiEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EClientEventTarget type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddUiType(FlatBufferBuilder builder, TClientEventUi uiType)
	{
		builder.AddByte(1, (byte)uiType, (byte)0);
	}

	public static void AddUi(FlatBufferBuilder builder, int uiOffset)
	{
		builder.AddOffset(2, uiOffset, 0);
	}

	public static Offset<IClientUiEvent> EndIClientUiEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientUiEvent>(builder.EndTable());
	}

	public IClientUiEventT UnPack()
	{
		IClientUiEventT clientUiEventT = new IClientUiEventT();
		UnPackTo(clientUiEventT);
		return clientUiEventT;
	}

	public void UnPackTo(IClientUiEventT _o)
	{
		_o.Type = Type;
		_o.Ui = new TClientEventUiUnion();
		_o.Ui.Type = UiType;
		switch (UiType)
		{
		case TClientEventUi.IClientEventUiFlyingFlower:
			_o.Ui.Value = (this.Ui<IClientEventUiFlyingFlower>().HasValue ? this.Ui<IClientEventUiFlyingFlower>().Value.UnPack() : null);
			break;
		case TClientEventUi.IClientEventUiPlayPiano:
			_o.Ui.Value = (this.Ui<IClientEventUiPlayPiano>().HasValue ? this.Ui<IClientEventUiPlayPiano>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IClientUiEvent> Pack(FlatBufferBuilder builder, IClientUiEventT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TClientEventUi ui_type = ((_o.Ui != null) ? _o.Ui.Type : TClientEventUi.NONE);
		int uiOffset = ((_o.Ui != null) ? TClientEventUiUnion.Pack(builder, _o.Ui) : 0);
		return CreateIClientUiEvent(builder, _o.Type, ui_type, uiOffset);
	}
}
