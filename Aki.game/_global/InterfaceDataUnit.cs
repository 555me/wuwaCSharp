using System.Collections.Generic;
using CSharpScript.Game.Module.Reward;

public class InterfaceDataUnit
{
	public int Index;

	public EPlayMode Mode;

	public List<ItemRewardInfo> WaitList = new List<ItemRewardInfo>();

	public InterfaceDataUnit(int index)
	{
		Index = index;
	}

	public int GetMaxCount()
	{
		int result = 1;
		if (Mode == EPlayMode.Low)
		{
			result = RewardConfig.Instance.GetLowModeCount();
		}
		else if (Mode == EPlayMode.Fast)
		{
			result = RewardConfig.Instance.GetFastModeCount();
		}
		return result;
	}

	public int GetAddItemTime()
	{
		int result = 0;
		if (Mode == EPlayMode.Low)
		{
			result = RewardConfig.Instance.GetLowModeNextAddItemTime();
		}
		else if (Mode == EPlayMode.Fast)
		{
			result = RewardConfig.Instance.GetFastModeNextAddItemTime();
		}
		return result;
	}
}
