using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSceneActorEventUnion
{
	public TSceneActorEvent Type { get; set; }

	public object Value { get; set; }

	public TSceneActorEventUnion()
	{
		Type = TSceneActorEvent.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISceneActorMusicLightsEventT AsISceneActorMusicLightsEvent()
	{
		return As<ISceneActorMusicLightsEventT>();
	}

	public static TSceneActorEventUnion FromISceneActorMusicLightsEvent(ISceneActorMusicLightsEventT _isceneactormusiclightsevent)
	{
		return new TSceneActorEventUnion
		{
			Type = TSceneActorEvent.ISceneActorMusicLightsEvent,
			Value = _isceneactormusiclightsevent
		};
	}

	public ISceneActorMusicPlantsEventT AsISceneActorMusicPlantsEvent()
	{
		return As<ISceneActorMusicPlantsEventT>();
	}

	public static TSceneActorEventUnion FromISceneActorMusicPlantsEvent(ISceneActorMusicPlantsEventT _isceneactormusicplantsevent)
	{
		return new TSceneActorEventUnion
		{
			Type = TSceneActorEvent.ISceneActorMusicPlantsEvent,
			Value = _isceneactormusicplantsevent
		};
	}

	public ISceneActorProjection3dTo2dEventT AsISceneActorProjection3dTo2dEvent()
	{
		return As<ISceneActorProjection3dTo2dEventT>();
	}

	public static TSceneActorEventUnion FromISceneActorProjection3dTo2dEvent(ISceneActorProjection3dTo2dEventT _isceneactorprojection3dto2devent)
	{
		return new TSceneActorEventUnion
		{
			Type = TSceneActorEvent.ISceneActorProjection3dTo2dEvent,
			Value = _isceneactorprojection3dto2devent
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSceneActorEventUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSceneActorEvent.ISceneActorMusicLightsEvent => ISceneActorMusicLightsEvent.Pack(builder, _o.AsISceneActorMusicLightsEvent()).Value, 
			TSceneActorEvent.ISceneActorMusicPlantsEvent => ISceneActorMusicPlantsEvent.Pack(builder, _o.AsISceneActorMusicPlantsEvent()).Value, 
			TSceneActorEvent.ISceneActorProjection3dTo2dEvent => ISceneActorProjection3dTo2dEvent.Pack(builder, _o.AsISceneActorProjection3dTo2dEvent()).Value, 
			_ => 0, 
		};
	}
}
