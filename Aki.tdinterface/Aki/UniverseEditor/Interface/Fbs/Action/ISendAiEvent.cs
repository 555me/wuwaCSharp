using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISendAiEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public EAiEventType EventType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EAiEventType.CatAndDogPlayFlow;
			}
			return (EAiEventType)__p.bb.Get(num + __p.bb_pos);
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

	public static ISendAiEvent GetRootAsISendAiEvent(ByteBuffer _bb)
	{
		return GetRootAsISendAiEvent(_bb, default);
	}

	public static ISendAiEvent GetRootAsISendAiEvent(ByteBuffer _bb, ISendAiEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISendAiEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISendAiEvent> CreateISendAiEvent(FlatBufferBuilder builder, int EntityId = 0, EAiEventType EventType = EAiEventType.CatAndDogPlayFlow, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddEventType(builder, EventType);
		return EndISendAiEvent(builder);
	}

	public static void StartISendAiEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddEventType(FlatBufferBuilder builder, EAiEventType eventType)
	{
		builder.AddByte(1, (byte)eventType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ISendAiEvent> EndISendAiEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISendAiEvent>(builder.EndTable());
	}

	public ISendAiEventT UnPack()
	{
		ISendAiEventT sendAiEventT = new ISendAiEventT();
		UnPackTo(sendAiEventT);
		return sendAiEventT;
	}

	public void UnPackTo(ISendAiEventT _o)
	{
		_o.EntityId = EntityId;
		_o.EventType = EventType;
		_o.NullMask = NullMask;
	}

	public static Offset<ISendAiEvent> Pack(FlatBufferBuilder builder, ISendAiEventT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISendAiEvent(builder, _o.EntityId, _o.EventType, _o.NullMask);
	}
}
