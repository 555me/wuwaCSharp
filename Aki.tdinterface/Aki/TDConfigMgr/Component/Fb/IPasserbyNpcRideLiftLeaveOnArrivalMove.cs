using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcRideLiftLeaveOnArrivalMove : IPasserbyNpcLiftMoveBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcRideLiftLeaveOnArrivalMove Instance;

	private IPasserbyNpcLiftStopExitTiming? _ExitTimingCache;

	private bool _ExitTimingInited;

	private List<IPasserbyNpcFloorSpline> _FloorSplinesCache;

	private bool _FloorSplinesInited;

	public override EPasserbyNpcLiftMoveType Type => (EPasserbyNpcLiftMoveType)Instance.Type;

	public virtual int LiftEntityId => Instance.LiftEntityId;

	public virtual IPasserbyNpcLiftStopExitTiming ExitTiming
	{
		get
		{
			if (_ExitTimingInited)
			{
				return _ExitTimingCache;
			}
			_ExitTimingInited = true;
			_ExitTimingCache = IPasserbyNpcLiftStopExitTiming.Create(Instance.ExitTiming);
			return _ExitTimingCache;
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
			int floorSplinesLength = Instance.FloorSplinesLength;
			_FloorSplinesCache = new List<IPasserbyNpcFloorSpline>(floorSplinesLength);
			for (int i = 0; i < floorSplinesLength; i++)
			{
				_FloorSplinesCache.Add(IPasserbyNpcFloorSpline.Create(Instance.FloorSplines(i)));
			}
			return _FloorSplinesCache;
		}
	}

	public static IPasserbyNpcRideLiftLeaveOnArrivalMove Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcRideLiftLeaveOnArrivalMove? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcRideLiftLeaveOnArrivalMove
		{
			Instance = instance.Value
		};
	}
}
