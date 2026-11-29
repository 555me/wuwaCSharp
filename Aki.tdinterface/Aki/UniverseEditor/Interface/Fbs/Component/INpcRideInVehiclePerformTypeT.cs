using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcRideInVehiclePerformTypeT
{
	public EVehicleType Type { get; set; }

	public string Montage { get; set; }

	public INpcRideInVehiclePerformTypeT()
	{
		Type = EVehicleType.Gongduola;
		Montage = null;
	}
}
