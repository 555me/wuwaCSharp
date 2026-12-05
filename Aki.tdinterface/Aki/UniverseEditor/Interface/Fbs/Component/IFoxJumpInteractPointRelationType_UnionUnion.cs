using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFoxJumpInteractPointRelationType_UnionUnion
{
	public IFoxJumpInteractPointRelationType_Union Type { get; set; }

	public object Value { get; set; }

	public IFoxJumpInteractPointRelationType_UnionUnion()
	{
		Type = IFoxJumpInteractPointRelationType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFoxJumpInteractPointRelationTypeT AsIFoxJumpInteractPointRelationType()
	{
		return As<IFoxJumpInteractPointRelationTypeT>();
	}

	public static IFoxJumpInteractPointRelationType_UnionUnion FromIFoxJumpInteractPointRelationType(IFoxJumpInteractPointRelationTypeT _ifoxjumpinteractpointrelationtype)
	{
		return new IFoxJumpInteractPointRelationType_UnionUnion
		{
			Type = IFoxJumpInteractPointRelationType_Union.IFoxJumpInteractPointRelationType,
			Value = _ifoxjumpinteractpointrelationtype
		};
	}

	public IFoxJumpPositionOnThisEntityT AsIFoxJumpPositionOnThisEntity()
	{
		return As<IFoxJumpPositionOnThisEntityT>();
	}

	public static IFoxJumpInteractPointRelationType_UnionUnion FromIFoxJumpPositionOnThisEntity(IFoxJumpPositionOnThisEntityT _ifoxjumppositiononthisentity)
	{
		return new IFoxJumpInteractPointRelationType_UnionUnion
		{
			Type = IFoxJumpInteractPointRelationType_Union.IFoxJumpPositionOnThisEntity,
			Value = _ifoxjumppositiononthisentity
		};
	}

	public IFoxJumpPositionOnPathDrivenSpawnedActorT AsIFoxJumpPositionOnPathDrivenSpawnedActor()
	{
		return As<IFoxJumpPositionOnPathDrivenSpawnedActorT>();
	}

	public static IFoxJumpInteractPointRelationType_UnionUnion FromIFoxJumpPositionOnPathDrivenSpawnedActor(IFoxJumpPositionOnPathDrivenSpawnedActorT _ifoxjumppositiononpathdrivenspawnedactor)
	{
		return new IFoxJumpInteractPointRelationType_UnionUnion
		{
			Type = IFoxJumpInteractPointRelationType_Union.IFoxJumpPositionOnPathDrivenSpawnedActor,
			Value = _ifoxjumppositiononpathdrivenspawnedactor
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFoxJumpInteractPointRelationType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFoxJumpInteractPointRelationType_Union.IFoxJumpInteractPointRelationType => IFoxJumpInteractPointRelationType.Pack(builder, _o.AsIFoxJumpInteractPointRelationType()).Value, 
			IFoxJumpInteractPointRelationType_Union.IFoxJumpPositionOnThisEntity => IFoxJumpPositionOnThisEntity.Pack(builder, _o.AsIFoxJumpPositionOnThisEntity()).Value, 
			IFoxJumpInteractPointRelationType_Union.IFoxJumpPositionOnPathDrivenSpawnedActor => IFoxJumpPositionOnPathDrivenSpawnedActor.Pack(builder, _o.AsIFoxJumpPositionOnPathDrivenSpawnedActor()).Value, 
			_ => 0, 
		};
	}
}
