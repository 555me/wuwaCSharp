namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IExitVehicleSeatStandUpT
{
	public EExitVehicleType Type { get; set; }

	public IExitVehicleSeatStandUpT()
	{
		Type = EExitVehicleType.Launch;
	}
}
