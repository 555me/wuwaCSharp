using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Google.Protobuf.Collections;

public class CumulativeShopData : ActivityBaseData
{
	public int ShopId;

	public int CurrencyId;

	public int TotalScore;

	public bool ScoreRequesting;

	public Dictionary<int, ConsumptiveTaskInfo> TaskDataMap { get; } = new Dictionary<int, ConsumptiveTaskInfo>();

	public Dictionary<int, List<int>> TaskTabMap { get; } = new Dictionary<int, List<int>>();

	protected override void PhraseEx(ActivityData data)
	{
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		TaskDataMap.Clear();
		TaskTabMap.Clear();
		ConsumptiveActivityInfo consumptiveActivityInfo = data.ConsumptiveActivityInfo;
		if (CheckIfInOpenTime() && consumptiveActivityInfo != null)
		{
			TotalScore = consumptiveActivityInfo.TotalScore;
		}
		else
		{
			TotalScore = 0;
			CumulativeShopController.Instance.ConsumptiveActivityScoreRequest();
		}
		RepeatedField<ConsumptiveTaskInfo> val = ((consumptiveActivityInfo != null) ? consumptiveActivityInfo.Tasks : null);
		if (val != null)
		{
			foreach (ConsumptiveTaskInfo item in val)
			{
				TaskDataMap[item.Id] = item;
				ConsumptiveTask value = CumulativeShopConfig.Instance.GetCumulativeShopTaskConfig(item.Id).Value;
				int taskTab = value.TaskTab;
				if (!TaskTabMap.TryGetValue(taskTab, out List<int> value2) || value2 == null)
				{
					value2 = new List<int>();
				}
				value2.Add(item.Id);
				TaskTabMap[taskTab] = value2;
			}
		}
		CurrencyId = 0;
		ShopId = 0;
		Nullable config = ConfigConsumptiveActivityById.GetConfig(data.Id, true);
		if (config.HasValue)
		{
			ConsumptiveActivity value3 = config.Value;
			ShopId = value3.ShopId;
			value3 = config.Value;
			CurrencyId = value3.ScoreItemId;
		}
	}

	public bool GetAnyTaskRedDot()
	{
		foreach (KeyValuePair<int, ConsumptiveTaskInfo> item in TaskDataMap)
		{
			if (item.Value.Reward.WaitReward > 0)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetTaskTabRedDot(int tabIndex)
	{
		if (!TaskTabMap.TryGetValue(tabIndex, out List<int> value) || value == null)
		{
			return false;
		}
		foreach (int item in value)
		{
			if (TaskDataMap.TryGetValue(item, out ConsumptiveTaskInfo value2) && value2.Reward.WaitReward > 0)
			{
				return true;
			}
		}
		return false;
	}

	public override bool GetExDataRedPointShowState()
	{
		return GetAnyTaskRedDot();
	}

	public List<int> GetTabTaskList(int tabIndex)
	{
		if (!TaskTabMap.TryGetValue(tabIndex, out List<int> value) || value == null)
		{
			return new List<int>();
		}
		List<int> list = new List<int>(value);
		list.Sort((int a, int b) =>
		{
			ConsumptiveTaskReward reward = TaskDataMap[a].Reward;
			ConsumptiveTaskReward reward2 = TaskDataMap[b].Reward;
			if (reward.WaitReward != reward2.WaitReward)
			{
				int num = ((reward.WaitReward <= 0) ? 1 : (-1));
				int num2 = ((reward2.WaitReward <= 0) ? 1 : (-1));
				return num - num2;
			}
			if (reward.MaxReward == 0 && reward2.MaxReward == 0)
			{
				return a - b;
			}
			int num3 = ((reward.MaxReward == 0) ? (-1) : ((reward.Rewarded >= reward.MaxReward) ? 1 : (-1)));
			int num4 = ((reward2.MaxReward == 0) ? (-1) : ((reward2.Rewarded >= reward2.MaxReward) ? 1 : (-1)));
			return num3 - num4;
		});
		return list;
	}
}
