using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class TEnergyFishStateUnion
{
	public TEnergyFishState Type { get; set; }

	public object Value { get; set; }

	public TEnergyFishStateUnion()
	{
		Type = TEnergyFishState.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEnergyFishFollowStateT AsIEnergyFishFollowState()
	{
		return As<IEnergyFishFollowStateT>();
	}

	public static TEnergyFishStateUnion FromIEnergyFishFollowState(IEnergyFishFollowStateT _ienergyfishfollowstate)
	{
		return new TEnergyFishStateUnion
		{
			Type = TEnergyFishState.IEnergyFishFollowState,
			Value = _ienergyfishfollowstate
		};
	}

	public IEnergyFishSplineStateT AsIEnergyFishSplineState()
	{
		return As<IEnergyFishSplineStateT>();
	}

	public static TEnergyFishStateUnion FromIEnergyFishSplineState(IEnergyFishSplineStateT _ienergyfishsplinestate)
	{
		return new TEnergyFishStateUnion
		{
			Type = TEnergyFishState.IEnergyFishSplineState,
			Value = _ienergyfishsplinestate
		};
	}

	public static int Pack(FlatBufferBuilder builder, TEnergyFishStateUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TEnergyFishState.IEnergyFishFollowState => IEnergyFishFollowState.Pack(builder, _o.AsIEnergyFishFollowState()).Value, 
			TEnergyFishState.IEnergyFishSplineState => IEnergyFishSplineState.Pack(builder, _o.AsIEnergyFishSplineState()).Value, 
			_ => 0, 
		};
	}
}
