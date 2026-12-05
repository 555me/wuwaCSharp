using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityCorniceMeetingRewardItem : UiPanelBase, IGridProxy<ActivityCorniceMeetingRewardItemData>
{
	private class EComponents
	{
		public const int Title = 0;

		public const int ItemScroller = 1;

		public const int UnFinishedText = 2;

		public const int SprDone = 3;

		public const int FinishButton = 4;

		public const int FinishedItem = 5;
	}

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	private int CurrentScore;

	private Action? OnClickFinishBtnCb;

	public IScrollViewDelegate<IGridProxy<ActivityCorniceMeetingRewardItemData>, ActivityCorniceMeetingRewardItemData> ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	public object GetKey(ActivityCorniceMeetingRewardItemData data, int gridIndex)
	{
		return null;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickFinishButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(scrollViewWithScrollbar, CreatePropItem);
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	private CommonItemSmallItemGrid CreatePropItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void OnClickFinishButton()
	{
		OnClickFinishBtnCb?.Invoke();
	}

	public void Refresh(ActivityCorniceMeetingRewardItemData data, bool isSelected, int gridIndex)
	{
		CurrentScore = data.RewardId;
		OnClickFinishBtnCb = data.OnClickFinishBtnCb;
		RefreshTitle();
		RefreshReward();
		RefreshContentState();
	}

	public void Clear()
	{
	}

	private void RefreshTitle()
	{
		LguiUtil.Instance.SetLocalText(GetText(0), ActivityCorniceMeetingController.Instance.GetCurrentActivityData().TaskTitleTextId, new _003C_003Ez__ReadOnlySingleElementList<object>(CurrentScore.ToString()));
	}

	private void RefreshReward()
	{
		ActivityCorniceMeetingData? currentActivityData = ActivityCorniceMeetingController.Instance.GetCurrentActivityData();
		List<TItem> scoreIndexPreviewItem = currentActivityData.GetScoreIndexPreviewItem(currentActivityData.CurrentSelectLevelPlayId, CurrentScore);
		RewardScrollView.RefreshByData(scoreIndexPreviewItem);
	}

	private void RefreshContentState()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		ActivityCorniceMeetingData? currentActivityData = ActivityCorniceMeetingController.Instance.GetCurrentActivityData();
		ECorniceMeetingRewardState rewardState = currentActivityData.GetRewardState(currentActivityData.CurrentSelectLevelPlayId, GridIndex);
		((UUIItem)GetText(2)).SetUIActive(false);
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(false);
		GetItem(5).SetUIActive(false);
		((UUIItem)GetSprite(3)).SetUIActive(false);
		switch (rewardState)
		{
		case ECorniceMeetingRewardState.Unfinished:
			((UUIItem)GetText(2)).SetUIActive(true);
			break;
		case ECorniceMeetingRewardState.Finished:
			GetItem(5).SetUIActive(true);
			((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(true);
			break;
		case ECorniceMeetingRewardState.Rewarded:
			((UUIItem)GetSprite(3)).SetUIActive(true);
			break;
		}
	}
}
