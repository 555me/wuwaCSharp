using System.Collections.Generic;
using Aki.Protocol;

public class CalabashInstance
{
	private int CurrentLevel;

	private int MaxLevel;

	private int CurrentExp;

	private int IdentifyGuaranteeCountInternal;

	private int LowCostIdentifyGuaranteeCountInternal;

	private readonly Dictionary<int, int> LevelCatchGainMap;

	private readonly Dictionary<int, List<ICalabashDevelopConditionState>> DevelopRewards;

	private readonly HashSet<int> RewardedLevelsSet;

	public int CalabashCurrentLevel
	{
		get
		{
			return CurrentLevel;
		}
		set
		{
			CurrentLevel = value;
		}
	}

	public int CalabashMaxLevel
	{
		get
		{
			return MaxLevel;
		}
		set
		{
			MaxLevel = value;
		}
	}

	public int CalabashCurrentExp
	{
		get
		{
			return CurrentExp;
		}
		set
		{
			CurrentExp = value;
		}
	}

	public int IdentifyGuaranteeCount
	{
		get
		{
			return IdentifyGuaranteeCountInternal;
		}
		set
		{
			IdentifyGuaranteeCountInternal = value;
		}
	}

	public int LowCostIdentifyGuaranteeCount
	{
		get
		{
			return LowCostIdentifyGuaranteeCountInternal;
		}
		set
		{
			LowCostIdentifyGuaranteeCountInternal = value;
		}
	}

	public CalabashInstance()
	{
		LevelCatchGainMap = new Dictionary<int, int>();
		DevelopRewards = new Dictionary<int, List<ICalabashDevelopConditionState>>();
		RewardedLevelsSet = new HashSet<int>();
	}

	public void SetBaseInfo(CalabashMsg baseInfo)
	{
		CalabashCurrentLevel = baseInfo.Level;
		CalabashCurrentExp = baseInfo.Exp;
		CalabashMaxLevel = CalabashConfig.Instance.GetCalabashMaxLevel();
		IdentifyGuaranteeCount = baseInfo.IdentifyGuaranteeCount;
		LowCostIdentifyGuaranteeCount = baseInfo.LowCostGuaranteeCount;
		SetUnlockCalabashDevelopRewards((IReadOnlyList<CalabashDevelopInfo>)baseInfo.UnlockedDevelopRewards);
	}

	public void SetConfigInfo(CalabashCfg configInfo)
	{
		foreach (KeyValuePair<int, int> item in configInfo.CatchGain)
		{
			int key = item.Key;
			LevelCatchGainMap[key] = item.Value;
		}
	}

	public void SetUnlockCalabashDevelopRewards(IReadOnlyList<CalabashDevelopInfo> developRewards)
	{
		DevelopRewards.Clear();
		foreach (CalabashDevelopInfo developReward in developRewards)
		{
			List<ICalabashDevelopConditionState> list = new List<ICalabashDevelopConditionState>();
			foreach (CalabashDevelopConditionState unlockCondition in developReward.UnlockConditions)
			{
				CalabashDevelopConditionState calabashDevelopConditionState = new CalabashDevelopConditionState();
				calabashDevelopConditionState.ConditionId = unlockCondition.ConditionId;
				calabashDevelopConditionState.Rewarded = unlockCondition.Rewarded;
				list.Add(calabashDevelopConditionState);
			}
			DevelopRewards[developReward.MonsterId] = list;
		}
	}

	public void SetUnlockCalabashDevelopReward(CalabashDevelopInfo developReward)
	{
		List<ICalabashDevelopConditionState> list = new List<ICalabashDevelopConditionState>();
		foreach (CalabashDevelopConditionState unlockCondition in developReward.UnlockConditions)
		{
			CalabashDevelopConditionState calabashDevelopConditionState = new CalabashDevelopConditionState();
			calabashDevelopConditionState.ConditionId = unlockCondition.ConditionId;
			calabashDevelopConditionState.Rewarded = unlockCondition.Rewarded;
			list.Add(calabashDevelopConditionState);
		}
		DevelopRewards[developReward.MonsterId] = list;
	}

	public Dictionary<int, List<ICalabashDevelopConditionState>> GetUnlockCalabashDevelopRewards()
	{
		return DevelopRewards;
	}

	public void SetRewardedLevelsSet(List<int> levelList)
	{
		RewardedLevelsSet.Clear();
		foreach (int level in levelList)
		{
			RewardedLevelsSet.Add(level);
		}
	}

	public bool IsRewardedByLevel(int level)
	{
		return RewardedLevelsSet.Contains(level);
	}

	public int? GetCatchGainByLevel(int level)
	{
		if (LevelCatchGainMap.TryGetValue(level, out var value))
		{
			return value;
		}
		return null;
	}
}
