using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.FlagChallenge;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeRewardView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private int ActivityId;

	private PopupCaptionItem PopupCaption;

	private GenericScrollViewNew<FlagChallengeRewardItem, FlagChallengeTaskData> RewardScroll;

	private UUIText? TimeText;

	private ActivityFlagChallengeData? ActivityData;

	private string RemainTimeFormatText = "";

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
		ActivityId = (int)OpenParam;
		PopupCaption = new PopupCaptionItem(GetItem(0));
		PopupCaption.SetCloseCallBack(OnBtnClose);
		if (FlagChallengeConfig.Instance.GetRewardHelpId() != 0)
		{
			PopupCaption.SetHelpBtnActive(state: true);
			PopupCaption.SetHelpCallBack(OnBtnHelp);
		}
		else
		{
			PopupCaption.SetHelpBtnActive(state: false);
		}
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		RewardScroll = new GenericScrollViewNew<FlagChallengeRewardItem, FlagChallengeTaskData>(scrollViewWithScrollbar, CreateRewardItem, gridActor);
		RefreshScrollView();
		TimeText = GetText(3);
		ActivityData = ActivityModel.Instance.GetActivityById(ActivityId) as ActivityFlagChallengeData;
		RemainTimeFormatText = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
		RefreshRemainTime();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnFlagChallengeTaskUpdate, OnTaskUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnFlagChallengeTaskUpdate, (Delegate)new Action<int>(OnTaskUpdate));
	}

	protected override void OnTick(float delta)
	{
		RefreshRemainTime();
	}

	private void RefreshRemainTime()
	{
		if (TimeText != null && ActivityData != null)
		{
			string remainTimeText = ActivityModel.Instance.GetRemainTimeText(ActivityData.EndShowTime, RemainTimeFormatText);
			TimeText.SetText(remainTimeText, true);
		}
	}

	private void RefreshScrollView()
	{
		List<FlagChallengeTaskData> taskDataList = FlagChallengeModel.Instance.GetFlagChallengeData(ActivityId).GetTaskDataList();
		RewardScroll.RefreshByData(taskDataList, null, playGridAnim: true);
	}

	private void OnBtnClose()
	{
		CloseMe();
	}

	private FlagChallengeRewardItem CreateRewardItem()
	{
		FlagChallengeRewardItem flagChallengeRewardItem = new FlagChallengeRewardItem();
		flagChallengeRewardItem.SetReceiveCallback(OnReceiveCallback);
		return flagChallengeRewardItem;
	}

	private void OnBtnHelp()
	{
		int rewardHelpId = FlagChallengeConfig.Instance.GetRewardHelpId();
		HelpController.Instance.OpenHelpById(rewardHelpId);
	}

	private void OnReceiveCallback(FlagChallengeTaskData taskData)
	{
		List<int> canReceiveTaskIdList = FlagChallengeModel.Instance.GetFlagChallengeData(ActivityId).GetCanReceiveTaskIdList();
		FlagChallengeController.Instance.RequestFlagChallengeReward(ActivityId, canReceiveTaskIdList);
	}

	private void OnTaskUpdate(int activityId)
	{
		if (activityId == ActivityId)
		{
			RefreshScrollView();
		}
	}
}
