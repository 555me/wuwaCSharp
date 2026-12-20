using System.Collections.Generic;

namespace Aki.Game.Game.Module.Activity.ActivityContent.Archipelago;

public class ArchipelagoAreaData
{
	public int AreaId;

	public HashSet<int> TravelTaskIdSet = new HashSet<int>();

	public bool IsUnlock;

	public ArchipelagoAreaData(int areaId)
	{
		AreaId = areaId;
	}
}
