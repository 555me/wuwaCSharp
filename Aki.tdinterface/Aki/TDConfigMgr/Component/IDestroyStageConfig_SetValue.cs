using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IDestroyStageConfig_SetValue
{
	public float? PerformDuration;

	public long? BulletId;

	public List<ActionInfo>? Actions;
}
