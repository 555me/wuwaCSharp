using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FeiXue;

public class FeiXuePreheatRewardView : UiTickViewBase
{
	private ActivityFeiXuePreheatData? ActivityData;

	private GenericScrollViewNew<FeiXuePreheatTaskItem, FeiXuePreheatTaskData> TaskLayout;

	public FeiXuePreheatRewardView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		ActivityData = OpenParam as ActivityFeiXuePreheatData;
		new PopupCaptionItem(GetItem(0)).SetCloseCallBack(OnCloseBtnClick);
		TaskLayout = new GenericScrollViewNew<FeiXuePreheatTaskItem, FeiXuePreheatTaskData>(GetScrollViewWithScrollbar(1), CreateTaskItem);
		RefreshTaskLayout(isPlayAnim: true);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnRefreshCommonActivityRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new Action<int>(OnRefreshCommonActivityRedDot));
	}

	protected override void OnTick(float delta)
	{
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(ActivityData.EndShowTime, localTextNew);
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(remainTimeText, true);
		}
	}

	private void OnRefreshCommonActivityRedDot(int id)
	{
		if (id == ActivityData.Id)
		{
			RefreshTaskLayout();
		}
	}

	private void RefreshTaskLayout(bool isPlayAnim = false)
	{
		TaskLayout.RefreshByData(ActivityData.GetTaskDataSortList(), () =>
		{
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
			if (scrollViewWithScrollbar != null)
			{
				((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollProgress(0f);
			}
		}, isPlayAnim);
	}

	private FeiXuePreheatTaskItem CreateTaskItem()
	{
		return new FeiXuePreheatTaskItem
		{
			OnRewardBtnClick = OnRewardBtnClick
		};
	}

	private void OnRewardBtnClick()
	{
		ActivityFeiXuePreheatController.Instance.RequestTaskReward(ActivityData.Id);
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
