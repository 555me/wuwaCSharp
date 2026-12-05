using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPassengerTeleportConfigT
{
	public IPosAT PosA { get; set; }

	public IPassengerTeleportConfigT()
	{
		PosA = null;
	}
}
