using System.Collections.Generic;

public class MapTravelAreaData
{
	public int AreaId { get; }

	public HashSet<int> TravelTaskIdSet { get; } = new HashSet<int>();

	public HashSet<int> PhantomTaskIdSet { get; } = new HashSet<int>();

	public bool IsUnlock { get; set; }

	public MapTravelAreaData(int areaId)
	{
		AreaId = areaId;
	}
}
