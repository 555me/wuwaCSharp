using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportToAndEnterFishingBoatT
{
	public EVehicleType Type { get; set; }

	public ITeleportToAndEnterFishingBoatT()
	{
		Type = EVehicleType.Gongduola;
	}
}
