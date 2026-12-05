using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IVehicleComponentT
{
	public bool Disabled { get; set; }

	public string Config { get; set; }

	public IVehicleTypedMotorConfigT VehicleTypedConfig { get; set; }

	public List<int> VehicleBornTag { get; set; }

	public List<int> VehicleRiddenTag { get; set; }

	public List<int> RoleRiddingTag { get; set; }

	public IPassengerTeleportConfigT TeleportPlayersWhenDestroyed { get; set; }

	public List<TVehicleFeatureUnion> VehicleFeatures { get; set; }

	public EVehicleSeatCount SeatCount { get; set; }

	public EVehicleSeat DriverSeat { get; set; }

	public List<IVehiclePassengerConfigT> DefaultPassengers { get; set; }

	public byte NullMask { get; set; }

	public IVehicleComponentT()
	{
		Disabled = false;
		Config = null;
		VehicleTypedConfig = null;
		VehicleBornTag = null;
		VehicleRiddenTag = null;
		RoleRiddingTag = null;
		TeleportPlayersWhenDestroyed = null;
		VehicleFeatures = null;
		SeatCount = EVehicleSeatCount.None;
		DriverSeat = EVehicleSeat.Seat0;
		DefaultPassengers = null;
		NullMask = 0;
	}
}
