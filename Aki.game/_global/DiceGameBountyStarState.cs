using System;
using System.Collections.Generic;

internal sealed class DiceGameBountyStarState
{
	private readonly HashSet<int> Consumed = new HashSet<int>();

	private int CoreIncId;

	private int TriggeredBaseline;

	internal void BeginRound(int coreIncId, int triggeredCount)
	{
		CoreIncId = coreIncId;
		TriggeredBaseline = triggeredCount;
		Consumed.Clear();
	}

	internal int ConfirmedCount(int coreIncId, int triggeredCount)
	{
		return Math.Max(0, triggeredCount - ((coreIncId == CoreIncId) ? TriggeredBaseline : 0));
	}

	internal void Show(int index)
	{
		Consumed.Remove(index);
	}

	internal void Consume(int index)
	{
		Consumed.Add(index);
	}

	internal bool[] BuildStars(int displayedCount, int maximum)
	{
		bool[] array = new bool[Math.Max(0, maximum)];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = i < displayedCount && !Consumed.Contains(i);
		}
		return array;
	}

	internal void Clear()
	{
		CoreIncId = 0;
		TriggeredBaseline = 0;
		Consumed.Clear();
	}
}
