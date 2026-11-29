using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPathDrivenActorSpawnBase_UnionUnion
{
	public IPathDrivenActorSpawnBase_Union Type { get; set; }

	public object Value { get; set; }

	public IPathDrivenActorSpawnBase_UnionUnion()
	{
		Type = IPathDrivenActorSpawnBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPathDrivenActorSpawnBaseT AsIPathDrivenActorSpawnBase()
	{
		return As<IPathDrivenActorSpawnBaseT>();
	}

	public static IPathDrivenActorSpawnBase_UnionUnion FromIPathDrivenActorSpawnBase(IPathDrivenActorSpawnBaseT _ipathdrivenactorspawnbase)
	{
		return new IPathDrivenActorSpawnBase_UnionUnion
		{
			Type = IPathDrivenActorSpawnBase_Union.IPathDrivenActorSpawnBase,
			Value = _ipathdrivenactorspawnbase
		};
	}

	public IIntervalSplineSpawnT AsIIntervalSplineSpawn()
	{
		return As<IIntervalSplineSpawnT>();
	}

	public static IPathDrivenActorSpawnBase_UnionUnion FromIIntervalSplineSpawn(IIntervalSplineSpawnT _iintervalsplinespawn)
	{
		return new IPathDrivenActorSpawnBase_UnionUnion
		{
			Type = IPathDrivenActorSpawnBase_Union.IIntervalSplineSpawn,
			Value = _iintervalsplinespawn
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPathDrivenActorSpawnBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPathDrivenActorSpawnBase_Union.IPathDrivenActorSpawnBase => IPathDrivenActorSpawnBase.Pack(builder, _o.AsIPathDrivenActorSpawnBase()).Value, 
			IPathDrivenActorSpawnBase_Union.IIntervalSplineSpawn => IIntervalSplineSpawn.Pack(builder, _o.AsIIntervalSplineSpawn()).Value, 
			_ => 0, 
		};
	}
}
