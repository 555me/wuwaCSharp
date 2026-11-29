using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class FollowShooterComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public string Config;

	public IFollowShooterJellyFishConfig? TypeConfig;

	public List<IEntityCategory>? LockableCategories;
}
