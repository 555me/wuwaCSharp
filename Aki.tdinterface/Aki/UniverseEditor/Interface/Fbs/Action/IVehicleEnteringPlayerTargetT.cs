namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVehicleEnteringPlayerTargetT
{
	public EVehicleEnteringTarget Type { get; set; }

	public int TargetVehicle { get; set; }

	public byte NullMask { get; set; }

	public IVehicleEnteringPlayerTargetT()
	{
		Type = EVehicleEnteringTarget.Player;
		TargetVehicle = 0;
		NullMask = 0;
	}
}
