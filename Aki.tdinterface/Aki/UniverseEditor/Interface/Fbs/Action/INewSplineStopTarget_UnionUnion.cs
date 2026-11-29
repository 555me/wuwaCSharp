using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INewSplineStopTarget_UnionUnion
{
	public INewSplineStopTarget_Union Type { get; set; }

	public object Value { get; set; }

	public INewSplineStopTarget_UnionUnion()
	{
		Type = INewSplineStopTarget_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INewSplineStopTargetT AsINewSplineStopTarget()
	{
		return As<INewSplineStopTargetT>();
	}

	public static INewSplineStopTarget_UnionUnion FromINewSplineStopTarget(INewSplineStopTargetT _inewsplinestoptarget)
	{
		return new INewSplineStopTarget_UnionUnion
		{
			Type = INewSplineStopTarget_Union.INewSplineStopTarget,
			Value = _inewsplinestoptarget
		};
	}

	public INpcNewSplineStopTargetT AsINpcNewSplineStopTarget()
	{
		return As<INpcNewSplineStopTargetT>();
	}

	public static INewSplineStopTarget_UnionUnion FromINpcNewSplineStopTarget(INpcNewSplineStopTargetT _inpcnewsplinestoptarget)
	{
		return new INewSplineStopTarget_UnionUnion
		{
			Type = INewSplineStopTarget_Union.INpcNewSplineStopTarget,
			Value = _inpcnewsplinestoptarget
		};
	}

	public ISceneNewItemSplineStopTargetT AsISceneNewItemSplineStopTarget()
	{
		return As<ISceneNewItemSplineStopTargetT>();
	}

	public static INewSplineStopTarget_UnionUnion FromISceneNewItemSplineStopTarget(ISceneNewItemSplineStopTargetT _iscenenewitemsplinestoptarget)
	{
		return new INewSplineStopTarget_UnionUnion
		{
			Type = INewSplineStopTarget_Union.ISceneNewItemSplineStopTarget,
			Value = _iscenenewitemsplinestoptarget
		};
	}

	public IPlayerNewSplineStopTargetT AsIPlayerNewSplineStopTarget()
	{
		return As<IPlayerNewSplineStopTargetT>();
	}

	public static INewSplineStopTarget_UnionUnion FromIPlayerNewSplineStopTarget(IPlayerNewSplineStopTargetT _iplayernewsplinestoptarget)
	{
		return new INewSplineStopTarget_UnionUnion
		{
			Type = INewSplineStopTarget_Union.IPlayerNewSplineStopTarget,
			Value = _iplayernewsplinestoptarget
		};
	}

	public IVehicleNewSplineStopTargetT AsIVehicleNewSplineStopTarget()
	{
		return As<IVehicleNewSplineStopTargetT>();
	}

	public static INewSplineStopTarget_UnionUnion FromIVehicleNewSplineStopTarget(IVehicleNewSplineStopTargetT _ivehiclenewsplinestoptarget)
	{
		return new INewSplineStopTarget_UnionUnion
		{
			Type = INewSplineStopTarget_Union.IVehicleNewSplineStopTarget,
			Value = _ivehiclenewsplinestoptarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, INewSplineStopTarget_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			INewSplineStopTarget_Union.INewSplineStopTarget => INewSplineStopTarget.Pack(builder, _o.AsINewSplineStopTarget()).Value, 
			INewSplineStopTarget_Union.INpcNewSplineStopTarget => INpcNewSplineStopTarget.Pack(builder, _o.AsINpcNewSplineStopTarget()).Value, 
			INewSplineStopTarget_Union.ISceneNewItemSplineStopTarget => ISceneNewItemSplineStopTarget.Pack(builder, _o.AsISceneNewItemSplineStopTarget()).Value, 
			INewSplineStopTarget_Union.IPlayerNewSplineStopTarget => IPlayerNewSplineStopTarget.Pack(builder, _o.AsIPlayerNewSplineStopTarget()).Value, 
			INewSplineStopTarget_Union.IVehicleNewSplineStopTarget => IVehicleNewSplineStopTarget.Pack(builder, _o.AsIVehicleNewSplineStopTarget()).Value, 
			_ => 0, 
		};
	}
}
