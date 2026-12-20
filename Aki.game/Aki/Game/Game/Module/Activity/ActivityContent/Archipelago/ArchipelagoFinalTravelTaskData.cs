using System;
using System.Collections.Generic;

namespace Aki.Game.Game.Module.Activity.ActivityContent.Archipelago;

public class ArchipelagoFinalTravelTaskData
{
	public int Target = 1;

	public HashSet<int> FinishedIdSet = new HashSet<int>();

	public bool IsReceived;

	public int Current => Math.Min(FinishedIdSet.Count, Target);

	public bool CanReceive()
	{
		if (IsReceived)
		{
			return false;
		}
		return Current == Target;
	}
}
