namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IExitVehicleStandUpT
{
	public EExitVehicleType Type { get; set; }

	public IExitVehicleStandUpT()
	{
		Type = EExitVehicleType.Launch;
	}
}
