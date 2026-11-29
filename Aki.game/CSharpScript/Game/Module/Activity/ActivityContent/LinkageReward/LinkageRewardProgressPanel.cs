using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LinkageReward;

internal sealed class LinkageRewardProgressPanel : UiPanelBase
{
	private static class EProgressComponents
	{
		public const int SprProgress = 0;

		public const int SprPoint1 = 1;

		public const int SprPoint2 = 2;

		public const int SprPoint3 = 3;

		public const int TxtDay1 = 4;

		public const int TxtDay2 = 5;

		public const int TxtDay3 = 6;
	}

	private static readonly int[] PointComponents;

	private static readonly int[] DayTextComponents;

	static LinkageRewardProgressPanel()
	{
		PointComponents = new int[3] { 1, 2, 3 };
		DayTextComponents = new int[3] { 4, 5, 6 };
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(List<TimePointRewardData> dataList, int checkInDay)
	{
		int num = Math.Min(PointComponents.Length, DayTextComponents.Length);
		List<TimePointRewardData> list = NoLinq.WhereOrderByTakeToList<TimePointRewardData, long>((IEnumerable<TimePointRewardData>)dataList, (Func<TimePointRewardData, bool>)((TimePointRewardData stage) => stage.RewardTime > 0), (Func<TimePointRewardData, long>)((TimePointRewardData stage) => stage.RewardTime), num);
		if (list.Count < num)
		{
			int[] pointComponents = PointComponents;
			foreach (int name in pointComponents)
			{
				UUISprite? sprite = GetSprite(name);
				if (sprite != null)
				{
					((UUIItem)sprite).SetUIActive(false);
				}
			}
			pointComponents = DayTextComponents;
			foreach (int name2 in pointComponents)
			{
				UUIText? text = GetText(name2);
				if (text != null)
				{
					((UUIItem)text).SetUIActive(false);
				}
			}
			return;
		}
		List<int> list2 = new List<int>(list.Count);
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			list2.Add((int)list[num3].RewardTime);
		}
		for (int num4 = 0; num4 < num; num4++)
		{
			ETimePointRewardState rewardState = list[num4].RewardState;
			int name3 = DayTextComponents[num4];
			int component = PointComponents[num4];
			UUIText? text2 = GetText(name3);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(true);
			}
			LinkageRewardDayTextUtil.ApplyLinkageRewardDayTextStyle(text2, rewardState);
			SetPointState(component, rewardState);
		}
		float fillAmount = CalculateProgressFill(list2, checkInDay);
		UUISprite? sprite2 = GetSprite(0);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(true);
		}
		if (sprite2 != null)
		{
			sprite2.SetFillAmount(fillAmount);
		}
	}

	private void SetPointState(int component, ETimePointRewardState state)
	{
		UUISprite sprite = GetSprite(component);
		if (sprite == null)
		{
			return;
		}
		string resourceId = "SP_CyberWelfarePoint2";
		switch (state)
		{
		case ETimePointRewardState.UnlockAndClaimed:
			resourceId = "SP_CyberWelfarePoint3";
			break;
		case ETimePointRewardState.UnlockAndUnClaimed:
			resourceId = "SP_CyberWelfarePoint1";
			break;
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		if (!string.IsNullOrEmpty(resourcePath))
		{
			((UUIItem)sprite).SetUIActive(false);
			SetSpriteByPath(resourcePath, sprite, setSize: false, null, (bool _) =>
			{
				((UUIItem)sprite).SetUIActive(true);
			});
		}
	}

	private static float CalculateProgressFill(List<int> days, int checkInDay)
	{
		int[] array = new int[3]
		{
			Math.Max(days[0], 0),
			Math.Max(days[1], 0),
			Math.Max(days[2], 0)
		};
		float[] array2 = new float[3] { 0.15f, 0.57f, 1f };
		int num = Math.Max(checkInDay, 0);
		int num2 = 0;
		float num3 = 0f;
		for (int i = 0; i < array.Length; i++)
		{
			int num4 = array[i];
			float num5 = array2[i];
			if (num >= num4)
			{
				num2 = num4;
				num3 = num5;
				continue;
			}
			int num6 = Math.Max(num4 - num2, 1);
			float val = (float)(num - num2) / (float)num6;
			float num7 = Math.Max(0f, Math.Min(val, 1f));
			return num3 + (num5 - num3) * num7;
		}
		return 1f;
	}
}
