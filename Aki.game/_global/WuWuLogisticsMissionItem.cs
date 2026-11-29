using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WuWuLogisticsMissionItem : GridProxyAbstract<int>
{
	private int TaskId;

	private Action<int> ClickCallback = (int _) =>
	{
	};

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	protected ButtonItem? ConfirmQuick;

	private bool IsHadReward;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIScrollViewWithScrollbarComponent)),
			(3, typeof(UUIExtendToggle)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(2), InitGridItem);
		ConfirmQuick = new ButtonItem(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(6)).RootUIComp));
		ConfirmQuick.SetFunction(OnClickReceive);
	}

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	private CommonItemSmallItemGrid InitGridItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) => IsHadReward
		};
	}

	public override void Refresh(int taskId, bool isSelected, int gridIndex)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		TaskId = taskId;
		IsHadReward = false;
		Nullable weekTaskById = WuWuLogisticsConfig.Instance.GetWeekTaskById(taskId);
		if (!weekTaskById.HasValue)
		{
			return;
		}
		UUIText? text = GetText(0);
		WuWuWeekTask value;
		if (text != null)
		{
			value = weekTaskById.Value;
			text.ShowTextNew(value.Title);
		}
		int activityId = WuWuLogisticsActivityController.Instance.ActivityId;
		WuWuTaskData wuWuTaskData = (ActivityModel.Instance.GetActivityById(activityId) as WuWuLogisticsActivityData)?.GetTaskById(taskId);
		if (wuWuTaskData == null)
		{
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
			UpdateStateInfoItem(EWuWuTaskState.Running);
			value = weekTaskById.Value;
			RefreshRewardItems(value.DropId);
			return;
		}
		IsHadReward = wuWuTaskData.IsRewarded;
		value = weekTaskById.Value;
		RefreshRewardItems(value.DropId);
		int progress = wuWuTaskData.Progress;
		int targetProgress = wuWuTaskData.TargetProgress;
		value = weekTaskById.Value;
		string conditionProgress = GetConditionProgress((EWuWuTaskConditionProgressShowType)value.ProgressType, progress, targetProgress);
		UUIText? text3 = GetText(1);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(true);
		}
		UUIText? text4 = GetText(1);
		if (text4 != null)
		{
			text4.SetText(conditionProgress, true);
		}
		UpdateStateInfoItem(wuWuTaskData.State);
	}

	private void UpdateStateInfoItem(EWuWuTaskState state)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = state == EWuWuTaskState.Running;
		bool flag = state == EWuWuTaskState.Finish;
		bool flag2 = state == EWuWuTaskState.Taken;
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(flag | flag2);
		}
		UUIItem? item3 = GetItem(7);
		if (item3 != null)
		{
			item3.SetUIActive(flag2);
		}
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag);
		}
		ConfirmQuick?.SetRedDotVisible(flag);
	}

	private string? GetConditionProgress(EWuWuTaskConditionProgressShowType type, int progress, int target)
	{
		return type switch
		{
			EWuWuTaskConditionProgressShowType.ShowCompleteCount => $"{progress}", 
			EWuWuTaskConditionProgressShowType.ShowTargetConditionProgress => $"{progress}/{target}", 
			_ => null, 
		};
	}

	private void RefreshRewardItems(int dropId)
	{
		if (dropId > 0)
		{
			List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(dropId);
			RewardScrollView?.RefreshByData(dropPackagePreviewItemList);
		}
	}

	private void OnClickReceive(int data)
	{
		ClickCallback?.Invoke(TaskId);
	}
}
