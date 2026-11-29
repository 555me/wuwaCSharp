using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMovementPerformConfigT
{
	public List<IVehicleMontagePlayConfigT> VehicleMontagePlayConfigs { get; set; }

	public List<ISpeedEffectConfigT> PlayerSpeedEffectConfigs { get; set; }

	public byte NullMask { get; set; }

	public IMovementPerformConfigT()
	{
		VehicleMontagePlayConfigs = null;
		PlayerSpeedEffectConfigs = null;
		NullMask = 0;
	}
}
