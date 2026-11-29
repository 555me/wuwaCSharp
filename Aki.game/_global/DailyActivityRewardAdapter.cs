using System;
using System.Collections.Generic;

public class DailyActivityRewardAdapter : DailyActivityDefine.IActivityRewardPanelDataAdapter
{
	public double CurrentValue => DailyActivityModel.Instance.ActivityValue;

	public double MaxValue => DailyActivityModel.Instance.ActivityMaxValue;

	public IReadOnlyDictionary<int, DailyActivityDefine.IActivityGoalData> GoalMap => DailyActivityModel.Instance.DailyActivityGoalMap;

	public List<int> GetCanRewardIdList()
	{
		return DailyActivityModel.Instance.GetCanRewardIdList();
	}

	public void RequestReward(List<int> idList, Action onClose)
	{
		DailyActivityController.Instance.RequestDailyActivityReward(idList, onClose);
	}

	public List<TItem> GetRewardById(int id)
	{
		return DailyActivityModel.Instance.GetActivityRewardById(id);
	}
}
