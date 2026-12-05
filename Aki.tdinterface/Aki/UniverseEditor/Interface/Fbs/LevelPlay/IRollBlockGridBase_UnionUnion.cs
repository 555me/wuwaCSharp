using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockGridBase_UnionUnion
{
	public IRollBlockGridBase_Union Type { get; set; }

	public object Value { get; set; }

	public IRollBlockGridBase_UnionUnion()
	{
		Type = IRollBlockGridBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRollBlockGridBaseT AsIRollBlockGridBase()
	{
		return As<IRollBlockGridBaseT>();
	}

	public static IRollBlockGridBase_UnionUnion FromIRollBlockGridBase(IRollBlockGridBaseT _irollblockgridbase)
	{
		return new IRollBlockGridBase_UnionUnion
		{
			Type = IRollBlockGridBase_Union.IRollBlockGridBase,
			Value = _irollblockgridbase
		};
	}

	public IRollBlockGridEmptyT AsIRollBlockGridEmpty()
	{
		return As<IRollBlockGridEmptyT>();
	}

	public static IRollBlockGridBase_UnionUnion FromIRollBlockGridEmpty(IRollBlockGridEmptyT _irollblockgridempty)
	{
		return new IRollBlockGridBase_UnionUnion
		{
			Type = IRollBlockGridBase_Union.IRollBlockGridEmpty,
			Value = _irollblockgridempty
		};
	}

	public IRollBlockGridFloorT AsIRollBlockGridFloor()
	{
		return As<IRollBlockGridFloorT>();
	}

	public static IRollBlockGridBase_UnionUnion FromIRollBlockGridFloor(IRollBlockGridFloorT _irollblockgridfloor)
	{
		return new IRollBlockGridBase_UnionUnion
		{
			Type = IRollBlockGridBase_Union.IRollBlockGridFloor,
			Value = _irollblockgridfloor
		};
	}

	public IRollBlockGridGoalT AsIRollBlockGridGoal()
	{
		return As<IRollBlockGridGoalT>();
	}

	public static IRollBlockGridBase_UnionUnion FromIRollBlockGridGoal(IRollBlockGridGoalT _irollblockgridgoal)
	{
		return new IRollBlockGridBase_UnionUnion
		{
			Type = IRollBlockGridBase_Union.IRollBlockGridGoal,
			Value = _irollblockgridgoal
		};
	}

	public IRollBlockGridLinkGoalT AsIRollBlockGridLinkGoal()
	{
		return As<IRollBlockGridLinkGoalT>();
	}

	public static IRollBlockGridBase_UnionUnion FromIRollBlockGridLinkGoal(IRollBlockGridLinkGoalT _irollblockgridlinkgoal)
	{
		return new IRollBlockGridBase_UnionUnion
		{
			Type = IRollBlockGridBase_Union.IRollBlockGridLinkGoal,
			Value = _irollblockgridlinkgoal
		};
	}

	public IRollBlockGridJumpFloorT AsIRollBlockGridJumpFloor()
	{
		return As<IRollBlockGridJumpFloorT>();
	}

	public static IRollBlockGridBase_UnionUnion FromIRollBlockGridJumpFloor(IRollBlockGridJumpFloorT _irollblockgridjumpfloor)
	{
		return new IRollBlockGridBase_UnionUnion
		{
			Type = IRollBlockGridBase_Union.IRollBlockGridJumpFloor,
			Value = _irollblockgridjumpfloor
		};
	}

	public IRollBlockGridFallFloorT AsIRollBlockGridFallFloor()
	{
		return As<IRollBlockGridFallFloorT>();
	}

	public static IRollBlockGridBase_UnionUnion FromIRollBlockGridFallFloor(IRollBlockGridFallFloorT _irollblockgridfallfloor)
	{
		return new IRollBlockGridBase_UnionUnion
		{
			Type = IRollBlockGridBase_Union.IRollBlockGridFallFloor,
			Value = _irollblockgridfallfloor
		};
	}

	public IRollBlockGridBreakTriggerT AsIRollBlockGridBreakTrigger()
	{
		return As<IRollBlockGridBreakTriggerT>();
	}

	public static IRollBlockGridBase_UnionUnion FromIRollBlockGridBreakTrigger(IRollBlockGridBreakTriggerT _irollblockgridbreaktrigger)
	{
		return new IRollBlockGridBase_UnionUnion
		{
			Type = IRollBlockGridBase_Union.IRollBlockGridBreakTrigger,
			Value = _irollblockgridbreaktrigger
		};
	}

	public IRollBlockGridQuantumT AsIRollBlockGridQuantum()
	{
		return As<IRollBlockGridQuantumT>();
	}

	public static IRollBlockGridBase_UnionUnion FromIRollBlockGridQuantum(IRollBlockGridQuantumT _irollblockgridquantum)
	{
		return new IRollBlockGridBase_UnionUnion
		{
			Type = IRollBlockGridBase_Union.IRollBlockGridQuantum,
			Value = _irollblockgridquantum
		};
	}

	public IRollBlockGridLaserT AsIRollBlockGridLaser()
	{
		return As<IRollBlockGridLaserT>();
	}

	public static IRollBlockGridBase_UnionUnion FromIRollBlockGridLaser(IRollBlockGridLaserT _irollblockgridlaser)
	{
		return new IRollBlockGridBase_UnionUnion
		{
			Type = IRollBlockGridBase_Union.IRollBlockGridLaser,
			Value = _irollblockgridlaser
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRollBlockGridBase_UnionUnion _o)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRollBlockGridBase_Union.IRollBlockGridBase => IRollBlockGridBase.Pack(builder, _o.AsIRollBlockGridBase()).Value, 
			IRollBlockGridBase_Union.IRollBlockGridEmpty => IRollBlockGridEmpty.Pack(builder, _o.AsIRollBlockGridEmpty()).Value, 
			IRollBlockGridBase_Union.IRollBlockGridFloor => IRollBlockGridFloor.Pack(builder, _o.AsIRollBlockGridFloor()).Value, 
			IRollBlockGridBase_Union.IRollBlockGridGoal => IRollBlockGridGoal.Pack(builder, _o.AsIRollBlockGridGoal()).Value, 
			IRollBlockGridBase_Union.IRollBlockGridLinkGoal => IRollBlockGridLinkGoal.Pack(builder, _o.AsIRollBlockGridLinkGoal()).Value, 
			IRollBlockGridBase_Union.IRollBlockGridJumpFloor => IRollBlockGridJumpFloor.Pack(builder, _o.AsIRollBlockGridJumpFloor()).Value, 
			IRollBlockGridBase_Union.IRollBlockGridFallFloor => IRollBlockGridFallFloor.Pack(builder, _o.AsIRollBlockGridFallFloor()).Value, 
			IRollBlockGridBase_Union.IRollBlockGridBreakTrigger => IRollBlockGridBreakTrigger.Pack(builder, _o.AsIRollBlockGridBreakTrigger()).Value, 
			IRollBlockGridBase_Union.IRollBlockGridQuantum => IRollBlockGridQuantum.Pack(builder, _o.AsIRollBlockGridQuantum()).Value, 
			IRollBlockGridBase_Union.IRollBlockGridLaser => IRollBlockGridLaser.Pack(builder, _o.AsIRollBlockGridLaser()).Value, 
			_ => 0, 
		};
	}
}
