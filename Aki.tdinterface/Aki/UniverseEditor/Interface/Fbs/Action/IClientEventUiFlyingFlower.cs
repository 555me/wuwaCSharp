using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientEventUiFlyingFlower : IFlatbufferObject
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

	public IClientEventFlyingFlowerUpdateSubtitle? EventType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IClientEventFlyingFlowerUpdateSubtitle).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClientEventUiFlyingFlower GetRootAsIClientEventUiFlyingFlower(ByteBuffer _bb)
	{
		return GetRootAsIClientEventUiFlyingFlower(_bb, default);
	}

	public static IClientEventUiFlyingFlower GetRootAsIClientEventUiFlyingFlower(ByteBuffer _bb, IClientEventUiFlyingFlower obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientEventUiFlyingFlower __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClientEventUiFlyingFlower> CreateIClientEventUiFlyingFlower(FlatBufferBuilder builder, EClientEventUiType Type = EClientEventUiType.PlayPiano, Offset<IClientEventFlyingFlowerUpdateSubtitle> EventTypeOffset = default(Offset<IClientEventFlyingFlowerUpdateSubtitle>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEventType(builder, EventTypeOffset);
		AddType(builder, Type);
		return EndIClientEventUiFlyingFlower(builder);
	}

	public static void StartIClientEventUiFlyingFlower(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EClientEventUiType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEventType(FlatBufferBuilder builder, Offset<IClientEventFlyingFlowerUpdateSubtitle> eventTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, eventTypeOffset.Value, 0);
	}

	public static Offset<IClientEventUiFlyingFlower> EndIClientEventUiFlyingFlower(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientEventUiFlyingFlower>(builder.EndTable());
	}

	public IClientEventUiFlyingFlowerT UnPack()
	{
		IClientEventUiFlyingFlowerT clientEventUiFlyingFlowerT = new IClientEventUiFlyingFlowerT();
		UnPackTo(clientEventUiFlyingFlowerT);
		return clientEventUiFlyingFlowerT;
	}

	public void UnPackTo(IClientEventUiFlyingFlowerT _o)
	{
		_o.Type = Type;
		_o.EventType = (EventType.HasValue ? EventType.Value.UnPack() : null);
	}

	public static Offset<IClientEventUiFlyingFlower> Pack(FlatBufferBuilder builder, IClientEventUiFlyingFlowerT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IClientEventFlyingFlowerUpdateSubtitle> eventTypeOffset = ((_o.EventType == null) ? default(Offset<IClientEventFlyingFlowerUpdateSubtitle>) : IClientEventFlyingFlowerUpdateSubtitle.Pack(builder, _o.EventType));
		return CreateIClientEventUiFlyingFlower(builder, _o.Type, eventTypeOffset);
	}
}
