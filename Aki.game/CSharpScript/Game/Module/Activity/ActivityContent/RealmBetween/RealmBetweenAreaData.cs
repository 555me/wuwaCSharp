using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public class RealmBetweenAreaData
{
	public int AreaId;

	public HashSet<int> TravelTaskIdSet = new HashSet<int>();

	public HashSet<int> PhantomTaskIdSet = new HashSet<int>();

	public bool IsUnlock;

	public RealmBetweenAreaData(int areaId)
	{
		AreaId = areaId;
	}
}
