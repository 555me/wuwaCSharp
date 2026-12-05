using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TFoxJumpInteractPointRelationTypeUnion
{
	public TFoxJumpInteractPointRelationType Type { get; set; }

	public object Value { get; set; }

	public TFoxJumpInteractPointRelationTypeUnion()
	{
		Type = TFoxJumpInteractPointRelationType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFoxJumpPositionOnPathDrivenSpawnedActorT AsIFoxJumpPositionOnPathDrivenSpawnedActor()
	{
		return As<IFoxJumpPositionOnPathDrivenSpawnedActorT>();
	}

	public static TFoxJumpInteractPointRelationTypeUnion FromIFoxJumpPositionOnPathDrivenSpawnedActor(IFoxJumpPositionOnPathDrivenSpawnedActorT _ifoxjumppositiononpathdrivenspawnedactor)
	{
		return new TFoxJumpInteractPointRelationTypeUnion
		{
			Type = TFoxJumpInteractPointRelationType.IFoxJumpPositionOnPathDrivenSpawnedActor,
			Value = _ifoxjumppositiononpathdrivenspawnedactor
		};
	}

	public IFoxJumpPositionOnThisEntityT AsIFoxJumpPositionOnThisEntity()
	{
		return As<IFoxJumpPositionOnThisEntityT>();
	}

	public static TFoxJumpInteractPointRelationTypeUnion FromIFoxJumpPositionOnThisEntity(IFoxJumpPositionOnThisEntityT _ifoxjumppositiononthisentity)
	{
		return new TFoxJumpInteractPointRelationTypeUnion
		{
			Type = TFoxJumpInteractPointRelationType.IFoxJumpPositionOnThisEntity,
			Value = _ifoxjumppositiononthisentity
		};
	}

	public static int Pack(FlatBufferBuilder builder, TFoxJumpInteractPointRelationTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TFoxJumpInteractPointRelationType.IFoxJumpPositionOnPathDrivenSpawnedActor => IFoxJumpPositionOnPathDrivenSpawnedActor.Pack(builder, _o.AsIFoxJumpPositionOnPathDrivenSpawnedActor()).Value, 
			TFoxJumpInteractPointRelationType.IFoxJumpPositionOnThisEntity => IFoxJumpPositionOnThisEntity.Pack(builder, _o.AsIFoxJumpPositionOnThisEntity()).Value, 
			_ => 0, 
		};
	}
}
