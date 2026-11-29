using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class OpenQuickHackSystem_SetValue
{
	public int DeviceId;

	public List<int>? Entities;

	public IOpenQuickHackCameraConfig? CameraConfig;
}
