using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.UniversalComponents;

public class ActivityConditionView : CommonConditionView
{
	private int ActivityId;

	public ActivityConditionView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnStart()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		ActivityConditionGroupData activityConditionGroupData = OpenParam as ActivityConditionGroupData;
		ActivityId = activityConditionGroupData.ActivityId;
		if (ActivityId == 0)
		{
			return;
		}
		ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(ActivityId);
		if (activityById != null)
		{
			ActivityModel.Instance.SendActivityLockConditionLogData(activityById);
			List<IActivityConditionData> activityConditionData = ActivityModel.Instance.GetActivityConditionData(activityById);
			Activity value;
			if (activityById.HasPreOpenCondition())
			{
				int preOpenConditionGroupId = activityById.PreOpenConditionGroupId;
				value = activityById.LocalConfig.Value;
				ConditionGroupData = new ConditionGroupData(preOpenConditionGroupId, activityConditionData, value.Name, isPreOpen: true);
			}
			else
			{
				int conditionGroupId = activityById.ConditionGroupId;
				value = activityById.LocalConfig.Value;
				ConditionGroupData = new ConditionGroupData(conditionGroupId, activityConditionData, value.Name);
			}
			TextIdMap["FinishAllConditionOpen"] = "ActivityNotOpen_Tips01";
			TextIdMap["FinishAnyConditionOpen"] = "ActivityNotOpen_Tips02";
			TextIdMap["FinishAllConditionPreOpen"] = "ActivityNotPreOpen_Tips01";
			TextIdMap["FinishAnyConditionPreOpen"] = "ActivityNotPreOpen_Tips02";
			CreateConditionLayout();
		}
	}
}
