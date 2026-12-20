using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ITalkOptionFocusPerformance_SetValue
{
	public float CooldownTime;

	public ICameraTransitionFromCurrent? CameraMotion;

	public List<IActorLookAt>? ActorLookAtArray;
}
