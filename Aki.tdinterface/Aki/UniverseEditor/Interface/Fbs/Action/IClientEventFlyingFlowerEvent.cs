using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IClientEventFlyingFlowerEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EClientEventFlyingFlowerEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EClientEventFlyingFlowerEventType.UpdateSubtitle;
			}
			return (EClientEventFlyingFlowerEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IClientEventFlyingFlowerEvent GetRootAsIClientEventFlyingFlowerEvent(ByteBuffer _bb)
	{
		return GetRootAsIClientEventFlyingFlowerEvent(_bb, default);
	}

	public static IClientEventFlyingFlowerEvent GetRootAsIClientEventFlyingFlowerEvent(ByteBuffer _bb, IClientEventFlyingFlowerEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IClientEventFlyingFlowerEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IClientEventFlyingFlowerEvent> CreateIClientEventFlyingFlowerEvent(FlatBufferBuilder builder, EClientEventFlyingFlowerEventType Type = EClientEventFlyingFlowerEventType.UpdateSubtitle)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIClientEventFlyingFlowerEvent(builder);
	}

	public static void StartIClientEventFlyingFlowerEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EClientEventFlyingFlowerEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IClientEventFlyingFlowerEvent> EndIClientEventFlyingFlowerEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IClientEventFlyingFlowerEvent>(builder.EndTable());
	}

	public IClientEventFlyingFlowerEventT UnPack()
	{
		IClientEventFlyingFlowerEventT clientEventFlyingFlowerEventT = new IClientEventFlyingFlowerEventT();
		UnPackTo(clientEventFlyingFlowerEventT);
		return clientEventFlyingFlowerEventT;
	}

	public void UnPackTo(IClientEventFlyingFlowerEventT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IClientEventFlyingFlowerEvent> Pack(FlatBufferBuilder builder, IClientEventFlyingFlowerEventT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIClientEventFlyingFlowerEvent(builder, _o.Type);
	}
}
