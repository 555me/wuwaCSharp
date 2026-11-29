using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IEntityTrackControl_SetValue
{
	public ETrackControlMode Type;

	public int EntityId;

	public List<IEntityTrackControlPoint> ControlPoints;
}
