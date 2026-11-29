using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcRideLiftLeaveOnArrivalMove_SetValue
{
	public EPasserbyNpcLiftMoveType Type;

	public int LiftEntityId;

	public IPasserbyNpcLiftStopExitTiming ExitTiming;

	public List<IPasserbyNpcFloorSpline> FloorSplines;
}
