using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPostAkEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TPostAkEvent EventConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TPostAkEvent.NONE;
			}
			return (TPostAkEvent)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool PersistWhenExitDungeon
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EMusicEventType MusicEventType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EMusicEventType.HcMusicBattle;
			}
			return (EMusicEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsBanVehicleRadio
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float FadeOutTimeWhenFlowEnd
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float DelayTime
	{
		get
		{
			int num = __p.__offset(16);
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
			int num = __p.__offset(18);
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

	public static IPostAkEvent GetRootAsIPostAkEvent(ByteBuffer _bb)
	{
		return GetRootAsIPostAkEvent(_bb, default);
	}

	public static IPostAkEvent GetRootAsIPostAkEvent(ByteBuffer _bb, IPostAkEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPostAkEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EventConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPostAkEventGlobal EventConfigAsIPostAkEventGlobal()
	{
		return this.EventConfig<IPostAkEventGlobal>().Value;
	}

	public IPostAkEventMap EventConfigAsIPostAkEventMap()
	{
		return this.EventConfig<IPostAkEventMap>().Value;
	}

	public IPostAkEventMusicSubtitle EventConfigAsIPostAkEventMusicSubtitle()
	{
		return this.EventConfig<IPostAkEventMusicSubtitle>().Value;
	}

	public IPostAkEventTargeted EventConfigAsIPostAkEventTargeted()
	{
		return this.EventConfig<IPostAkEventTargeted>().Value;
	}

	public static Offset<IPostAkEvent> CreateIPostAkEvent(FlatBufferBuilder builder, TPostAkEvent EventConfig_type = TPostAkEvent.NONE, int EventConfigOffset = 0, bool PersistWhenExitDungeon = false, EMusicEventType MusicEventType = EMusicEventType.HcMusicBattle, bool IsBanVehicleRadio = false, float FadeOutTimeWhenFlowEnd = 0f, float DelayTime = 0f, byte NullMask = 0)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddDelayTime(builder, DelayTime);
		AddFadeOutTimeWhenFlowEnd(builder, FadeOutTimeWhenFlowEnd);
		AddEventConfig(builder, EventConfigOffset);
		AddNullMask(builder, NullMask);
		AddIsBanVehicleRadio(builder, IsBanVehicleRadio);
		AddMusicEventType(builder, MusicEventType);
		AddPersistWhenExitDungeon(builder, PersistWhenExitDungeon);
		AddEventConfigType(builder, EventConfig_type);
		return EndIPostAkEvent(builder);
	}

	public static void StartIPostAkEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddEventConfigType(FlatBufferBuilder builder, TPostAkEvent eventConfigType)
	{
		builder.AddByte(0, (byte)eventConfigType, (byte)0);
	}

	public static void AddEventConfig(FlatBufferBuilder builder, int eventConfigOffset)
	{
		builder.AddOffset(1, eventConfigOffset, 0);
	}

	public static void AddPersistWhenExitDungeon(FlatBufferBuilder builder, bool persistWhenExitDungeon)
	{
		builder.AddBool(2, persistWhenExitDungeon, false);
	}

	public static void AddMusicEventType(FlatBufferBuilder builder, EMusicEventType musicEventType)
	{
		builder.AddByte(3, (byte)musicEventType, (byte)0);
	}

	public static void AddIsBanVehicleRadio(FlatBufferBuilder builder, bool isBanVehicleRadio)
	{
		builder.AddBool(4, isBanVehicleRadio, false);
	}

	public static void AddFadeOutTimeWhenFlowEnd(FlatBufferBuilder builder, float fadeOutTimeWhenFlowEnd)
	{
		builder.AddFloat(5, fadeOutTimeWhenFlowEnd, 0.0);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(6, delayTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IPostAkEvent> EndIPostAkEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPostAkEvent>(builder.EndTable());
	}

	public IPostAkEventT UnPack()
	{
		IPostAkEventT postAkEventT = new IPostAkEventT();
		UnPackTo(postAkEventT);
		return postAkEventT;
	}

	public void UnPackTo(IPostAkEventT _o)
	{
		_o.EventConfig = new TPostAkEventUnion();
		_o.EventConfig.Type = EventConfigType;
		switch (EventConfigType)
		{
		case TPostAkEvent.IPostAkEventGlobal:
			_o.EventConfig.Value = (this.EventConfig<IPostAkEventGlobal>().HasValue ? this.EventConfig<IPostAkEventGlobal>().Value.UnPack() : null);
			break;
		case TPostAkEvent.IPostAkEventMap:
			_o.EventConfig.Value = (this.EventConfig<IPostAkEventMap>().HasValue ? this.EventConfig<IPostAkEventMap>().Value.UnPack() : null);
			break;
		case TPostAkEvent.IPostAkEventMusicSubtitle:
			_o.EventConfig.Value = (this.EventConfig<IPostAkEventMusicSubtitle>().HasValue ? this.EventConfig<IPostAkEventMusicSubtitle>().Value.UnPack() : null);
			break;
		case TPostAkEvent.IPostAkEventTargeted:
			_o.EventConfig.Value = (this.EventConfig<IPostAkEventTargeted>().HasValue ? this.EventConfig<IPostAkEventTargeted>().Value.UnPack() : null);
			break;
		}
		_o.PersistWhenExitDungeon = PersistWhenExitDungeon;
		_o.MusicEventType = MusicEventType;
		_o.IsBanVehicleRadio = IsBanVehicleRadio;
		_o.FadeOutTimeWhenFlowEnd = FadeOutTimeWhenFlowEnd;
		_o.DelayTime = DelayTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IPostAkEvent> Pack(FlatBufferBuilder builder, IPostAkEventT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TPostAkEvent eventConfig_type = ((_o.EventConfig != null) ? _o.EventConfig.Type : TPostAkEvent.NONE);
		int eventConfigOffset = ((_o.EventConfig != null) ? TPostAkEventUnion.Pack(builder, _o.EventConfig) : 0);
		return CreateIPostAkEvent(builder, eventConfig_type, eventConfigOffset, _o.PersistWhenExitDungeon, _o.MusicEventType, _o.IsBanVehicleRadio, _o.FadeOutTimeWhenFlowEnd, _o.DelayTime, _o.NullMask);
	}
}
