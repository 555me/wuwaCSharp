using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MapAreaRewardPanel : UiPanelBase
{
	private enum EActivityPanelItem
	{
		ProgressPanel,
		BarPanel,
		BarSprite,
		RewardPanel,
		RewardItem,
		PanelBackground,
		BackgroundSprite
	}

	private const float PROGRESS_ANIMATE_TIME = 0.5f;

	private const int REWARD_WIDTH = 120;

	private IMapAreaRewardParam ParamData;

	private GenericLayout<MapAreaRewardItem, DailyActivityDefine.IActivityGoalData> RewardLayout;

	private UUIItem? ProgressBarItem;

	private int CurrentValue;

	private int GoalValue;

	private int CurrentSaveValue;

	private bool IsShowAnimate;

	private double AnimateRunTime;

	private List<(int, int)>? RefreshIdContainer = new List<(int, int)>();

	private readonly Dictionary<int, int> IdToIndexMap = new Dictionary<int, int>();

	private int CurrentFinishedRewardCount;

	private float MaxProgressWidth;

	private float RewardWidth;

	private float LineWidth;

	private CommonRewardPopup? RewardPopup;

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
		RewardLayout = new GenericLayout<MapAreaRewardItem, DailyActivityDefine.IActivityGoalData>((UUILayoutBase)(object)GetHorizontalLayout(3), OnCreateRewardItem);
		UUIItem item = GetItem(0);
		MaxProgressWidth = item.GetWidth();
		ProgressBarItem = GetItem(0);
	}

	protected override void OnBeforeDestroy()
	{
		ProgressBarItem = null;
		RefreshIdContainer = null;
		RewardPopup = null;
	}

	public void Init(IMapAreaRewardParam param)
	{
		ChangeParamData(param);
	}

	public void InitCommonRewardPopup(UUIItem rootItem)
	{
		RewardPopup = new CommonRewardPopup(rootItem);
	}

	public void ChangeParamData(IMapAreaRewardParam param)
	{
		ParamData = param;
		CurrentValue = param.InitValue;
		CurrentFinishedRewardCount = 0;
		IdToIndexMap.Clear();
		for (int i = 0; i < param.RewardDataList.Count; i++)
		{
			DailyActivityDefine.IActivityGoalData activityGoalData = param.RewardDataList[i];
			if (activityGoalData.State != EDailyActiveState.Unfinished)
			{
				CurrentFinishedRewardCount++;
			}
			IdToIndexMap[activityGoalData.Id] = i;
		}
		RewardLayout.RefreshByData(param.RewardDataList);
		((UUIItem)GetSprite(2)).SetUIActive(false);
		((UUIItem)GetSprite(6)).SetUIActive(false);
		if (param.RewardDataList.Count == 0)
		{
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetUIActive(false);
			}
		}
		else
		{
			RewardWidth = 120f;
			LineWidth = (MaxProgressWidth - RewardWidth * (float)(param.RewardDataList.Count - 1)) / (float)param.RewardDataList.Count;
			SetProgressBarPercent((float)CurrentValue / (float)param.MaxValue);
		}
	}

	public void OnTickRefresh(float deltaTime)
	{
		if (IsShowAnimate)
		{
			AnimateRunTime += (double)deltaTime * TimeUtil.Instance.Millisecond;
			double num = MathUtils.Instance.Clamp(AnimateRunTime / 0.5, 0.0, 1.0);
			CurrentValue = (int)MathUtils.Instance.Lerp((double)CurrentSaveValue, (double)GoalValue, num);
			float progressBarPercent = MathUtils.Instance.Clamp((float)CurrentValue / (float)ParamData.MaxValue, 0f, 1f);
			RefreshRewardItemDynamic(CurrentValue);
			SetProgressBarPercent(progressBarPercent);
			if (CurrentValue == GoalValue)
			{
				EndProgressAnimate();
			}
		}
	}

	public void RefreshProgressBarDynamic(int value)
	{
		if (value <= CurrentValue)
		{
			return;
		}
		if (IsShowAnimate)
		{
			EndProgressAnimate();
		}
		RefreshIdContainer = new List<(int, int)>();
		foreach (DailyActivityDefine.IActivityGoalData rewardData in ParamData.RewardDataList)
		{
			if (CurrentValue < rewardData.Goal && rewardData.Goal <= value)
			{
				RefreshIdContainer.Add((rewardData.Goal, rewardData.Id));
			}
		}
		StartProgressAnimate(value);
	}

	public void UpdateRewardIds(IReadOnlyList<int> ids)
	{
		foreach (int id in ids)
		{
			RefreshRewardItem(id);
		}
	}

	protected override void OnBeforeHide()
	{
		RewardPopup?.SetActive(visibility: false);
	}

	private void RefreshAllRewardItem()
	{
		int num = 0;
		foreach (MapAreaRewardItem layoutItem in RewardLayout.GetLayoutItemList())
		{
			layoutItem.RefreshSelf();
			if (layoutItem.DailyActiveState != EDailyActiveState.Unfinished)
			{
				num++;
			}
		}
		CurrentFinishedRewardCount = num;
	}

	private void RefreshRewardItem(int goalId)
	{
		if (IdToIndexMap.TryGetValue(goalId, out var value))
		{
			RewardLayout.GetLayoutItemByIndex(value)?.RefreshSelf();
		}
	}

	private void RefreshRewardItemDynamic(int value)
	{
		if (RefreshIdContainer.Count != 0)
		{
			(int, int) tuple = RefreshIdContainer[0];
			if (tuple.Item1 <= value)
			{
				RefreshRewardItem(tuple.Item2);
				RefreshIdContainer.RemoveAt(0);
				CurrentFinishedRewardCount++;
			}
		}
	}

	private void SetProgressBarPercent(float percent)
	{
		int count = ParamData.RewardDataList.Count;
		float num = (float)Math.Min(CurrentFinishedRewardCount, count - 1) * RewardWidth;
		float num2 = LineWidth * (float)count * Math.Min(percent, 1f);
		float stretchRight = MaxProgressWidth - num - num2;
		ProgressBarItem.SetStretchRight(stretchRight);
	}

	private void StartProgressAnimate(int goalValue)
	{
		GoalValue = goalValue;
		CurrentSaveValue = CurrentValue;
		AnimateRunTime = 0.0;
		IsShowAnimate = true;
	}

	private void EndProgressAnimate()
	{
		IsShowAnimate = false;
		CurrentValue = GoalValue;
		float progressBarPercent = MathUtils.Instance.Clamp((float)GoalValue / (float)ParamData.MaxValue, 0f, 1f);
		RefreshAllRewardItem();
		SetProgressBarPercent(progressBarPercent);
	}

	private MapAreaRewardItem OnCreateRewardItem()
	{
		UUISprite sprite = GetSprite(2);
		UUIItem item = GetItem(1);
		UUIItem item2 = GetItem(5);
		UUISprite sprite2 = GetSprite(6);
		LguiUtil.Instance.CopyItem((UUIItem)(object)sprite2, (USceneComponent?)(object)item2);
		LguiUtil.Instance.CopyItem((UUIItem)(object)sprite, (USceneComponent?)(object)item);
		return new MapAreaRewardItem(ParamData.GetRewardCallback, OpenRewardCallback);
	}

	private void OpenRewardCallback(RewardPopupData data)
	{
		RewardPopup?.Refresh(data);
	}
}
