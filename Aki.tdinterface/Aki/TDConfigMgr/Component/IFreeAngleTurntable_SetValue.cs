using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IFreeAngleTurntable_SetValue
{
	public EControllerType Type;

	public int RotationSpeed;

	public List<IFreeAngleItem> ItemConfig;

	public int IntervalAngle;
}
