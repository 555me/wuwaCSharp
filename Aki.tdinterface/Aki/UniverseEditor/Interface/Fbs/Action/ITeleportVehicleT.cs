using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportVehicleT
{
	public TTargetVehicleUnion TargetVehicle { get; set; }

	public IVectorInfoT Pos { get; set; }

	public IVectorInfoT Rot { get; set; }

	public int AppointedDock { get; set; }

	public bool IsTeleportNoLoading { get; set; }

	public TTeleportTransitionOptionUnion TransitionOption { get; set; }

	public byte NullMask { get; set; }

	public ITeleportVehicleT()
	{
		TargetVehicle = null;
		Pos = null;
		Rot = null;
		AppointedDock = 0;
		IsTeleportNoLoading = false;
		TransitionOption = null;
		NullMask = 0;
	}
}
