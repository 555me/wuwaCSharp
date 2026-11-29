using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IPetalGrabRoleMotionInteract_SetValue
{
	public ERoleMotionInteractType Type;

	public EPetalGrabHandType HandOption;

	public PosAndRot? GrabPointOffset;

	public List<IPetalGrabEvent>? GrabEvents;

	public int? NextPointEntityId;

	public int? FlightSplineId;

	public ISplineMovePattern? FlightSplineMovePattern;
}
