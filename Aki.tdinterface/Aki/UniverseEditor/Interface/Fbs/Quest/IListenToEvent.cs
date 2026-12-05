using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IListenToEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChildQuest.DoInteract;
			}
			return (EChildQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreConditions
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TCommonEventType EventTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TCommonEventType.NONE;
			}
			return (TCommonEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IListenToEvent GetRootAsIListenToEvent(ByteBuffer _bb)
	{
		return GetRootAsIListenToEvent(_bb, default);
	}

	public static IListenToEvent GetRootAsIListenToEvent(ByteBuffer _bb, IListenToEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IListenToEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EventType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICommonEventEntityStateChange EventTypeAsICommonEventEntityStateChange()
	{
		return this.EventType<ICommonEventEntityStateChange>().Value;
	}

	public ICommonEventVarValueChange EventTypeAsICommonEventVarValueChange()
	{
		return this.EventType<ICommonEventVarValueChange>().Value;
	}

	public static Offset<IListenToEvent> CreateIListenToEvent(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), TCommonEventType EventType_type = TCommonEventType.NONE, int EventTypeOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddEventType(builder, EventTypeOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddEventTypeType(builder, EventType_type);
		AddType(builder, Type);
		return EndIListenToEvent(builder);
	}

	public static void StartIListenToEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EChildQuest type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreConditions(FlatBufferBuilder builder, Offset<IConditionGroup> preConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, preConditionsOffset.Value, 0);
	}

	public static void AddEventTypeType(FlatBufferBuilder builder, TCommonEventType eventTypeType)
	{
		builder.AddByte(2, (byte)eventTypeType, (byte)0);
	}

	public static void AddEventType(FlatBufferBuilder builder, int eventTypeOffset)
	{
		builder.AddOffset(3, eventTypeOffset, 0);
	}

	public static Offset<IListenToEvent> EndIListenToEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IListenToEvent>(builder.EndTable());
	}

	public IListenToEventT UnPack()
	{
		IListenToEventT listenToEventT = new IListenToEventT();
		UnPackTo(listenToEventT);
		return listenToEventT;
	}

	public void UnPackTo(IListenToEventT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.EventType = new TCommonEventTypeUnion();
		_o.EventType.Type = EventTypeType;
		switch (EventTypeType)
		{
		case TCommonEventType.ICommonEventEntityStateChange:
			_o.EventType.Value = (this.EventType<ICommonEventEntityStateChange>().HasValue ? this.EventType<ICommonEventEntityStateChange>().Value.UnPack() : null);
			break;
		case TCommonEventType.ICommonEventVarValueChange:
			_o.EventType.Value = (this.EventType<ICommonEventVarValueChange>().HasValue ? this.EventType<ICommonEventVarValueChange>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IListenToEvent> Pack(FlatBufferBuilder builder, IListenToEventT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		TCommonEventType eventType_type = ((_o.EventType != null) ? _o.EventType.Type : TCommonEventType.NONE);
		int eventTypeOffset = ((_o.EventType != null) ? TCommonEventTypeUnion.Pack(builder, _o.EventType) : 0);
		return CreateIListenToEvent(builder, _o.Type, preConditionsOffset, eventType_type, eventTypeOffset);
	}
}
