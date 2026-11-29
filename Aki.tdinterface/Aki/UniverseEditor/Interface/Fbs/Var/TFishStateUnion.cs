using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class TFishStateUnion
{
	public TFishState Type { get; set; }

	public object Value { get; set; }

	public TFishStateUnion()
	{
		Type = TFishState.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFishDestroyStateT AsIFishDestroyState()
	{
		return As<IFishDestroyStateT>();
	}

	public static TFishStateUnion FromIFishDestroyState(IFishDestroyStateT _ifishdestroystate)
	{
		return new TFishStateUnion
		{
			Type = TFishState.IFishDestroyState,
			Value = _ifishdestroystate
		};
	}

	public IFishFollowStateT AsIFishFollowState()
	{
		return As<IFishFollowStateT>();
	}

	public static TFishStateUnion FromIFishFollowState(IFishFollowStateT _ifishfollowstate)
	{
		return new TFishStateUnion
		{
			Type = TFishState.IFishFollowState,
			Value = _ifishfollowstate
		};
	}

	public IFishIdleStateT AsIFishIdleState()
	{
		return As<IFishIdleStateT>();
	}

	public static TFishStateUnion FromIFishIdleState(IFishIdleStateT _ifishidlestate)
	{
		return new TFishStateUnion
		{
			Type = TFishState.IFishIdleState,
			Value = _ifishidlestate
		};
	}

	public IFishSplinePatrolStateT AsIFishSplinePatrolState()
	{
		return As<IFishSplinePatrolStateT>();
	}

	public static TFishStateUnion FromIFishSplinePatrolState(IFishSplinePatrolStateT _ifishsplinepatrolstate)
	{
		return new TFishStateUnion
		{
			Type = TFishState.IFishSplinePatrolState,
			Value = _ifishsplinepatrolstate
		};
	}

	public static int Pack(FlatBufferBuilder builder, TFishStateUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TFishState.IFishDestroyState => IFishDestroyState.Pack(builder, _o.AsIFishDestroyState()).Value, 
			TFishState.IFishFollowState => IFishFollowState.Pack(builder, _o.AsIFishFollowState()).Value, 
			TFishState.IFishIdleState => IFishIdleState.Pack(builder, _o.AsIFishIdleState()).Value, 
			TFishState.IFishSplinePatrolState => IFishSplinePatrolState.Pack(builder, _o.AsIFishSplinePatrolState()).Value, 
			_ => 0, 
		};
	}
}
