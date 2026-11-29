using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFreeAngleTurntableT
{
	public EControllerType Type { get; set; }

	public int RotationSpeed { get; set; }

	public List<IFreeAngleItemT> ItemConfig { get; set; }

	public int IntervalAngle { get; set; }

	public IFreeAngleTurntableT()
	{
		Type = EControllerType.FreeAngle;
		RotationSpeed = 0;
		ItemConfig = null;
		IntervalAngle = 0;
	}
}
