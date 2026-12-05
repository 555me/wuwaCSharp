using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HandbookRewardPanel : UiPanelBase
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

	private GenericLayout<HandbookRewardItem, int> RewardLayout;

	private UUIItem ProgressBarItem;

	private int CurrentValue;

	private int MaxValue;

	private List<int> RewardIdList = new List<int>();

	private int CurrentFinishedRewardCount;

	private float MaxProgressWidth;

	private readonly float RewardWidth = 120f;

	private float LineWidth;

	private int TotalRewardCount;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIHorizontalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		RewardLayout = new GenericLayout<HandbookRewardItem, int>((UUILayoutBase)(object)GetHorizontalLayout(3), OnCreateRewardItem);
		UUIItem item = GetItem(0);
		MaxProgressWidth = item.GetWidth();
		ProgressBarItem = GetItem(0);
		((UUIItem)GetSprite(2)).SetUIActive(false);
		((UUIItem)GetSprite(6)).SetUIActive(false);
	}

	protected override void OnBeforeShow()
	{
		Refresh();
	}

	protected override void OnBeforeDestroy()
	{
		ProgressBarItem = null;
	}

	public void Refresh()
	{
		RewardIdList = MoonChasingModel.Instance.HandbookRewardIdList;
		CurrentValue = MoonChasingModel.Instance.GetHandbookUnlockCount();
		CurrentFinishedRewardCount = 0;
		for (int i = 0; i < RewardIdList.Count; i++)
		{
			int id = RewardIdList[i];
			HandbookRewardData handbookRewardDataById = MoonChasingModel.Instance.GetHandbookRewardDataById(id);
			if (handbookRewardDataById != null)
			{
				if (handbookRewardDataById.GetState(CurrentValue) != EHandbookRewardState.Active)
				{
					CurrentFinishedRewardCount++;
				}
				MaxValue = Math.Max(handbookRewardDataById.Goal, MaxValue);
			}
		}
		TotalRewardCount = RewardIdList.Count;
		if (TotalRewardCount > 0)
		{
			RewardLayout.RefreshByData(RewardIdList);
			LineWidth = (MaxProgressWidth - RewardWidth * (float)(TotalRewardCount - 1)) / (float)TotalRewardCount;
			SetProgressBarPercent((float)CurrentValue / (float)MaxValue);
		}
	}

	public void RefreshLayout()
	{
		RewardIdList = MoonChasingModel.Instance.HandbookRewardIdList;
		RewardLayout.RefreshByData(RewardIdList);
	}

	private void SetProgressBarPercent(float percent)
	{
		float num = (float)Math.Min(CurrentFinishedRewardCount, TotalRewardCount - 1) * RewardWidth;
		float num2 = LineWidth * (float)TotalRewardCount * Math.Min(percent, 1f);
		float stretchRight = MaxProgressWidth - num - num2;
		ProgressBarItem.SetStretchRight(stretchRight);
	}

	private HandbookRewardItem OnCreateRewardItem()
	{
		UUIItem item = GetItem(1);
		UUISprite sprite = GetSprite(2);
		LguiUtil.Instance.CopyItem((UUIItem)(object)sprite, (USceneComponent?)(object)item).SetUIActive(true);
		UUIItem item2 = GetItem(5);
		UUISprite sprite2 = GetSprite(6);
		LguiUtil.Instance.CopyItem((UUIItem)(object)sprite2, (USceneComponent?)(object)item2).SetUIActive(true);
		return new HandbookRewardItem();
	}
}
