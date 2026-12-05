using System.Collections.Generic;

public class NightmareKillInfo
{
	public bool Enable;

	public int CurrentKillCount;

	public int CurrentIntervalIndex;

	public List<int> IntervalKillNumber = new List<int>();

	public NightmareKillInfo()
	{
	}

	public NightmareKillInfo(bool enable, int currentKillCount, int currentIntervalIndex, List<int> intervalKillNumber)
	{
		Enable = enable;
		CurrentKillCount = currentKillCount;
		CurrentIntervalIndex = currentIntervalIndex;
		IntervalKillNumber = intervalKillNumber;
	}
}
