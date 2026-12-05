using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISpeedEffectConfigT
{
	public float MinVehicleSpeed { get; set; }

	public float MaxVehicleSpeed { get; set; }

	public List<long> GameplayCueIds { get; set; }

	public ISpeedEffectConfigT()
	{
		MinVehicleSpeed = 0f;
		MaxVehicleSpeed = 0f;
		GameplayCueIds = null;
	}
}
