using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

public class RoadBookAreaData
{
	public int AreaId;

	public HashSet<int> TravelTaskIdSet = new HashSet<int>();

	public HashSet<int> PhantomTaskIdSet = new HashSet<int>();

	public bool IsUnlock;

	public RoadBookAreaData(int areaId)
	{
		AreaId = areaId;
	}
}
