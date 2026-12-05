using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BossPiling.View;

public class BossPilingTaskView : UiTickViewBase
{
	private enum EComponent
	{
		CaptionItem,
		TabContentItem,
		TabItem,
		RewardContentItem,
		RewardItem,
		TimeRemain
	}

	private PopupCaptionItem CaptionItem;

	private GenericLayout<BossPilingRewardTabItem, int> TabDataLayout;

	private BossPilingRewardTabItem? CurrentSelectTabItem;

	private GenericLayout<BossPilingRewardItem, ActivityRewardData> RewardLayout;

	private BossPilingActivityData ActivityData;

	public BossPilingTaskView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.OnBossPilingReward, (Action)RefreshRewardLayout);
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(() =>
		{
			CloseMe();
		});
		CaptionItem.SetTitleByTextIdAndArgNew("BossPilingActivity_RewardTitle");
		TabDataLayout = new GenericLayout<BossPilingRewardTabItem, int>((UUILayoutBase)(object)GetVerticalLayout(1), CreateRewardTabItem);
		RewardLayout = new GenericLayout<BossPilingRewardItem, ActivityRewardData>((UUILayoutBase)(object)GetVerticalLayout(3), CreateRewardItem);
		ActivityData = BossPilingModel.Instance.GetActivityData();
		(bool, string, long) timeVisibleAndRemainTime = ActivityModel.Instance.GetTimeVisibleAndRemainTime(ActivityData);
		bool item = timeVisibleAndRemainTime.Item1;
		string item2 = timeVisibleAndRemainTime.Item2;
		UUIText? text = GetText(5);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(item);
		}
		UUIText? text2 = GetText(5);
		if (text2 != null)
		{
			text2.SetText(item2, true);
		}
	}

	protected override void OnBeforeShow()
	{
		List<int> taskTabList = ActivityData.GetTaskTabList();
		TabDataLayout?.RefreshByData(taskTabList, null, playGridAnim: true);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		BossPilingModel.Instance.CloseActivityView(closeActivities);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnBossPilingReward, (Action)RefreshRewardLayout);
	}

	protected override void OnTick(float delta)
	{
		(bool, string, long) timeVisibleAndRemainTime = ActivityModel.Instance.GetTimeVisibleAndRemainTime(ActivityData);
		bool item = timeVisibleAndRemainTime.Item1;
		string item2 = timeVisibleAndRemainTime.Item2;
		UUIText? text = GetText(5);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(item);
		}
		UUIText? text2 = GetText(5);
		if (text2 != null)
		{
			text2.SetText(item2, true);
		}
	}

	private BossPilingRewardTabItem CreateRewardTabItem()
	{
		BossPilingRewardTabItem bossPilingRewardTabItem = new BossPilingRewardTabItem();
		bossPilingRewardTabItem.SetClickCallBack(ClickTabToggle);
		return bossPilingRewardTabItem;
	}

	private BossPilingRewardItem CreateRewardItem()
	{
		return new BossPilingRewardItem();
	}

	private void ClickTabToggle(BossPilingRewardTabItem item)
	{
		CurrentSelectTabItem?.SetToggleUnCheck();
		CurrentSelectTabItem = item;
		RefreshRewardLayout();
	}

	private void RefreshRewardLayout()
	{
		if (CurrentSelectTabItem == null)
		{
			return;
		}
		List<ActivityRewardData> taskGroupByLevel = ActivityData.GetTaskGroupByLevel(CurrentSelectTabItem.GetLevelId());
		RewardLayout?.RefreshByData(taskGroupByLevel, () =>
		{
			foreach (BossPilingRewardTabItem layoutItem in TabDataLayout.GetLayoutItemList())
			{
				layoutItem.RefreshRedDot();
			}
		}, playGridAnim: true);
	}
}
