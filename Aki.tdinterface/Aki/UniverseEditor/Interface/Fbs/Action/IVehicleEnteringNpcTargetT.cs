namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVehicleEnteringNpcTargetT
{
	public EVehicleEnteringTarget Type { get; set; }

	public int TargetVehicle { get; set; }

	public int TargetNpc { get; set; }

	public byte NullMask { get; set; }

	public IVehicleEnteringNpcTargetT()
	{
		Type = EVehicleEnteringTarget.Player;
		TargetVehicle = 0;
		TargetNpc = 0;
		NullMask = 0;
	}
}
