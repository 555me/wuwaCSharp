using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TNewSplineStopTargetUnion
{
	public TNewSplineStopTarget Type { get; set; }

	public object Value { get; set; }

	public TNewSplineStopTargetUnion()
	{
		Type = TNewSplineStopTarget.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INpcNewSplineStopTargetT AsINpcNewSplineStopTarget()
	{
		return As<INpcNewSplineStopTargetT>();
	}

	public static TNewSplineStopTargetUnion FromINpcNewSplineStopTarget(INpcNewSplineStopTargetT _inpcnewsplinestoptarget)
	{
		return new TNewSplineStopTargetUnion
		{
			Type = TNewSplineStopTarget.INpcNewSplineStopTarget,
			Value = _inpcnewsplinestoptarget
		};
	}

	public IPlayerNewSplineStopTargetT AsIPlayerNewSplineStopTarget()
	{
		return As<IPlayerNewSplineStopTargetT>();
	}

	public static TNewSplineStopTargetUnion FromIPlayerNewSplineStopTarget(IPlayerNewSplineStopTargetT _iplayernewsplinestoptarget)
	{
		return new TNewSplineStopTargetUnion
		{
			Type = TNewSplineStopTarget.IPlayerNewSplineStopTarget,
			Value = _iplayernewsplinestoptarget
		};
	}

	public ISceneNewItemSplineStopTargetT AsISceneNewItemSplineStopTarget()
	{
		return As<ISceneNewItemSplineStopTargetT>();
	}

	public static TNewSplineStopTargetUnion FromISceneNewItemSplineStopTarget(ISceneNewItemSplineStopTargetT _iscenenewitemsplinestoptarget)
	{
		return new TNewSplineStopTargetUnion
		{
			Type = TNewSplineStopTarget.ISceneNewItemSplineStopTarget,
			Value = _iscenenewitemsplinestoptarget
		};
	}

	public IVehicleNewSplineStopTargetT AsIVehicleNewSplineStopTarget()
	{
		return As<IVehicleNewSplineStopTargetT>();
	}

	public static TNewSplineStopTargetUnion FromIVehicleNewSplineStopTarget(IVehicleNewSplineStopTargetT _ivehiclenewsplinestoptarget)
	{
		return new TNewSplineStopTargetUnion
		{
			Type = TNewSplineStopTarget.IVehicleNewSplineStopTarget,
			Value = _ivehiclenewsplinestoptarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, TNewSplineStopTargetUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TNewSplineStopTarget.INpcNewSplineStopTarget => INpcNewSplineStopTarget.Pack(builder, _o.AsINpcNewSplineStopTarget()).Value, 
			TNewSplineStopTarget.IPlayerNewSplineStopTarget => IPlayerNewSplineStopTarget.Pack(builder, _o.AsIPlayerNewSplineStopTarget()).Value, 
			TNewSplineStopTarget.ISceneNewItemSplineStopTarget => ISceneNewItemSplineStopTarget.Pack(builder, _o.AsISceneNewItemSplineStopTarget()).Value, 
			TNewSplineStopTarget.IVehicleNewSplineStopTarget => IVehicleNewSplineStopTarget.Pack(builder, _o.AsIVehicleNewSplineStopTarget()).Value, 
			_ => 0, 
		};
	}
}
