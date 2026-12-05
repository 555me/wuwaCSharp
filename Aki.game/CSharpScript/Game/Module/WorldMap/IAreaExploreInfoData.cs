using System.Collections.Generic;

namespace CSharpScript.Game.Module.WorldMap;

public interface IAreaExploreInfoData
{
	int AreaId { get; set; }

	List<IOneExploreItemData> ExploreProgress { get; set; }

	float ExplorePercent { get; set; }
}
