namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IVehiclePassengerConfigT
{
	public int PassengerNpc { get; set; }

	public int Seat { get; set; }

	public IVehiclePassengerConfigT()
	{
		PassengerNpc = 0;
		Seat = 0;
	}
}
