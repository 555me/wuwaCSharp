using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IMoveLimitedByDirection_SetValue
{
	public EMoveSceneItemType Type;

	public List<ILimitedMoveDirectionConfig>? Directions;

	public bool? StopOnCollision;
}
