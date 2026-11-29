using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVehicleEnterT
{
	public TVehicleEnteringTargetUnion EnteringTarget { get; set; }

	public TTargetVehicleUnion VehicleTarget { get; set; }

	public EVehicleSeat Seat { get; set; }

	public bool ForceExitLastVehicle { get; set; }

	public byte NullMask { get; set; }

	public IVehicleEnterT()
	{
		EnteringTarget = null;
		VehicleTarget = null;
		Seat = EVehicleSeat.Seat0;
		ForceExitLastVehicle = false;
		NullMask = 0;
	}
}
