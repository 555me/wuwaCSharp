using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.SkipInterface;

namespace ActivityNamespace.MapTravel.MapTravelSubViewTravelTask;

internal class TaskNormalItem : TaskItemBase<ActivityTaskData>
{
	private Action? ClickRewardBtnCb;

	public TaskNormalItem(ActivityMapTravelData activityBaseData)
		: base(activityBaseData)
	{
	}

	public override void Refresh(ActivityTaskData taskData, bool isSelected, int gridIndex)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		TaskData = taskData;
		TravelTask value = ActivityMapTravelConfig.Instance.GetTravelTaskConfig(TaskData.Id).Value;
		bool flag = taskData.Status == EActivityTaskState.FinishedAndClaimed;
		bool uiActive = value.JumpId > 0 && taskData.Status == EActivityTaskState.Active;
		bool uiActive2 = taskData.Status == EActivityTaskState.FinishedAndUnclaimed;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), value.Name);
		GetText(1).SetText($"{Math.Min(taskData.Current, taskData.Target)}/{taskData.Target}", true);
		RefreshRewardData(value.TaskReward);
		ButtonItem.SetUiActive(uiActive);
		RewardButtonItem.SetUiActive(uiActive2);
		GetItem(6).SetUIActive(value.JumpId == 0 && !flag);
		GetItem(5).SetUIActive(flag);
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

	protected override void OnClickedButton()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Nullable travelTaskConfig = ActivityMapTravelConfig.Instance.GetTravelTaskConfig(TaskData.Id);
		TravelTask value = travelTaskConfig.Value;
		if (value.JumpId > 0)
		{
			value = travelTaskConfig.Value;
			SkipTaskManager.RunByConfigId(value.JumpId);
		}
	}

	public void SetBtnClickCallback(Action callback)
	{
		ClickRewardBtnCb = callback;
	}

	protected override void OnClickedRewardButton()
	{
		ClickRewardBtnCb?.Invoke();
	}
}
