using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneActorEvent_UnionUnion
{
	public ISceneActorEvent_Union Type { get; set; }

	public object Value { get; set; }

	public ISceneActorEvent_UnionUnion()
	{
		Type = ISceneActorEvent_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISceneActorEventT AsISceneActorEvent()
	{
		return As<ISceneActorEventT>();
	}

	public static ISceneActorEvent_UnionUnion FromISceneActorEvent(ISceneActorEventT _isceneactorevent)
	{
		return new ISceneActorEvent_UnionUnion
		{
			Type = ISceneActorEvent_Union.ISceneActorEvent,
			Value = _isceneactorevent
		};
	}

	public ISceneActorMusicPlantsEventT AsISceneActorMusicPlantsEvent()
	{
		return As<ISceneActorMusicPlantsEventT>();
	}

	public static ISceneActorEvent_UnionUnion FromISceneActorMusicPlantsEvent(ISceneActorMusicPlantsEventT _isceneactormusicplantsevent)
	{
		return new ISceneActorEvent_UnionUnion
		{
			Type = ISceneActorEvent_Union.ISceneActorMusicPlantsEvent,
			Value = _isceneactormusicplantsevent
		};
	}

	public ISceneActorMusicLightsEventT AsISceneActorMusicLightsEvent()
	{
		return As<ISceneActorMusicLightsEventT>();
	}

	public static ISceneActorEvent_UnionUnion FromISceneActorMusicLightsEvent(ISceneActorMusicLightsEventT _isceneactormusiclightsevent)
	{
		return new ISceneActorEvent_UnionUnion
		{
			Type = ISceneActorEvent_Union.ISceneActorMusicLightsEvent,
			Value = _isceneactormusiclightsevent
		};
	}

	public ISceneActorProjection3dTo2dEventT AsISceneActorProjection3dTo2dEvent()
	{
		return As<ISceneActorProjection3dTo2dEventT>();
	}

	public static ISceneActorEvent_UnionUnion FromISceneActorProjection3dTo2dEvent(ISceneActorProjection3dTo2dEventT _isceneactorprojection3dto2devent)
	{
		return new ISceneActorEvent_UnionUnion
		{
			Type = ISceneActorEvent_Union.ISceneActorProjection3dTo2dEvent,
			Value = _isceneactorprojection3dto2devent
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISceneActorEvent_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISceneActorEvent_Union.ISceneActorEvent => ISceneActorEvent.Pack(builder, _o.AsISceneActorEvent()).Value, 
			ISceneActorEvent_Union.ISceneActorMusicPlantsEvent => ISceneActorMusicPlantsEvent.Pack(builder, _o.AsISceneActorMusicPlantsEvent()).Value, 
			ISceneActorEvent_Union.ISceneActorMusicLightsEvent => ISceneActorMusicLightsEvent.Pack(builder, _o.AsISceneActorMusicLightsEvent()).Value, 
			ISceneActorEvent_Union.ISceneActorProjection3dTo2dEvent => ISceneActorProjection3dTo2dEvent.Pack(builder, _o.AsISceneActorProjection3dTo2dEvent()).Value, 
			_ => 0, 
		};
	}
}
