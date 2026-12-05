using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Reward;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public class MotorChallengeItem : RealmBetweenTaskItemBase<ActivityTaskData>
{
	protected new ActivityTaskData TaskData;

	private Action? OnClickRewardCb;

	public MotorChallengeItem(ActivityRealmBetweenData activityBaseData)
		: base(activityBaseData)
	{
	}

	public override void Refresh(ActivityTaskData taskData, bool isSelected, int gridIndex)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		TaskData = taskData;
		RealmBetweenChallenge value = ActivityRealmBetweenConfig.Instance.GetMotorChallengeConfig(TaskData.Id).Value;
		bool uIActive = taskData.Status == EActivityTaskState.FinishedAndClaimed;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), value.ScoreText);
		GetText(1).SetText($"{taskData.Current}/{taskData.Target}", true);
		RefreshRewardData(value.Reward);
		RewardButtonItem.SetUiActive(taskData.Status == EActivityTaskState.FinishedAndUnclaimed);
		GetItem(6).SetUIActive(taskData.Status == EActivityTaskState.Active);
		GetItem(5).SetUIActive(uIActive);
	}

	public void SetClickRewardCb(Action clickRewardCb)
	{
		OnClickRewardCb = clickRewardCb;
	}

	private void RefreshRewardData(int rewardId)
	{
		List<IItemGridData> list = new List<IItemGridData>();
		foreach (TItem dropPackagePreviewItem in RewardConfig.Instance.GetDropPackagePreviewItemList(rewardId))
		{
			ItemGridData item = new ItemGridData
			{
				Item = dropPackagePreviewItem,
				HasClaimed = (TaskData.Status == EActivityTaskState.FinishedAndClaimed)
			};
			list.Add(item);
		}
		RewardScrollView.RefreshByData(list);
	}

	protected override void OnClickedRewardButton()
	{
		OnClickRewardCb?.Invoke();
	}
}
