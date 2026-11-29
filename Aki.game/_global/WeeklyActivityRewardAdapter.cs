using System;
using System.Collections.Generic;

public class WeeklyActivityRewardAdapter : DailyActivityDefine.IActivityRewardPanelDataAdapter
{
	public double CurrentValue => WeeklyChallengeModel.Instance.WeeklyCurrentScore;

	public double MaxValue => WeeklyChallengeModel.Instance.WeeklyMaxScore;

	public IReadOnlyDictionary<int, DailyActivityDefine.IActivityGoalData> GoalMap => WeeklyChallengeModel.Instance.WeeklyGoalMap;

	public List<int> GetCanRewardIdList()
	{
		return WeeklyChallengeModel.Instance.GetCanRewardIdList();
	}

	public void RequestReward(List<int> idList, Action onClose)
	{
		WeeklyChallengeController.Instance.RequestWeeklyFrameworkScoreReward(idList);
		onClose();
	}

	public List<TItem> GetRewardById(int id)
	{
		return WeeklyChallengeModel.Instance.GetRewardById(id);
	}
}
