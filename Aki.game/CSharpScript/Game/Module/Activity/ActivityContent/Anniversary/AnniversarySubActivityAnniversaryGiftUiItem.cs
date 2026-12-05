using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Anniversary;

public class AnniversarySubActivityAnniversaryGiftUiItem : AnniversaryActivityEnterItem
{
	public override void ChildUpdateTips()
	{
		UUIText text = GetText(1);
		if (text == null || Data == null)
		{
			return;
		}
		((UUIItem)text).SetUIActive(false);
		if (!(Data.GetActivityData() is ActivityTimePointRewardData activityTimePointRewardData))
		{
			return;
		}
		List<TimePointRewardData> rewardDataList = activityTimePointRewardData.GetRewardDataList();
		if (rewardDataList == null || rewardDataList.Count == 0)
		{
			return;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		long num = 0L;
		bool flag = false;
		foreach (TimePointRewardData item in rewardDataList)
		{
			if (item.RewardState == ETimePointRewardState.UnlockAndUnClaimed)
			{
				flag = true;
				break;
			}
			if (item.RewardState == ETimePointRewardState.Lock && (double)item.RewardTime > serverTime && (num == 0L || item.RewardTime < num))
			{
				num = item.RewardTime;
			}
		}
		if (flag)
		{
			((UUIItem)text).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(text, "Activity_Anniversary2_03_Reward");
		}
		else
		{
			if (num <= 0)
			{
				return;
			}
			double num2 = (double)num * TimeUtil.Instance.Millisecond;
			if (num2 - serverTime > 0.0)
			{
				string text2 = TextConfig.Instance.GetMultiTextByKey("Activity_Anniversary2_03_Time") ?? "";
				string remainTimeText = ActivityModel.Instance.GetRemainTimeText((long)num2, text2);
				if (!string.IsNullOrEmpty(remainTimeText))
				{
					((UUIItem)text).SetUIActive(true);
					text.SetText(remainTimeText, true);
				}
			}
			else
			{
				((UUIItem)text).SetUIActive(true);
				LguiUtil.Instance.SetLocalTextNew(text, "Activity_Anniversary2_03_Reward");
			}
		}
	}
}
