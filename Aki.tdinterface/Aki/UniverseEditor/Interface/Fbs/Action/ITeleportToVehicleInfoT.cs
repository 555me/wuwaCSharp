using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportToVehicleInfoT
{
	public EVehicleType Type { get; set; }

	public ITeleportToVehicleInfoT()
	{
		Type = EVehicleType.Gongduola;
	}
}
