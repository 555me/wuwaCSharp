using System;
using Aki.Config;

namespace Aki.Game.Game.Module.Activity.ActivityContent.Archipelago;

public class AreaLockGuideGridData : MultiTemplateGridDataBase<ArchipelagoAreaTaskItemData, AreaTaskItem>
{
	private readonly ActivityArchipelagoData Activity;

	public AreaLockGuideGridData(ArchipelagoAreaData areaData, ActivityArchipelagoData activity)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		Nullable areaConfig = ActivityArchipelagoConfig.Instance.GetAreaConfig(areaData.AreaId);
		int num;
		ArchipelagoArea valueOrDefault;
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
		ArchipelagoAreaTaskItemData archipelagoAreaTaskItemData = new ArchipelagoAreaTaskItemData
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
		archipelagoAreaTaskItemData.UnlockJumpId = value;
		archipelagoAreaTaskItemData.UnlockHintText = LevelGeneralCommons.GetConditionGroupHintText(inConditionGroupId) ?? "";
		Data = archipelagoAreaTaskItemData;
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
