using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcRideLiftLeaveOnArrivalMove : IPasserbyNpcLiftMoveBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IPasserbyNpcRideLiftLeaveOnArrivalMove? FbInstance;

	protected new IPasserbyNpcRideLiftLeaveOnArrivalMove_SetValue? PocoInterface;

	private IPasserbyNpcLiftStopExitTiming _ExitTimingCache;

	private bool _ExitTimingInited;

	private List<IPasserbyNpcFloorSpline> _FloorSplinesCache;

	private bool _FloorSplinesInited;

	public override EPasserbyNpcLiftMoveType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPasserbyNpcLiftMoveType.RideLiftLeaveOnArrival;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int LiftEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LiftEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.LiftEntityId;
		}
		set
		{
			GetOrCreatePoco().LiftEntityId = value;
		}
	}

	public virtual IPasserbyNpcLiftStopExitTiming ExitTiming
	{
		get
		{
			if (_ExitTimingInited)
			{
				return _ExitTimingCache;
			}
			_ExitTimingInited = true;
			if (FbInstance != null)
			{
				_ExitTimingCache = IPasserbyNpcLiftStopExitTiming.Create(FbInstance.ExitTiming);
			}
			else
			{
				_ExitTimingCache = PocoInterface?.ExitTiming;
			}
			return _ExitTimingCache;
		}
		set
		{
			GetOrCreatePoco().ExitTiming = value;
			_ExitTimingInited = false;
		}
	}

	public virtual List<IPasserbyNpcFloorSpline> FloorSplines
	{
		get
		{
			if (_FloorSplinesInited)
			{
				return _FloorSplinesCache;
			}
			_FloorSplinesInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IPasserbyNpcFloorSpline> floorSplines = FbInstance.FloorSplines;
				if (floorSplines != null)
				{
					_FloorSplinesCache = new List<IPasserbyNpcFloorSpline>(floorSplines.Count);
					for (int i = 0; i < floorSplines.Count; i++)
					{
						_FloorSplinesCache.Add(IPasserbyNpcFloorSpline.Create(floorSplines[i]));
					}
				}
			}
			else
			{
				_FloorSplinesCache = PocoInterface?.FloorSplines;
			}
			return _FloorSplinesCache;
		}
		set
		{
			GetOrCreatePoco().FloorSplines = value;
			_FloorSplinesInited = false;
		}
	}

	private IPasserbyNpcRideLiftLeaveOnArrivalMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcRideLiftLeaveOnArrivalMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcRideLiftLeaveOnArrivalMove_SetValue());
	}

	public static IPasserbyNpcRideLiftLeaveOnArrivalMove Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcRideLiftLeaveOnArrivalMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcRideLiftLeaveOnArrivalMove
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcRideLiftLeaveOnArrivalMove CreateFromSetValue(IPasserbyNpcRideLiftLeaveOnArrivalMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcRideLiftLeaveOnArrivalMove
		{
			PocoInterface = value
		};
	}

	public new IPasserbyNpcRideLiftLeaveOnArrivalMove_SetValue ToSetValue()
	{
		return new IPasserbyNpcRideLiftLeaveOnArrivalMove_SetValue
		{
			Type = Type,
			LiftEntityId = LiftEntityId,
			ExitTiming = ExitTiming,
			FloorSplines = FloorSplines
		};
	}
}
