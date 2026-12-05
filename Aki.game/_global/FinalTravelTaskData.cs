using System.Collections.Generic;

public class FinalTravelTaskData
{
	public int Current => FinishedIdSet.Count;

	public int Target { get; set; } = 1;

	public HashSet<int> FinishedIdSet { get; } = new HashSet<int>();

	public bool IsReceived { get; set; }

	public bool CanReceive()
	{
		if (IsReceived)
		{
			return false;
		}
		return Current == Target;
	}
}
