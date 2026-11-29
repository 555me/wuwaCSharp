using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public class FinalTravelTaskData
{
	public int Target = 1;

	public HashSet<int> FinishedIdSet = new HashSet<int>();

	public bool IsReceived;

	public int Current => FinishedIdSet.Count;

	public bool CanReceive()
	{
		if (IsReceived)
		{
			return false;
		}
		return Current == Target;
	}
}
