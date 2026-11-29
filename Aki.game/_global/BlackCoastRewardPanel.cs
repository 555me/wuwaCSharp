using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BlackCoastRewardPanel : UiPanelBase
{
	private class EComponents
	{
		public const int ProgressPanel = 0;

		public const int BarPanel = 1;

		public const int BarSprite = 2;

		public const int RewardPanel = 3;

		public const int RewardItem = 4;

		public const int PanelBackground = 5;

		public const int BackgroundSprite = 6;
	}

	private const float REWARD_WIDTH = 120f;

	protected ActivityBlackCoastData ActivityBaseData;

	private GenericLayout<BlackCoastRewardItem, BlackCoastProgressRewardData>? RewardLayout;

	private UUIItem? ProgressBarItem;

	private int CurrentValue;

	private int MaxValue;

	private int CurrentFinishedRewardCount;

	private float MaxProgressWidth;

	private readonly float RewardWidth = 120f;

	private float LineWidth;

	private int TotalRewardCount;

	public BlackCoastRewardPanel(ActivityBlackCoastData data)
	{
		ActivityBaseData = data;
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		RewardLayout = new GenericLayout<BlackCoastRewardItem, BlackCoastProgressRewardData>((UUILayoutBase)(object)GetHorizontalLayout(3), OnCreateRewardItem);
		UUIItem item = GetItem(0);
		MaxProgressWidth = item.GetWidth();
		ProgressBarItem = GetItem(0);
		((UUIItem)GetSprite(2)).SetUIActive(false);
		((UUIItem)GetSprite(6)).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		ProgressBarItem = null;
	}

	public void Refresh()
	{
		CurrentValue = ActivityBaseData.GetProgressItemCount();
		CurrentFinishedRewardCount = 0;
		BlackCoastProgressRewardData[] allProgressRewardData = ActivityBaseData.GetAllProgressRewardData();
		BlackCoastProgressRewardData[] array = allProgressRewardData;
		foreach (BlackCoastProgressRewardData blackCoastProgressRewardData in array)
		{
			if (blackCoastProgressRewardData.GetState() != EActivityTaskState.Active)
			{
				CurrentFinishedRewardCount++;
			}
			MaxValue = Math.Max(blackCoastProgressRewardData.Goal, MaxValue);
		}
		TotalRewardCount = allProgressRewardData.Length;
		if (TotalRewardCount > 0)
		{
			RewardLayout.RefreshByData(allProgressRewardData);
			LineWidth = (MaxProgressWidth - RewardWidth * (float)(TotalRewardCount - 1)) / (float)TotalRewardCount;
			SetProgressBarPercent((float)CurrentValue / (float)MaxValue);
		}
	}

	public void RefreshLayout()
	{
		RewardLayout.RefreshByData(ActivityBaseData.GetAllProgressRewardData());
	}

	private void SetProgressBarPercent(float percent)
	{
		float num = (float)Math.Min(CurrentFinishedRewardCount, TotalRewardCount - 1) * RewardWidth;
		float num2 = LineWidth * (float)TotalRewardCount * Math.Min(percent, 1f);
		float stretchRight = MaxProgressWidth - num - num2;
		ProgressBarItem.SetStretchRight(stretchRight);
	}

	private BlackCoastRewardItem OnCreateRewardItem()
	{
		UUIItem item = GetItem(1);
		UUISprite sprite = GetSprite(2);
		LguiUtil.Instance.CopyItem((UUIItem)(object)sprite, (USceneComponent?)(object)item).SetUIActive(true);
		UUIItem item2 = GetItem(5);
		UUISprite sprite2 = GetSprite(6);
		LguiUtil.Instance.CopyItem((UUIItem)(object)sprite2, (USceneComponent?)(object)item2).SetUIActive(true);
		return new BlackCoastRewardItem
		{
			RequestGetAllAvailableReward = () =>
			{
				int[] allAvailableProgressRewardIds = ActivityBaseData.GetAllAvailableProgressRewardIds();
				if (allAvailableProgressRewardIds.Length != 0)
				{
					ActivityBlackCoastController.Instance.RequestDataProgressReward(ActivityBaseData.Id, allAvailableProgressRewardIds);
				}
			}
		};
	}
}
