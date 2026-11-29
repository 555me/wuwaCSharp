using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcRideLiftLeaveOnArrivalMoveT
{
	public EPasserbyNpcLiftMoveType Type { get; set; }

	public int LiftEntityId { get; set; }

	public IPasserbyNpcLiftStopExitTimingT ExitTiming { get; set; }

	public List<IPasserbyNpcFloorSplineT> FloorSplines { get; set; }

	public IPasserbyNpcRideLiftLeaveOnArrivalMoveT()
	{
		Type = EPasserbyNpcLiftMoveType.RideLiftLeaveOnArrival;
		LiftEntityId = 0;
		ExitTiming = null;
		FloorSplines = null;
	}
}
