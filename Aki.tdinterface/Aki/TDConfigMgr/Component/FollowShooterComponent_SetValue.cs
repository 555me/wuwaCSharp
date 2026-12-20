using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class FollowShooterComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public string Config;

	public IFollowShooterConfig? TypeConfig;

	public List<IEntityCategory>? LockableCategories;
}
