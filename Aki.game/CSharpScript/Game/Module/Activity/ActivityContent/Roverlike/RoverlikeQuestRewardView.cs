using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeQuestRewardView : UiViewBase
{
	private class EComponent
	{
		public const int Caption = 0;

		public const int TaskScroll = 1;

		public const int TaskItem = 2;

		public const int RestTime = 3;

		public const int Progress = 4;

		public const int SpRewardBtn = 5;
	}

	private PopupCaptionItem? Caption;

	private GenericScrollViewNew<RoverlikeQuestRewardItem, int>? TaskScroll;

	public RoverlikeQuestRewardView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnSpRewardBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Caption = new PopupCaptionItem(GetItem(0));
		Caption.SetCloseCallBack(() =>
		{
			CloseMe();
		});
		TaskScroll = new GenericScrollViewNew<RoverlikeQuestRewardItem, int>(GetScrollViewWithScrollbar(1), CreateTaskItem);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RoverlikeQuestTaskUpdate, (Action)OnQuestTaskUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoverlikeQuestTaskUpdate, (Action)OnQuestTaskUpdate);
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
	}

	private RoverlikeQuestRewardItem CreateTaskItem()
	{
		return new RoverlikeQuestRewardItem();
	}

	private void RefreshView()
	{
		RoverlikeActivityData currentActivityData = RoverlikeActivityController.Instance.GetCurrentActivityData();
		if (currentActivityData != null)
		{
			List<int> sortedTaskIdList = currentActivityData.QuestData.GetSortedTaskIdList();
			TaskScroll.RefreshByData(sortedTaskIdList);
			TaskScroll.PlayTurnAnimation();
			RefreshRestTime();
			RefreshProgress();
		}
	}

	private void RefreshRestTime()
	{
		UUIText text = GetText(3);
		if (text != null)
		{
			RoverlikeActivityData currentActivityData = RoverlikeActivityController.Instance.GetCurrentActivityData();
			if (currentActivityData == null)
			{
				text.SetText("", true);
				return;
			}
			string item = ActivityModel.Instance.GetTimeVisibleAndRemainTime(currentActivityData).Item2;
			text.SetText(item, true);
		}
	}

	private void RefreshProgress()
	{
		UUIText text = GetText(4);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	private void OnQuestTaskUpdate()
	{
		RefreshView();
	}

	private void OnSpRewardBtnClick()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		RoverlikeActivityData currentActivityData = RoverlikeActivityController.Instance.GetCurrentActivityData();
		if (currentActivityData != null)
		{
			Nullable activityParamConfig = RoverlikeConfig.Instance.GetActivityParamConfig(currentActivityData.Id);
			int num;
			if (!activityParamConfig.HasValue)
			{
				num = 0;
			}
			else
			{
				RoverRogueActivity valueOrDefault = activityParamConfig.GetValueOrDefault();
				num = valueOrDefault.TaskCoreReward;
			}
			int num2 = num;
			if (num2 > 0)
			{
				ItemController.Instance.OpenTitleTipsByItemId(num2);
			}
		}
	}
}
