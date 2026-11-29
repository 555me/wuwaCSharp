using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class TRollBlockGridUnion
{
	public TRollBlockGrid Type { get; set; }

	public object Value { get; set; }

	public TRollBlockGridUnion()
	{
		Type = TRollBlockGrid.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRollBlockGridBreakTriggerT AsIRollBlockGridBreakTrigger()
	{
		return As<IRollBlockGridBreakTriggerT>();
	}

	public static TRollBlockGridUnion FromIRollBlockGridBreakTrigger(IRollBlockGridBreakTriggerT _irollblockgridbreaktrigger)
	{
		return new TRollBlockGridUnion
		{
			Type = TRollBlockGrid.IRollBlockGridBreakTrigger,
			Value = _irollblockgridbreaktrigger
		};
	}

	public IRollBlockGridEmptyT AsIRollBlockGridEmpty()
	{
		return As<IRollBlockGridEmptyT>();
	}

	public static TRollBlockGridUnion FromIRollBlockGridEmpty(IRollBlockGridEmptyT _irollblockgridempty)
	{
		return new TRollBlockGridUnion
		{
			Type = TRollBlockGrid.IRollBlockGridEmpty,
			Value = _irollblockgridempty
		};
	}

	public IRollBlockGridFallFloorT AsIRollBlockGridFallFloor()
	{
		return As<IRollBlockGridFallFloorT>();
	}

	public static TRollBlockGridUnion FromIRollBlockGridFallFloor(IRollBlockGridFallFloorT _irollblockgridfallfloor)
	{
		return new TRollBlockGridUnion
		{
			Type = TRollBlockGrid.IRollBlockGridFallFloor,
			Value = _irollblockgridfallfloor
		};
	}

	public IRollBlockGridFloorT AsIRollBlockGridFloor()
	{
		return As<IRollBlockGridFloorT>();
	}

	public static TRollBlockGridUnion FromIRollBlockGridFloor(IRollBlockGridFloorT _irollblockgridfloor)
	{
		return new TRollBlockGridUnion
		{
			Type = TRollBlockGrid.IRollBlockGridFloor,
			Value = _irollblockgridfloor
		};
	}

	public IRollBlockGridGoalT AsIRollBlockGridGoal()
	{
		return As<IRollBlockGridGoalT>();
	}

	public static TRollBlockGridUnion FromIRollBlockGridGoal(IRollBlockGridGoalT _irollblockgridgoal)
	{
		return new TRollBlockGridUnion
		{
			Type = TRollBlockGrid.IRollBlockGridGoal,
			Value = _irollblockgridgoal
		};
	}

	public IRollBlockGridJumpFloorT AsIRollBlockGridJumpFloor()
	{
		return As<IRollBlockGridJumpFloorT>();
	}

	public static TRollBlockGridUnion FromIRollBlockGridJumpFloor(IRollBlockGridJumpFloorT _irollblockgridjumpfloor)
	{
		return new TRollBlockGridUnion
		{
			Type = TRollBlockGrid.IRollBlockGridJumpFloor,
			Value = _irollblockgridjumpfloor
		};
	}

	public IRollBlockGridLaserT AsIRollBlockGridLaser()
	{
		return As<IRollBlockGridLaserT>();
	}

	public static TRollBlockGridUnion FromIRollBlockGridLaser(IRollBlockGridLaserT _irollblockgridlaser)
	{
		return new TRollBlockGridUnion
		{
			Type = TRollBlockGrid.IRollBlockGridLaser,
			Value = _irollblockgridlaser
		};
	}

	public IRollBlockGridLinkGoalT AsIRollBlockGridLinkGoal()
	{
		return As<IRollBlockGridLinkGoalT>();
	}

	public static TRollBlockGridUnion FromIRollBlockGridLinkGoal(IRollBlockGridLinkGoalT _irollblockgridlinkgoal)
	{
		return new TRollBlockGridUnion
		{
			Type = TRollBlockGrid.IRollBlockGridLinkGoal,
			Value = _irollblockgridlinkgoal
		};
	}

	public IRollBlockGridQuantumT AsIRollBlockGridQuantum()
	{
		return As<IRollBlockGridQuantumT>();
	}

	public static TRollBlockGridUnion FromIRollBlockGridQuantum(IRollBlockGridQuantumT _irollblockgridquantum)
	{
		return new TRollBlockGridUnion
		{
			Type = TRollBlockGrid.IRollBlockGridQuantum,
			Value = _irollblockgridquantum
		};
	}

	public static int Pack(FlatBufferBuilder builder, TRollBlockGridUnion _o)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TRollBlockGrid.IRollBlockGridBreakTrigger => IRollBlockGridBreakTrigger.Pack(builder, _o.AsIRollBlockGridBreakTrigger()).Value, 
			TRollBlockGrid.IRollBlockGridEmpty => IRollBlockGridEmpty.Pack(builder, _o.AsIRollBlockGridEmpty()).Value, 
			TRollBlockGrid.IRollBlockGridFallFloor => IRollBlockGridFallFloor.Pack(builder, _o.AsIRollBlockGridFallFloor()).Value, 
			TRollBlockGrid.IRollBlockGridFloor => IRollBlockGridFloor.Pack(builder, _o.AsIRollBlockGridFloor()).Value, 
			TRollBlockGrid.IRollBlockGridGoal => IRollBlockGridGoal.Pack(builder, _o.AsIRollBlockGridGoal()).Value, 
			TRollBlockGrid.IRollBlockGridJumpFloor => IRollBlockGridJumpFloor.Pack(builder, _o.AsIRollBlockGridJumpFloor()).Value, 
			TRollBlockGrid.IRollBlockGridLaser => IRollBlockGridLaser.Pack(builder, _o.AsIRollBlockGridLaser()).Value, 
			TRollBlockGrid.IRollBlockGridLinkGoal => IRollBlockGridLinkGoal.Pack(builder, _o.AsIRollBlockGridLinkGoal()).Value, 
			TRollBlockGrid.IRollBlockGridQuantum => IRollBlockGridQuantum.Pack(builder, _o.AsIRollBlockGridQuantum()).Value, 
			_ => 0, 
		};
	}
}
