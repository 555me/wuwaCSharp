namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITargetVehicleT
{
	public ETargetVehicle Type { get; set; }

	public ITargetVehicleT()
	{
		Type = ETargetVehicle.Current;
	}
}
