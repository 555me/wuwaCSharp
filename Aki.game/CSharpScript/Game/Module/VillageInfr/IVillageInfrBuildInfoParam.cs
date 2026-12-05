using System;

namespace CSharpScript.Game.Module.VillageInfr;

public interface IVillageInfrBuildInfoParam
{
	EVillageInfrSelectType SelectType { get; set; }

	int SelectId { get; set; }

	bool IsDelivery { get; set; }

	Action? CloseCb { get; set; }
}
