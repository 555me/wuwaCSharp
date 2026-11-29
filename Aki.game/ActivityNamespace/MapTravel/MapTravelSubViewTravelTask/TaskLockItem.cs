using CSharpScript.Game.Module.SkipInterface;
using UnrealEngine;

namespace ActivityNamespace.MapTravel.MapTravelSubViewTravelTask;

internal class TaskLockItem : TaskItemBase<MapTravelLockAreaData>
{
	public TaskLockItem(ActivityMapTravelData activityBaseData)
		: base(activityBaseData)
	{
	}

	public void Refresh(MapTravelLockAreaData taskData)
	{
		TaskData = taskData;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), LevelGeneralCommons.GetConditionGroupHintText(taskData.ConditionGroupId) ?? "");
		((UUIItem)GetText(1)).SetUIActive(false);
		ButtonItem.SetUiActive(taskData.JumpId > 0);
		GetItem(6).SetUIActive(taskData.JumpId == 0);
		GetItem(5).SetUIActive(true);
	}

	protected override void OnClickedButton()
	{
		if (TaskData.JumpId > 0)
		{
			SkipTaskManager.RunByConfigId(TaskData.JumpId);
		}
	}
}
