using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INewSplineMoveTarget_UnionUnion
{
	public INewSplineMoveTarget_Union Type { get; set; }

	public object Value { get; set; }

	public INewSplineMoveTarget_UnionUnion()
	{
		Type = INewSplineMoveTarget_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INewSplineMoveTargetT AsINewSplineMoveTarget()
	{
		return As<INewSplineMoveTargetT>();
	}

	public static INewSplineMoveTarget_UnionUnion FromINewSplineMoveTarget(INewSplineMoveTargetT _inewsplinemovetarget)
	{
		return new INewSplineMoveTarget_UnionUnion
		{
			Type = INewSplineMoveTarget_Union.INewSplineMoveTarget,
			Value = _inewsplinemovetarget
		};
	}

	public IPlayerNewSplineMoveTargetT AsIPlayerNewSplineMoveTarget()
	{
		return As<IPlayerNewSplineMoveTargetT>();
	}

	public static INewSplineMoveTarget_UnionUnion FromIPlayerNewSplineMoveTarget(IPlayerNewSplineMoveTargetT _iplayernewsplinemovetarget)
	{
		return new INewSplineMoveTarget_UnionUnion
		{
			Type = INewSplineMoveTarget_Union.IPlayerNewSplineMoveTarget,
			Value = _iplayernewsplinemovetarget
		};
	}

	public INpcNewSplineMoveTargetT AsINpcNewSplineMoveTarget()
	{
		return As<INpcNewSplineMoveTargetT>();
	}

	public static INewSplineMoveTarget_UnionUnion FromINpcNewSplineMoveTarget(INpcNewSplineMoveTargetT _inpcnewsplinemovetarget)
	{
		return new INewSplineMoveTarget_UnionUnion
		{
			Type = INewSplineMoveTarget_Union.INpcNewSplineMoveTarget,
			Value = _inpcnewsplinemovetarget
		};
	}

	public ISceneItemNewSplineMoveTargetT AsISceneItemNewSplineMoveTarget()
	{
		return As<ISceneItemNewSplineMoveTargetT>();
	}

	public static INewSplineMoveTarget_UnionUnion FromISceneItemNewSplineMoveTarget(ISceneItemNewSplineMoveTargetT _isceneitemnewsplinemovetarget)
	{
		return new INewSplineMoveTarget_UnionUnion
		{
			Type = INewSplineMoveTarget_Union.ISceneItemNewSplineMoveTarget,
			Value = _isceneitemnewsplinemovetarget
		};
	}

	public IVehicleNewSplineMoveTargetT AsIVehicleNewSplineMoveTarget()
	{
		return As<IVehicleNewSplineMoveTargetT>();
	}

	public static INewSplineMoveTarget_UnionUnion FromIVehicleNewSplineMoveTarget(IVehicleNewSplineMoveTargetT _ivehiclenewsplinemovetarget)
	{
		return new INewSplineMoveTarget_UnionUnion
		{
			Type = INewSplineMoveTarget_Union.IVehicleNewSplineMoveTarget,
			Value = _ivehiclenewsplinemovetarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, INewSplineMoveTarget_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			INewSplineMoveTarget_Union.INewSplineMoveTarget => INewSplineMoveTarget.Pack(builder, _o.AsINewSplineMoveTarget()).Value, 
			INewSplineMoveTarget_Union.IPlayerNewSplineMoveTarget => IPlayerNewSplineMoveTarget.Pack(builder, _o.AsIPlayerNewSplineMoveTarget()).Value, 
			INewSplineMoveTarget_Union.INpcNewSplineMoveTarget => INpcNewSplineMoveTarget.Pack(builder, _o.AsINpcNewSplineMoveTarget()).Value, 
			INewSplineMoveTarget_Union.ISceneItemNewSplineMoveTarget => ISceneItemNewSplineMoveTarget.Pack(builder, _o.AsISceneItemNewSplineMoveTarget()).Value, 
			INewSplineMoveTarget_Union.IVehicleNewSplineMoveTarget => IVehicleNewSplineMoveTarget.Pack(builder, _o.AsIVehicleNewSplineMoveTarget()).Value, 
			_ => 0, 
		};
	}
}
