using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameRewardEntryPanel : UiPanelBase
{
	private enum EComponents
	{
		Button,
		LimitedTimeText,
		RedDot,
		LevelProgressText,
		LimitedTimeRoot
	}

	private const string LevelProgressTextKey = "PrefabTextItem_274808505_Text";

	private TimerHandle? RefreshTimer;

	private int ActivityId;

	private Action? OnClick;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnButtonClicked));
		BtnBindInfo = list2;
	}

	internal void SetData(int activityId, Action onClick)
	{
		ActivityId = activityId;
		OnClick = onClick;
		Refresh();
	}

	internal void SetRedDotVisible(bool visible)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(visible);
		}
	}

	internal void Refresh()
	{
		DiceGameActivityData activityData = DiceGameController.Instance.GetActivityData(ActivityId);
		RefreshLevelProgress();
		bool flag = activityData != null && activityData.EndLimitTime > 0 && activityData.CheckIfInLimitTime();
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			string remainTimeText = ActivityModel.Instance.GetRemainTimeText(activityData.EndLimitTime, "{0}");
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "Level_Text_New", new _003C_003Ez__ReadOnlySingleElementList<object>(remainTimeText));
		}
	}

	private void RefreshLevelProgress()
	{
		IReadOnlyList<ActivityBpLevelConfig> levels = ActivityBpConfig.Instance.GetActivity(ActivityId)?.BpLevels;
		(int, int) levelProgress = GetLevelProgress((ActivityModel.Instance.GetBpData(ActivityId)?.Bp?.BpLevel).GetValueOrDefault(), levels);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "PrefabTextItem_274808505_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { levelProgress.Item1, levelProgress.Item2 }));
	}

	internal static (int Level, int MaxLevel) GetLevelProgress(int currentLevel, IReadOnlyList<ActivityBpLevelConfig>? levels)
	{
		int num = 0;
		if (levels != null)
		{
			foreach (ActivityBpLevelConfig level in levels)
			{
				num = Math.Max(num, level.Level);
			}
		}
		return (Level: Math.Clamp(currentLevel, 0, num), MaxLevel: num);
	}

	protected override void OnAfterShow()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		ClearRefreshTimer();
		RefreshTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnTimerRefresh, 1000f, 1f, (Stat)null, (string)null, true);
		Refresh();
	}

	protected override void OnBeforeHide()
	{
		ClearRefreshTimer();
	}

	protected override void OnBeforeDestroy()
	{
		ClearRefreshTimer();
		OnClick = null;
	}

	private void ClearRefreshTimer()
	{
		if (RefreshTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(RefreshTimer);
			RefreshTimer = null;
		}
	}

	private void OnTimerRefresh(float gap)
	{
		Refresh();
	}

	private void OnButtonClicked()
	{
		OnClick?.Invoke();
	}
}
