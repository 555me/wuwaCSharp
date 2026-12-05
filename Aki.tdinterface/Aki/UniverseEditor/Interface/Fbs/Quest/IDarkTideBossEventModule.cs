using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IDarkTideBossEventModule : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDarkTideModuleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDarkTideModuleType.BossEvent;
			}
			return (EDarkTideModuleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TDarkTideBossEvent EventTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TDarkTideBossEvent.NONE;
			}
			return (TDarkTideBossEvent)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDarkTideBossEventModule GetRootAsIDarkTideBossEventModule(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideBossEventModule(_bb, default);
	}

	public static IDarkTideBossEventModule GetRootAsIDarkTideBossEventModule(ByteBuffer _bb, IDarkTideBossEventModule obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideBossEventModule __assign(int _i, ByteBuffer _bb)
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

	public IDarkTideChonglouTrialBossEvent EventTypeAsIDarkTideChonglouTrialBossEvent()
	{
		return this.EventType<IDarkTideChonglouTrialBossEvent>().Value;
	}

	public IDarkTideHaiweixiaArenaBossEvent EventTypeAsIDarkTideHaiweixiaArenaBossEvent()
	{
		return this.EventType<IDarkTideHaiweixiaArenaBossEvent>().Value;
	}

	public IDarkTideHecatePollutionBossEvent EventTypeAsIDarkTideHecatePollutionBossEvent()
	{
		return this.EventType<IDarkTideHecatePollutionBossEvent>().Value;
	}

	public IDarkTideMechaAssemblyBossEvent EventTypeAsIDarkTideMechaAssemblyBossEvent()
	{
		return this.EventType<IDarkTideMechaAssemblyBossEvent>().Value;
	}

	public IDarkTideWyvernPositionBossEvent EventTypeAsIDarkTideWyvernPositionBossEvent()
	{
		return this.EventType<IDarkTideWyvernPositionBossEvent>().Value;
	}

	public IDarkTideXinjilemuChaseBossEvent EventTypeAsIDarkTideXinjilemuChaseBossEvent()
	{
		return this.EventType<IDarkTideXinjilemuChaseBossEvent>().Value;
	}

	public static Offset<IDarkTideBossEventModule> CreateIDarkTideBossEventModule(FlatBufferBuilder builder, EDarkTideModuleType Type = EDarkTideModuleType.BossEvent, TDarkTideBossEvent EventType_type = TDarkTideBossEvent.NONE, int EventTypeOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEventType(builder, EventTypeOffset);
		AddEventTypeType(builder, EventType_type);
		AddType(builder, Type);
		return EndIDarkTideBossEventModule(builder);
	}

	public static void StartIDarkTideBossEventModule(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EDarkTideModuleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEventTypeType(FlatBufferBuilder builder, TDarkTideBossEvent eventTypeType)
	{
		builder.AddByte(1, (byte)eventTypeType, (byte)0);
	}

	public static void AddEventType(FlatBufferBuilder builder, int eventTypeOffset)
	{
		builder.AddOffset(2, eventTypeOffset, 0);
	}

	public static Offset<IDarkTideBossEventModule> EndIDarkTideBossEventModule(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideBossEventModule>(builder.EndTable());
	}

	public IDarkTideBossEventModuleT UnPack()
	{
		IDarkTideBossEventModuleT darkTideBossEventModuleT = new IDarkTideBossEventModuleT();
		UnPackTo(darkTideBossEventModuleT);
		return darkTideBossEventModuleT;
	}

	public void UnPackTo(IDarkTideBossEventModuleT _o)
	{
		_o.Type = Type;
		_o.EventType = new TDarkTideBossEventUnion();
		_o.EventType.Type = EventTypeType;
		switch (EventTypeType)
		{
		case TDarkTideBossEvent.IDarkTideChonglouTrialBossEvent:
			_o.EventType.Value = (this.EventType<IDarkTideChonglouTrialBossEvent>().HasValue ? this.EventType<IDarkTideChonglouTrialBossEvent>().Value.UnPack() : null);
			break;
		case TDarkTideBossEvent.IDarkTideHaiweixiaArenaBossEvent:
			_o.EventType.Value = (this.EventType<IDarkTideHaiweixiaArenaBossEvent>().HasValue ? this.EventType<IDarkTideHaiweixiaArenaBossEvent>().Value.UnPack() : null);
			break;
		case TDarkTideBossEvent.IDarkTideHecatePollutionBossEvent:
			_o.EventType.Value = (this.EventType<IDarkTideHecatePollutionBossEvent>().HasValue ? this.EventType<IDarkTideHecatePollutionBossEvent>().Value.UnPack() : null);
			break;
		case TDarkTideBossEvent.IDarkTideMechaAssemblyBossEvent:
			_o.EventType.Value = (this.EventType<IDarkTideMechaAssemblyBossEvent>().HasValue ? this.EventType<IDarkTideMechaAssemblyBossEvent>().Value.UnPack() : null);
			break;
		case TDarkTideBossEvent.IDarkTideWyvernPositionBossEvent:
			_o.EventType.Value = (this.EventType<IDarkTideWyvernPositionBossEvent>().HasValue ? this.EventType<IDarkTideWyvernPositionBossEvent>().Value.UnPack() : null);
			break;
		case TDarkTideBossEvent.IDarkTideXinjilemuChaseBossEvent:
			_o.EventType.Value = (this.EventType<IDarkTideXinjilemuChaseBossEvent>().HasValue ? this.EventType<IDarkTideXinjilemuChaseBossEvent>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IDarkTideBossEventModule> Pack(FlatBufferBuilder builder, IDarkTideBossEventModuleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TDarkTideBossEvent eventType_type = ((_o.EventType != null) ? _o.EventType.Type : TDarkTideBossEvent.NONE);
		int eventTypeOffset = ((_o.EventType != null) ? TDarkTideBossEventUnion.Pack(builder, _o.EventType) : 0);
		return CreateIDarkTideBossEventModule(builder, _o.Type, eventType_type, eventTypeOffset);
	}
}
