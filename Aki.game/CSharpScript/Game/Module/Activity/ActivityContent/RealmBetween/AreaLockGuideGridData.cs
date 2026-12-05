using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public class AreaLockGuideGridData : MultiTemplateGridDataBase<IAreaTaskItemData, AreaTaskItem>
{
	private readonly ActivityRealmBetweenData Activity;

	public AreaLockGuideGridData(RealmBetweenAreaData areaData, ActivityRealmBetweenData activity)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		Nullable areaConfig = ActivityRealmBetweenConfig.Instance.GetAreaConfig(areaData.AreaId);
		int num;
		RealmBetweenArea valueOrDefault;
		if (!areaConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = areaConfig.GetValueOrDefault();
			num = valueOrDefault.UnLockCondition;
		}
		int inConditionGroupId = num;
		IAreaTaskItemData areaTaskItemData = new IAreaTaskItemData
		{
			AreaData = areaData,
			TaskData = null
		};
		int value;
		if (!areaConfig.HasValue)
		{
			value = 0;
		}
		else
		{
			valueOrDefault = areaConfig.GetValueOrDefault();
			value = valueOrDefault.UnlockAccessId;
		}
		areaTaskItemData.UnlockJumpId = value;
		areaTaskItemData.UnlockHintText = LevelGeneralCommons.GetConditionGroupHintText(inConditionGroupId) ?? "";
		Data = areaTaskItemData;
		Activity = activity;
	}

	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override AreaTaskItem CreateProxy()
	{
		return new AreaTaskItem(Activity);
	}
}
