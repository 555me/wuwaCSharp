namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFishingBoatVehicleT
{
	public ETargetVehicle Type { get; set; }

	public IFishingBoatVehicleT()
	{
		Type = ETargetVehicle.Current;
	}
}
