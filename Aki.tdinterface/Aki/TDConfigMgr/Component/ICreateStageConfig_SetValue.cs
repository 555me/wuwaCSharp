using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class ICreateStageConfig_SetValue
{
	public float? PerformDuration;

	public ICreateBulletConfig? BulletConfig;

	public List<ActionInfo>? Actions;
}
