using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IFishState_UnionUnion
{
	public IFishState_Union Type { get; set; }

	public object Value { get; set; }

	public IFishState_UnionUnion()
	{
		Type = IFishState_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFishStateT AsIFishState()
	{
		return As<IFishStateT>();
	}

	public static IFishState_UnionUnion FromIFishState(IFishStateT _ifishstate)
	{
		return new IFishState_UnionUnion
		{
			Type = IFishState_Union.IFishState,
			Value = _ifishstate
		};
	}

	public IFishIdleStateT AsIFishIdleState()
	{
		return As<IFishIdleStateT>();
	}

	public static IFishState_UnionUnion FromIFishIdleState(IFishIdleStateT _ifishidlestate)
	{
		return new IFishState_UnionUnion
		{
			Type = IFishState_Union.IFishIdleState,
			Value = _ifishidlestate
		};
	}

	public IFishFollowStateT AsIFishFollowState()
	{
		return As<IFishFollowStateT>();
	}

	public static IFishState_UnionUnion FromIFishFollowState(IFishFollowStateT _ifishfollowstate)
	{
		return new IFishState_UnionUnion
		{
			Type = IFishState_Union.IFishFollowState,
			Value = _ifishfollowstate
		};
	}

	public IFishSplinePatrolStateT AsIFishSplinePatrolState()
	{
		return As<IFishSplinePatrolStateT>();
	}

	public static IFishState_UnionUnion FromIFishSplinePatrolState(IFishSplinePatrolStateT _ifishsplinepatrolstate)
	{
		return new IFishState_UnionUnion
		{
			Type = IFishState_Union.IFishSplinePatrolState,
			Value = _ifishsplinepatrolstate
		};
	}

	public IFishDestroyStateT AsIFishDestroyState()
	{
		return As<IFishDestroyStateT>();
	}

	public static IFishState_UnionUnion FromIFishDestroyState(IFishDestroyStateT _ifishdestroystate)
	{
		return new IFishState_UnionUnion
		{
			Type = IFishState_Union.IFishDestroyState,
			Value = _ifishdestroystate
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFishState_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFishState_Union.IFishState => IFishState.Pack(builder, _o.AsIFishState()).Value, 
			IFishState_Union.IFishIdleState => IFishIdleState.Pack(builder, _o.AsIFishIdleState()).Value, 
			IFishState_Union.IFishFollowState => IFishFollowState.Pack(builder, _o.AsIFishFollowState()).Value, 
			IFishState_Union.IFishSplinePatrolState => IFishSplinePatrolState.Pack(builder, _o.AsIFishSplinePatrolState()).Value, 
			IFishState_Union.IFishDestroyState => IFishDestroyState.Pack(builder, _o.AsIFishDestroyState()).Value, 
			_ => 0, 
		};
	}
}
