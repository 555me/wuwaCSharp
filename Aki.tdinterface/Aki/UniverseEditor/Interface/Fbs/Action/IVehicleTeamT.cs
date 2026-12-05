namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVehicleTeamT
{
	public ETargetVehicle Type { get; set; }

	public int TeamId { get; set; }

	public IVehicleTeamT()
	{
		Type = ETargetVehicle.Current;
		TeamId = 0;
	}
}
