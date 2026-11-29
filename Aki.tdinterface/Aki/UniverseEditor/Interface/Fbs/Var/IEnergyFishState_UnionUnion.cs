using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IEnergyFishState_UnionUnion
{
	public IEnergyFishState_Union Type { get; set; }

	public object Value { get; set; }

	public IEnergyFishState_UnionUnion()
	{
		Type = IEnergyFishState_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEnergyFishStateT AsIEnergyFishState()
	{
		return As<IEnergyFishStateT>();
	}

	public static IEnergyFishState_UnionUnion FromIEnergyFishState(IEnergyFishStateT _ienergyfishstate)
	{
		return new IEnergyFishState_UnionUnion
		{
			Type = IEnergyFishState_Union.IEnergyFishState,
			Value = _ienergyfishstate
		};
	}

	public IEnergyFishSplineStateT AsIEnergyFishSplineState()
	{
		return As<IEnergyFishSplineStateT>();
	}

	public static IEnergyFishState_UnionUnion FromIEnergyFishSplineState(IEnergyFishSplineStateT _ienergyfishsplinestate)
	{
		return new IEnergyFishState_UnionUnion
		{
			Type = IEnergyFishState_Union.IEnergyFishSplineState,
			Value = _ienergyfishsplinestate
		};
	}

	public IEnergyFishFollowStateT AsIEnergyFishFollowState()
	{
		return As<IEnergyFishFollowStateT>();
	}

	public static IEnergyFishState_UnionUnion FromIEnergyFishFollowState(IEnergyFishFollowStateT _ienergyfishfollowstate)
	{
		return new IEnergyFishState_UnionUnion
		{
			Type = IEnergyFishState_Union.IEnergyFishFollowState,
			Value = _ienergyfishfollowstate
		};
	}

	public static int Pack(FlatBufferBuilder builder, IEnergyFishState_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IEnergyFishState_Union.IEnergyFishState => IEnergyFishState.Pack(builder, _o.AsIEnergyFishState()).Value, 
			IEnergyFishState_Union.IEnergyFishSplineState => IEnergyFishSplineState.Pack(builder, _o.AsIEnergyFishSplineState()).Value, 
			IEnergyFishState_Union.IEnergyFishFollowState => IEnergyFishFollowState.Pack(builder, _o.AsIEnergyFishFollowState()).Value, 
			_ => 0, 
		};
	}
}
