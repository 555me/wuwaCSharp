using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IRotateLimitedByAxis_SetValue
{
	public ERotateSceneItemType Type;

	public List<ILimitedRotateAxisConfig>? Axes;

	public bool? StopOnCollision;
}
