using System.Collections.Generic;

namespace CSharpScript.Game.Module.WorldMap;

public class AreaExploreInfoData : IAreaExploreInfoData
{
	public int AreaId { get; set; }

	public List<IOneExploreItemData> ExploreProgress { get; set; } = new List<IOneExploreItemData>();

	public float ExplorePercent { get; set; }
}
