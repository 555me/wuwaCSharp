using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPathDrivenActorMoveBase_UnionUnion
{
	public IPathDrivenActorMoveBase_Union Type { get; set; }

	public object Value { get; set; }

	public IPathDrivenActorMoveBase_UnionUnion()
	{
		Type = IPathDrivenActorMoveBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPathDrivenActorMoveBaseT AsIPathDrivenActorMoveBase()
	{
		return As<IPathDrivenActorMoveBaseT>();
	}

	public static IPathDrivenActorMoveBase_UnionUnion FromIPathDrivenActorMoveBase(IPathDrivenActorMoveBaseT _ipathdrivenactormovebase)
	{
		return new IPathDrivenActorMoveBase_UnionUnion
		{
			Type = IPathDrivenActorMoveBase_Union.IPathDrivenActorMoveBase,
			Value = _ipathdrivenactormovebase
		};
	}

	public IPathDrivenActorSplineMoveT AsIPathDrivenActorSplineMove()
	{
		return As<IPathDrivenActorSplineMoveT>();
	}

	public static IPathDrivenActorMoveBase_UnionUnion FromIPathDrivenActorSplineMove(IPathDrivenActorSplineMoveT _ipathdrivenactorsplinemove)
	{
		return new IPathDrivenActorMoveBase_UnionUnion
		{
			Type = IPathDrivenActorMoveBase_Union.IPathDrivenActorSplineMove,
			Value = _ipathdrivenactorsplinemove
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPathDrivenActorMoveBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPathDrivenActorMoveBase_Union.IPathDrivenActorMoveBase => IPathDrivenActorMoveBase.Pack(builder, _o.AsIPathDrivenActorMoveBase()).Value, 
			IPathDrivenActorMoveBase_Union.IPathDrivenActorSplineMove => IPathDrivenActorSplineMove.Pack(builder, _o.AsIPathDrivenActorSplineMove()).Value, 
			_ => 0, 
		};
	}
}
