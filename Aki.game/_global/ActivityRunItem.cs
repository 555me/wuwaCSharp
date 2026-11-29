using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityRunItem : UiPanelBase, IGridProxy<int>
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

	public IScrollViewDelegate<IGridProxy<int>, int>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	public object GetKey(int data, int gridIndex)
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
		AddEventListener();
	}

	protected void AddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnGetRunActivityReward, OnGetRunActivityReward);
	}

	protected void RemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnGetRunActivityReward, OnGetRunActivityReward);
	}

	private void OnGetRunActivityReward(int score)
	{
		if (score == CurrentScore)
		{
			RefreshContentState();
		}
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
		int scoreIndex = ActivityRunModel.Instance.GetActivityRunData(ActivityRunModel.Instance.CurrentSelectChallengeId).GetScoreIndex(CurrentScore);
		ActivityRunController.Instance.RequestTakeChallengeReward(ActivityRunModel.Instance.CurrentSelectChallengeId, scoreIndex);
	}

	public void Refresh(int data, bool isSelected, int gridIndex)
	{
		CurrentScore = data;
		RefreshTitle();
		RefreshReward();
		RefreshContentState();
	}

	public void Clear()
	{
	}

	private void RefreshTitle()
	{
		LguiUtil.Instance.SetLocalText(GetText(0), "ActivityRunPointNeed", new _003C_003Ez__ReadOnlySingleElementList<object>(CurrentScore.ToString()));
	}

	private void RefreshReward()
	{
		ActivityRunData activityRunData = ActivityRunModel.Instance.GetActivityRunData(ActivityRunModel.Instance.CurrentSelectChallengeId);
		int scoreIndex = activityRunData.GetScoreIndex(CurrentScore);
		List<TItem> scoreIndexPreviewItem = activityRunData.GetScoreIndexPreviewItem(scoreIndex);
		RewardScrollView.RefreshByData(scoreIndexPreviewItem);
	}

	private void RefreshContentState()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		ActivityRunData activityRunData = ActivityRunModel.Instance.GetActivityRunData(ActivityRunModel.Instance.CurrentSelectChallengeId);
		EActivityRunStateEnum scoreIndexCannotGetReward = activityRunData.GetScoreIndexCannotGetReward(activityRunData.GetScoreIndex(CurrentScore));
		((UUIItem)GetText(2)).SetUIActive(false);
		UUIItem val = ((ULGUIBehaviour)GetButton(4)).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(false);
		}
		GetItem(5).SetUIActive(false);
		((UUIItem)GetSprite(3)).SetUIActive(false);
		switch (scoreIndexCannotGetReward)
		{
		case EActivityRunStateEnum.UnFinished:
			((UUIItem)GetText(2)).SetUIActive(true);
			break;
		case EActivityRunStateEnum.CanGetReward:
		{
			GetItem(5).SetUIActive(true);
			UUIItem val2 = ((ULGUIBehaviour)GetButton(4)).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(true);
			}
			break;
		}
		case EActivityRunStateEnum.HaveGetReward:
			((UUIItem)GetSprite(3)).SetUIActive(true);
			break;
		}
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
	}
}
