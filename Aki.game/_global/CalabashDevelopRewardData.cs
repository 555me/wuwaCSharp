using System.Collections.Generic;
using Aki.Config;

public class CalabashDevelopRewardData
{
	private bool Unlock;

	private int RewardNum;

	private readonly Dictionary<int, bool> UnlockConditionMap;

	public CalabashDevelopReward DevelopReward;

	public readonly string SkillName;

	public bool UnlockData
	{
		get
		{
			return Unlock;
		}
		set
		{
			Unlock = value;
		}
	}

	public int RewardNumData
	{
		get
		{
			return RewardNum;
		}
		set
		{
			RewardNum = value;
		}
	}

	public CalabashDevelopReward DevelopRewardData
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return DevelopReward;
		}
	}

	public int RewardSumNumData
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			CalabashDevelopReward developRewardData = DevelopRewardData;
			return developRewardData.DevelopCondition().Length;
		}
	}

	public int UnlockSize => UnlockConditionMap.Count;

	public CalabashDevelopRewardData(CalabashDevelopReward developReward, string skillName)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		DevelopReward = developReward;
		SkillName = skillName;
		UnlockConditionMap = new Dictionary<int, bool>();
	}

	public void SetUnlockConditionMap(List<ICalabashDevelopConditionState> list)
	{
		foreach (ICalabashDevelopConditionState item in list)
		{
			UnlockConditionMap[item.ConditionId] = item.Rewarded;
		}
	}

	public Dictionary<int, bool> GetUnlockConditionMap()
	{
		return UnlockConditionMap;
	}

	public bool CheckCanGetReward()
	{
		foreach (bool value in UnlockConditionMap.Values)
		{
			if (!value)
			{
				return true;
			}
		}
		return false;
	}
}
