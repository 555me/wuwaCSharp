namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IExitVehicleTypeT
{
	public EExitVehicleType Type { get; set; }

	public IExitVehicleTypeT()
	{
		Type = EExitVehicleType.Launch;
	}
}
