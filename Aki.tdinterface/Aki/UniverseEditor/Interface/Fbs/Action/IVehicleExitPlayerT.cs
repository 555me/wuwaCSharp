namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVehicleExitPlayerT
{
	public bool DestroyVehicle { get; set; }

	public TExitVehicleTypeUnion ExitType { get; set; }

	public byte NullMask { get; set; }

	public IVehicleExitPlayerT()
	{
		DestroyVehicle = false;
		ExitType = null;
		NullMask = 0;
	}
}
