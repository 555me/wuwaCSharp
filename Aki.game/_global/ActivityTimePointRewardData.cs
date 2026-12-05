using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class ActivityTimePointRewardData : ActivityBaseData
{
	public const int CLICKKEY = 100;

	private readonly Dictionary<int, TimePointRewardData> RewardDataMap = new Dictionary<int, TimePointRewardData>();

	protected override void PhraseEx(ActivityData data)
	{
		RewardDataMap.Clear();
		TimePointRewardActivityData timePointRewardActivityData = data.TimePointRewardActivityData;
		if (timePointRewardActivityData == null)
		{
			return;
		}
		foreach (OneTimePointRewardActivityData reward in timePointRewardActivityData.Rewards)
		{
			TimePointRewardData timePointRewardData = new TimePointRewardData();
			timePointRewardData.Id = reward.Id;
			timePointRewardData.RewardTime = reward.RewardTime;
			timePointRewardData.HasClaimed = reward.Rewarded;
			timePointRewardData.HasUnlock = reward.CanGetReward;
			timePointRewardData.CurrentCheckInCount = reward.Task.Current;
			timePointRewardData.ConditionCount = reward.Task.Target;
			RewardDataMap[reward.Id] = timePointRewardData;
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void OnTimePointRewardUpdate(TimePointRewardActivityData response, int ActId)
	{
		if (response == null)
		{
			return;
		}
		foreach (OneTimePointRewardActivityData reward in response.Rewards)
		{
			TimePointRewardData timePointRewardData;
			if (RewardDataMap.ContainsKey(reward.Id))
			{
				timePointRewardData = RewardDataMap[reward.Id];
			}
			else
			{
				timePointRewardData = new TimePointRewardData();
				RewardDataMap[reward.Id] = timePointRewardData;
			}
			timePointRewardData.Id = reward.Id;
			timePointRewardData.RewardTime = reward.RewardTime;
			timePointRewardData.HasClaimed = reward.Rewarded;
			timePointRewardData.HasUnlock = reward.CanGetReward;
			timePointRewardData.CurrentCheckInCount = reward.Task.Current;
			timePointRewardData.ConditionCount = reward.Task.Target;
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActId);
	}

	public void SaveClickRedDotState()
	{
		ActivityModel.Instance.SaveActivityData(Id, 100, 0, 0, 1);
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!IsExitsRewardToGet())
		{
			return base.GetExDataRedPointShowState();
		}
		return true;
	}

	protected override bool GetExDataFinishShowState()
	{
		if (RewardDataMap.Count <= 0)
		{
			return false;
		}
		foreach (TimePointRewardData value in RewardDataMap.Values)
		{
			if (value.RewardState != ETimePointRewardState.UnlockAndClaimed)
			{
				return false;
			}
		}
		return true;
	}

	private bool IsExitsRewardToGet()
	{
		foreach (TimePointRewardData value in RewardDataMap.Values)
		{
			if (value.RewardState == ETimePointRewardState.UnlockAndUnClaimed)
			{
				return true;
			}
		}
		return false;
	}

	public void SetRewardToGotState(int id)
	{
		if (RewardDataMap.TryGetValue(id, out TimePointRewardData value))
		{
			value.HasClaimed = true;
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public List<TimePointRewardData> GetRewardDataList()
	{
		List<TimePointRewardData> list = new List<TimePointRewardData>(RewardDataMap.Values);
		list.Sort((TimePointRewardData a, TimePointRewardData b) => a.Id - b.Id);
		return list;
	}
}
