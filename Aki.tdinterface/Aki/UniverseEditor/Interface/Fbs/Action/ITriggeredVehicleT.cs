namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITriggeredVehicleT
{
	public ETargetVehicle Type { get; set; }

	public ITriggeredVehicleT()
	{
		Type = ETargetVehicle.Current;
	}
}
