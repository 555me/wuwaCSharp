using System.Collections.Generic;
using CSharpScript.Game.Module.SkipInterface;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public class RealmBetweenTaskLockItem : RealmBetweenTaskItemBase<RealmBetweenLockAreaData>
{
	protected new RealmBetweenLockAreaData TaskData;

	public RealmBetweenTaskLockItem(ActivityRealmBetweenData activityBaseData)
		: base(activityBaseData)
	{
	}

	public override void Refresh(RealmBetweenLockAreaData taskData, bool isSelected, int gridIndex)
	{
		TaskData = taskData;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), LevelGeneralCommons.GetConditionGroupHintText(taskData.ConditionGroupId) ?? "");
		((UUIItem)GetText(1)).SetUIActive(false);
		ButtonItem.SetUiActive(taskData.JumpId > 0);
		GetItem(6).SetUIActive(taskData.JumpId == 0);
		GetItem(5).SetUIActive(false);
		RewardButtonItem.SetUiActive(visibility: false);
		RewardScrollView?.RefreshByData(new List<IItemGridData>());
	}

	protected override void OnClickedButton()
	{
		if (TaskData.JumpId != 0)
		{
			SkipTaskManager.RunByConfigId(TaskData.JumpId);
		}
	}
}
