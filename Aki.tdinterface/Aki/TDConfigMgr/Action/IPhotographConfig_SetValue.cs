using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IPhotographConfig_SetValue
{
	public List<int>? PhotoTargets;

	public IPhotographPlayerPerform? PlayerPerform;

	public IPhotographCameraParams? CameraParams;
}
