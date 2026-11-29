using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFixedAngleTurntableT
{
	public EControllerType Type { get; set; }

	public int RotationSpeed { get; set; }

	public List<IFixedAngleItemT> ItemConfig { get; set; }

	public IFixedAngleTurntableT()
	{
		Type = EControllerType.FreeAngle;
		RotationSpeed = 0;
		ItemConfig = null;
	}
}
