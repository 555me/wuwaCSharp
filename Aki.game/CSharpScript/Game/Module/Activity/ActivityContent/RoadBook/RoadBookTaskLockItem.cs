using CSharpScript.Game.Module.SkipInterface;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

public class RoadBookTaskLockItem : RoadBookTaskItemBase<RoadBookLockAreaData>
{
	protected new RoadBookLockAreaData TaskData;

	public RoadBookTaskLockItem(ActivityRoadBookData activityBaseData)
		: base(activityBaseData)
	{
	}

	public override void Refresh(RoadBookLockAreaData taskData, bool isSelected, int gridIndex)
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
		if (TaskData.JumpId != 0)
		{
			SkipTaskManager.RunByConfigId(TaskData.JumpId);
		}
	}
}
