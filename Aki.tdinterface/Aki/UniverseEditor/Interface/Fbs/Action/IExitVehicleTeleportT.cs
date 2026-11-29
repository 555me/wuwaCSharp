using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IExitVehicleTeleportT
{
	public EExitVehicleType Type { get; set; }

	public IVectorInfoT Pos { get; set; }

	public IVectorInfoT Rot { get; set; }

	public IExitVehicleTeleportT()
	{
		Type = EExitVehicleType.Launch;
		Pos = null;
		Rot = null;
	}
}
