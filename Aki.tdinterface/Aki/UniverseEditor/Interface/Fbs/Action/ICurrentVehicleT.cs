namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICurrentVehicleT
{
	public ETargetVehicle Type { get; set; }

	public ICurrentVehicleT()
	{
		Type = ETargetVehicle.Current;
	}
}
