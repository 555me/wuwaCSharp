using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IPointAkEvent_SetValue
{
	public EAkEventType Type;

	public List<int>? PointIds;

	public bool? UseListenerCone;

	public bool? EnableOcclusion;
}
