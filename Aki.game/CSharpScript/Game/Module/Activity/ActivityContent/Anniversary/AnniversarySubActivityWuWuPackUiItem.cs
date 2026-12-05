using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Anniversary;

public class AnniversarySubActivityWuWuPackUiItem : AnniversaryActivityEnterItem
{
	public override void ChildUpdateTips()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(1);
		if (text == null || Data == null)
		{
			return;
		}
		((UUIItem)text).SetUIActive(false);
		if (!(Data.GetActivityData() is WuWuLogisticsActivityData wuWuLogisticsActivityData) || !wuWuLogisticsActivityData.IsUnLock())
		{
			return;
		}
		IReadOnlyList<WuWuTaskPackage> allTaskPackage = WuWuLogisticsConfig.Instance.GetAllTaskPackage();
		if (allTaskPackage == null || allTaskPackage.Count == 0)
		{
			return;
		}
		int num = 0;
		foreach (WuWuTaskPackage item in allTaskPackage)
		{
			WuWuTaskPackage current = item;
			if (wuWuLogisticsActivityData.IsPackUnlocked(current.Id))
			{
				WuWuTaskPackData taskPackById = wuWuLogisticsActivityData.GetTaskPackById(current.Id);
				if (taskPackById == null || !taskPackById.HadReward || !wuWuLogisticsActivityData.TargetPackIsAllRewarded(current.Id))
				{
					((UUIItem)text).SetUIActive(true);
					LguiUtil.Instance.SetLocalTextNew(text, "Activity_Anniversary2_04_Reward");
					return;
				}
			}
			else if (num == 0)
			{
				num = current.Id;
			}
		}
		if (num <= 0)
		{
			return;
		}
		WuWuTaskPackData taskPackById2 = wuWuLogisticsActivityData.GetTaskPackById(num);
		if (taskPackById2 == null || taskPackById2.IsUnlock)
		{
			return;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		if ((double)taskPackById2.UnlockTime - serverTime > 0.0)
		{
			string text2 = TextConfig.Instance.GetMultiTextByKey("Activity_Anniversary2_04_Time") ?? "";
			string remainTimeText = ActivityModel.Instance.GetRemainTimeText(taskPackById2.UnlockTime, text2);
			if (!string.IsNullOrEmpty(remainTimeText))
			{
				((UUIItem)text).SetUIActive(true);
				text.SetText(remainTimeText, true);
			}
		}
	}
}
