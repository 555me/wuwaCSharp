using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientTeleportVehicleT
{
	public TTargetVehicleUnion TargetVehicle { get; set; }

	public IVectorInfoT Pos { get; set; }

	public IVectorInfoT Rot { get; set; }

	public IClientTeleportVehicleT()
	{
		TargetVehicle = null;
		Pos = null;
		Rot = null;
	}
}
