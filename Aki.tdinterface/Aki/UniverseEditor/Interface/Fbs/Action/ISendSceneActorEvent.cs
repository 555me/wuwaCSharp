using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISendSceneActorEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TSceneActorEvent ActorEventType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TSceneActorEvent.NONE;
			}
			return (TSceneActorEvent)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISendSceneActorEvent GetRootAsISendSceneActorEvent(ByteBuffer _bb)
	{
		return GetRootAsISendSceneActorEvent(_bb, default);
	}

	public static ISendSceneActorEvent GetRootAsISendSceneActorEvent(ByteBuffer _bb, ISendSceneActorEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISendSceneActorEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ActorEvent<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISceneActorMusicLightsEvent ActorEventAsISceneActorMusicLightsEvent()
	{
		return this.ActorEvent<ISceneActorMusicLightsEvent>().Value;
	}

	public ISceneActorMusicPlantsEvent ActorEventAsISceneActorMusicPlantsEvent()
	{
		return this.ActorEvent<ISceneActorMusicPlantsEvent>().Value;
	}

	public ISceneActorProjection3dTo2dEvent ActorEventAsISceneActorProjection3dTo2dEvent()
	{
		return this.ActorEvent<ISceneActorProjection3dTo2dEvent>().Value;
	}

	public static Offset<ISendSceneActorEvent> CreateISendSceneActorEvent(FlatBufferBuilder builder, TSceneActorEvent ActorEvent_type = TSceneActorEvent.NONE, int ActorEventOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddActorEvent(builder, ActorEventOffset);
		AddActorEventType(builder, ActorEvent_type);
		return EndISendSceneActorEvent(builder);
	}

	public static void StartISendSceneActorEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddActorEventType(FlatBufferBuilder builder, TSceneActorEvent actorEventType)
	{
		builder.AddByte(0, (byte)actorEventType, (byte)0);
	}

	public static void AddActorEvent(FlatBufferBuilder builder, int actorEventOffset)
	{
		builder.AddOffset(1, actorEventOffset, 0);
	}

	public static Offset<ISendSceneActorEvent> EndISendSceneActorEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISendSceneActorEvent>(builder.EndTable());
	}

	public ISendSceneActorEventT UnPack()
	{
		ISendSceneActorEventT sendSceneActorEventT = new ISendSceneActorEventT();
		UnPackTo(sendSceneActorEventT);
		return sendSceneActorEventT;
	}

	public void UnPackTo(ISendSceneActorEventT _o)
	{
		_o.ActorEvent = new TSceneActorEventUnion();
		_o.ActorEvent.Type = ActorEventType;
		switch (ActorEventType)
		{
		case TSceneActorEvent.ISceneActorMusicLightsEvent:
			_o.ActorEvent.Value = (this.ActorEvent<ISceneActorMusicLightsEvent>().HasValue ? this.ActorEvent<ISceneActorMusicLightsEvent>().Value.UnPack() : null);
			break;
		case TSceneActorEvent.ISceneActorMusicPlantsEvent:
			_o.ActorEvent.Value = (this.ActorEvent<ISceneActorMusicPlantsEvent>().HasValue ? this.ActorEvent<ISceneActorMusicPlantsEvent>().Value.UnPack() : null);
			break;
		case TSceneActorEvent.ISceneActorProjection3dTo2dEvent:
			_o.ActorEvent.Value = (this.ActorEvent<ISceneActorProjection3dTo2dEvent>().HasValue ? this.ActorEvent<ISceneActorProjection3dTo2dEvent>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ISendSceneActorEvent> Pack(FlatBufferBuilder builder, ISendSceneActorEventT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TSceneActorEvent actorEvent_type = ((_o.ActorEvent != null) ? _o.ActorEvent.Type : TSceneActorEvent.NONE);
		int actorEventOffset = ((_o.ActorEvent != null) ? TSceneActorEventUnion.Pack(builder, _o.ActorEvent) : 0);
		return CreateISendSceneActorEvent(builder, actorEvent_type, actorEventOffset);
	}
}
