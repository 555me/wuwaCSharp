using System;

namespace CSharpScript.Game.Module.VillageInfr;

public class VillageInfrBuildInfoParam : IVillageInfrBuildInfoParam
{
	public EVillageInfrSelectType SelectType { get; set; }

	public int SelectId { get; set; }

	public bool IsDelivery { get; set; }

	public Action? CloseCb { get; set; }
}
