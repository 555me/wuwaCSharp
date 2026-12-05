namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISelfVehicleT
{
	public ETargetVehicle Type { get; set; }

	public ISelfVehicleT()
	{
		Type = ETargetVehicle.Current;
	}
}
