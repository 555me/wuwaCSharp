using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRecallFishingBoatT
{
	public EVehicleType Type { get; set; }

	public IRecallFishingBoatT()
	{
		Type = EVehicleType.Gongduola;
	}
}
