namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IExitVehicleLaunchT
{
	public EExitVehicleType Type { get; set; }

	public IExitVehicleLaunchT()
	{
		Type = EExitVehicleType.Launch;
	}
}
