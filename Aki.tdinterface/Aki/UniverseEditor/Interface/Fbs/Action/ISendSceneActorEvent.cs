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
}
