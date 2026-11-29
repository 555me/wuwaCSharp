using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class GravityFlipComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public List<IGravityFlipConfig> Config;

	public EGravityFlipType DefaultGravity;
}
