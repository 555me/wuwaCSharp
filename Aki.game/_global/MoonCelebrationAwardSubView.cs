using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using UnrealEngine;

public class MoonCelebrationAwardSubView : ActivitySubViewBase
{
	private class EComponentDefine
	{
		public const int GetBtn = 0;

		public const int GetText = 1;

		public const int TimeText = 2;

		public const int TitleTimeText = 3;

		public const int RewardBtnA = 4;

		public const int ItemACountText = 5;

		public const int RewardBtnB = 6;

		public const int ItemBCountText = 7;

		public const int ItemATexture = 8;

		public const int ItemBTexture = 9;

		public const int TitleText = 10;

		public const int TipsItem = 11;
	}

	protected ActivityTimePointRewardData? ActivityTimePointRewardData;

	private int ItemDataIdA;

	private int ItemDataIdB;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickRewardAllBtn));
		num++;
		span2[num] = (4, new Action(OnRewardItemClickBtnA));
		num++;
		span2[num] = (6, new Action(OnRewardItemClickBtnB));
		BtnBindInfo = list2;
	}

	protected override void OnSetData()
	{
		ActivityTimePointRewardData = ActivityBaseData as ActivityTimePointRewardData;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
	}

	protected override void OnStart()
	{
		GetText(10).SetText(ActivityBaseData.GetTitle(), true);
		RefreshTimeTitle();
		RefreshRewardItem();
		RefreshRewardState();
	}

	private void RefreshRewardItem()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		List<TimePointRewardData> rewardDataList = ActivityTimePointRewardData.GetRewardDataList();
		TimePointRewardActivity value = ActivityTimePointRewardConfig.Instance.GetTimePointRewardById(rewardDataList[0].Id).Value;
		bool flag = false;
		for (int i = 0; i < value.RewardItemLength; i++)
		{
			DicIntInt value2 = value.RewardItem(i).Value;
			int key = value2.Key;
			value2 = value.RewardItem(i).Value;
			int value3 = value2.Value;
			Nullable config = ItemConfig.Instance.GetConfig(key);
			if (config.HasValue)
			{
				ItemInfo value4;
				if (!flag)
				{
					value4 = config.Value;
					SetTextureByPath(value4.Icon, GetTexture(8));
					GetText(5).SetText("X" + value3, true);
					flag = true;
					ItemDataIdA = key;
				}
				else
				{
					value4 = config.Value;
					SetTextureByPath(value4.Icon, GetTexture(9));
					GetText(7).SetText("X" + value3, true);
					ItemDataIdB = key;
				}
			}
		}
	}

	private void RefreshRewardState()
	{
		List<TimePointRewardData> rewardDataList = ActivityTimePointRewardData.GetRewardDataList();
		bool flag = rewardDataList[0].RewardState == ETimePointRewardState.Lock;
		((UUIItem)GetText(2)).SetUIActive(flag);
		if (flag)
		{
			double num = (double)rewardDataList[0].RewardTime - TimeUtil.Instance.GetServerTimeStamp();
			SetTimeText(num);
			if (num <= 1.0)
			{
				rewardDataList[0].HasUnlock = true;
			}
			((UUISelectableComponent)GetButton(0)).SetSelfInteractive(false);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "Moon_Reward_Lock");
			GetItem(11).SetUIActive(true);
		}
		else
		{
			bool flag2 = rewardDataList[0].RewardState == ETimePointRewardState.UnlockAndUnClaimed;
			((UUISelectableComponent)GetButton(0)).SetSelfInteractive(flag2);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), flag2 ? "Moon_Reward_Unlock" : "Moon_Reward_Finish");
			GetItem(11).SetUIActive(false);
			if (!flag2)
			{
				((UUISelectableComponent)GetButton(4)).SetSelfInteractive(false);
				((UUISelectableComponent)GetButton(6)).SetSelfInteractive(false);
			}
		}
	}

	private void OnClickRewardAllBtn()
	{
		List<TimePointRewardData> rewardDataList = ActivityTimePointRewardData.GetRewardDataList();
		if (rewardDataList[0].RewardState == ETimePointRewardState.UnlockAndUnClaimed)
		{
			ActivityTimePointRewardController.Instance.GetRewardById(ActivityTimePointRewardData.Id, rewardDataList[0].Id);
		}
	}

	private void OnRewardItemClickBtnA()
	{
		ItemController.Instance.OpenItemTipsByItemId(ItemDataIdA);
	}

	private void OnRewardItemClickBtnB()
	{
		ItemController.Instance.OpenItemTipsByItemId(ItemDataIdB);
	}

	private void SetTimeText(double leftTime)
	{
		double num = leftTime * TimeUtil.Instance.Millisecond;
		if (num >= 86400.0)
		{
			double num2 = num / TimeUtil.Instance.Hour;
			double num3 = Math.Floor(num2 / TimeUtil.Instance.OneDayHourCount);
			double value = Math.Ceiling(num2 - num3 * TimeUtil.Instance.OneDayHourCount);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "CelebrationAwardLeftTimeDay", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				$"<color=#f39233>{num3}</color>",
				$"<color=#f39233>{value}</color>"
			}));
		}
		else if (num >= 3600.0)
		{
			double num4 = num / TimeUtil.Instance.Minute;
			double num5 = Math.Floor(num4 / TimeUtil.Instance.Minute);
			double value2 = Math.Ceiling(num4 - num5 * TimeUtil.Instance.Minute);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "CelebrationAwardLeftTimeHour", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				$"<color=#f39233>{num5}</color>",
				$"<color=#f39233>{value2}</color>"
			}));
		}
		else if (num >= 60.0)
		{
			double num6 = Math.Floor(num / TimeUtil.Instance.Minute);
			double value3 = Math.Ceiling(num - num6 * TimeUtil.Instance.Minute);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "CelebrationAwardLeftTimeSecond", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				$"<color=#f39233>{num6}</color>",
				$"<color=#f39233>{value3}</color>"
			}));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "CelebrationAwardLeftTimeLessSecond", new _003C_003Ez__ReadOnlySingleElementList<object>($"<color=#f39233>{Math.Max(Math.Floor(num), 1.0)}</color>"));
		}
	}

	private void OnRefreshCommonActivityRedDot(int id)
	{
		if (ActivityBaseData.Id == id)
		{
			RefreshRewardItem();
			RefreshRewardState();
		}
	}

	private void RefreshTimeTitle()
	{
		var (flag, text, _) = ActivityModel.Instance.GetTimeVisibleAndRemainTime(ActivityTimePointRewardData);
		((UUIItem)GetText(3)).SetUIActive(flag);
		if (flag)
		{
			GetText(3).SetText(text, true);
		}
	}

	protected override void OnTimer(float gap)
	{
		RefreshRewardState();
		RefreshTimeTitle();
	}
}
