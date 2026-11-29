using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TNewSplineMoveTargetUnion
{
	public TNewSplineMoveTarget Type { get; set; }

	public object Value { get; set; }

	public TNewSplineMoveTargetUnion()
	{
		Type = TNewSplineMoveTarget.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INpcNewSplineMoveTargetT AsINpcNewSplineMoveTarget()
	{
		return As<INpcNewSplineMoveTargetT>();
	}

	public static TNewSplineMoveTargetUnion FromINpcNewSplineMoveTarget(INpcNewSplineMoveTargetT _inpcnewsplinemovetarget)
	{
		return new TNewSplineMoveTargetUnion
		{
			Type = TNewSplineMoveTarget.INpcNewSplineMoveTarget,
			Value = _inpcnewsplinemovetarget
		};
	}

	public IPlayerNewSplineMoveTargetT AsIPlayerNewSplineMoveTarget()
	{
		return As<IPlayerNewSplineMoveTargetT>();
	}

	public static TNewSplineMoveTargetUnion FromIPlayerNewSplineMoveTarget(IPlayerNewSplineMoveTargetT _iplayernewsplinemovetarget)
	{
		return new TNewSplineMoveTargetUnion
		{
			Type = TNewSplineMoveTarget.IPlayerNewSplineMoveTarget,
			Value = _iplayernewsplinemovetarget
		};
	}

	public ISceneItemNewSplineMoveTargetT AsISceneItemNewSplineMoveTarget()
	{
		return As<ISceneItemNewSplineMoveTargetT>();
	}

	public static TNewSplineMoveTargetUnion FromISceneItemNewSplineMoveTarget(ISceneItemNewSplineMoveTargetT _isceneitemnewsplinemovetarget)
	{
		return new TNewSplineMoveTargetUnion
		{
			Type = TNewSplineMoveTarget.ISceneItemNewSplineMoveTarget,
			Value = _isceneitemnewsplinemovetarget
		};
	}

	public IVehicleNewSplineMoveTargetT AsIVehicleNewSplineMoveTarget()
	{
		return As<IVehicleNewSplineMoveTargetT>();
	}

	public static TNewSplineMoveTargetUnion FromIVehicleNewSplineMoveTarget(IVehicleNewSplineMoveTargetT _ivehiclenewsplinemovetarget)
	{
		return new TNewSplineMoveTargetUnion
		{
			Type = TNewSplineMoveTarget.IVehicleNewSplineMoveTarget,
			Value = _ivehiclenewsplinemovetarget
		};
	}

	public static int Pack(FlatBufferBuilder builder, TNewSplineMoveTargetUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TNewSplineMoveTarget.INpcNewSplineMoveTarget => INpcNewSplineMoveTarget.Pack(builder, _o.AsINpcNewSplineMoveTarget()).Value, 
			TNewSplineMoveTarget.IPlayerNewSplineMoveTarget => IPlayerNewSplineMoveTarget.Pack(builder, _o.AsIPlayerNewSplineMoveTarget()).Value, 
			TNewSplineMoveTarget.ISceneItemNewSplineMoveTarget => ISceneItemNewSplineMoveTarget.Pack(builder, _o.AsISceneItemNewSplineMoveTarget()).Value, 
			TNewSplineMoveTarget.IVehicleNewSplineMoveTarget => IVehicleNewSplineMoveTarget.Pack(builder, _o.AsIVehicleNewSplineMoveTarget()).Value, 
			_ => 0, 
		};
	}
}
