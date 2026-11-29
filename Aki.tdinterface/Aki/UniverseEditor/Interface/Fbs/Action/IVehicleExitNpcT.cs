namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVehicleExitNpcT
{
	public int TargetNpc { get; set; }

	public TExitVehicleTypeUnion ExitType { get; set; }

	public IVehicleExitNpcT()
	{
		TargetNpc = 0;
		ExitType = null;
	}
}
