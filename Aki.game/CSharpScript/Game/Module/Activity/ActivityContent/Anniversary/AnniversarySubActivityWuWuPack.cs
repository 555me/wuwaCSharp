using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Reward;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Anniversary;

public class AnniversarySubActivityWuWuPack : AnniversarySubActivityDataBase
{
	private WuWuLogisticsActivityData? ActivityDataCache;

	public WuWuLogisticsActivityData? ActivityData
	{
		get
		{
			if (ActivityDataCache == null)
			{
				ActivityDataCache = GetActivityData() as WuWuLogisticsActivityData;
			}
			return ActivityDataCache;
		}
	}

	public AnniversarySubActivityWuWuPack(int id)
		: base(id)
	{
	}

	public void ClickOpenView()
	{
	}

	public override (int, int) GetCurrentProgress()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		IReadOnlyList<WuWuTaskPackage> allTaskPackage = WuWuLogisticsConfig.Instance.GetAllTaskPackage();
		if (allTaskPackage == null)
		{
			return (num2, num);
		}
		foreach (WuWuTaskPackage item in allTaskPackage)
		{
			WuWuTaskPackage current = item;
			if (current.DropId > 0)
			{
				foreach (TItem dropPackagePreviewItem in RewardConfig.Instance.GetDropPackagePreviewItemList(current.DropId))
				{
					if (dropPackagePreviewItem.ItemData.ItemId == 74)
					{
						num += dropPackagePreviewItem.Count;
						WuWuTaskPackData wuWuTaskPackData = ActivityData?.GetTaskPackById(current.Id);
						if (wuWuTaskPackData != null && wuWuTaskPackData.HadReward)
						{
							num2 += dropPackagePreviewItem.Count;
						}
					}
				}
			}
			IReadOnlyList<WuWuWeekTask> weekTaskByWrapId = WuWuLogisticsConfig.Instance.GetWeekTaskByWrapId(current.Id);
			if (weekTaskByWrapId == null)
			{
				continue;
			}
			foreach (WuWuWeekTask item2 in weekTaskByWrapId)
			{
				WuWuWeekTask current3 = item2;
				if (current3.DropId <= 0)
				{
					continue;
				}
				foreach (TItem dropPackagePreviewItem2 in RewardConfig.Instance.GetDropPackagePreviewItemList(current3.DropId))
				{
					if (dropPackagePreviewItem2.ItemData.ItemId == 74)
					{
						num += dropPackagePreviewItem2.Count;
						WuWuTaskPackData wuWuTaskPackData2 = ActivityData?.GetTaskPackById(current.Id);
						if (wuWuTaskPackData2 != null && wuWuTaskPackData2.HadReward)
						{
							num2 += dropPackagePreviewItem2.Count;
						}
					}
				}
			}
		}
		return (num2, num);
	}
}
