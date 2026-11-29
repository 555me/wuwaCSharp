using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityCorniceMeetingMainView(UiViewInfo info) : UiViewBase(info)
{
	private class EActivityCorniceMeetingMainViewComponents
	{
		public const int CaptionItem = 0;

		public const int LoopScrollViewItem = 1;

		public const int LoopScrollItem = 2;

		public const int PanelLock = 3;

		public const int PanelRewardLayout = 4;

		public const int TxtBestScore = 5;

		public const int TxtBestTime = 6;

		public const int BtnChallenge = 7;

		public const int LockText = 8;

		public const int PanelTime = 9;

		public const int PreRedDotItem = 10;

		public const int NextRedDotItem = 11;

		public const int PanelScore = 12;
	}

	private PopupCaptionItem? CaptionItem;

	private ActivityCorniceMeetingLevelEntryData? CurrentActivity;

	private LoopScrollView<ActivityCorniceMeetingTabItem, int>? TabLoopScrollView;

	private GenericLayout<ActivityCorniceMeetingRewardItem, ActivityCorniceMeetingRewardItemData>? RewardLayout;

	private TimerHandle? RefreshTimer;

	private readonly List<ActivityCorniceMeetingTabItem> TabItemProxyList = new List<ActivityCorniceMeetingTabItem>();

	private bool IsLastShow;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnClickBtnChallenge));
		BtnBindInfo = list2;
	}

	private void OnClickBtnChallenge()
	{
		ActivityCorniceMeetingData currentActivityData = ActivityCorniceMeetingController.Instance.GetCurrentActivityData();
		if (currentActivityData.GetIsShow(currentActivityData.CurrentSelectLevelPlayId))
		{
			ActivityCorniceMeetingLevelEntryData levelEntryData = currentActivityData.GetLevelEntryData(currentActivityData.CurrentSelectLevelPlayId);
			if (levelEntryData != null)
			{
				int markId = levelEntryData.GetMarkId();
				WorldMapViewOpenParams data = new WorldMapViewOpenParams
				{
					MarkId = markId,
					MarkType = EMarkType.CorniceMeeting,
					OpenFogId = 0
				};
				WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
			}
		}
	}

	protected override void OnStart()
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
		ActivityCorniceMeetingData currentActivityData = ActivityCorniceMeetingController.Instance.GetCurrentActivityData();
		CurrentActivity = currentActivityData.GetLevelEntryData(currentActivityData.GetDefaultSelectLevelPlayId());
		RewardLayout = new GenericLayout<ActivityCorniceMeetingRewardItem, ActivityCorniceMeetingRewardItemData>((UUILayoutBase)(object)GetVerticalLayout(4), CreateTaskItem);
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		TabLoopScrollView = new LoopScrollView<ActivityCorniceMeetingTabItem, int>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateActivityItem);
		InitCaptionItem();
		RefreshTimer = TimerSystem.Instance.Forever((TTimerAction)OnTimerRefresh, 1000f, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityCorniceMeetingController.Instance.GetCurrentActivityData().Id);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnClickActivityCorniceMeetingTab, OnClickActivityCorniceMeetingTab);
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
		EventSystem.Instance.Add<int>(EEventName.RefreshCorniceMeetingRedDot, RefreshTabState);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnClickActivityCorniceMeetingTab, (Delegate)new Action<int>(OnClickActivityCorniceMeetingTab));
		EventSystem.Instance.Remove(EEventName.OnActivityClose, (Delegate)new Action<IReadOnlySet<int>>(OnActivityClose));
		EventSystem.Instance.Remove(EEventName.RefreshCorniceMeetingRedDot, (Delegate)new Action<int>(RefreshTabState));
	}

	private void RefreshTabState(int i)
	{
		int selectedGridIndex = TabLoopScrollView.GetSelectedGridIndex();
		TabLoopScrollView.RefreshGridProxy(selectedGridIndex);
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		if (closeActivities.Contains(ActivityCorniceMeetingController.Instance.ActivityId))
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ActivityEnd);
			confirmBoxDataNew.FunctionMap[1] = confirmCallback;
			confirmBoxDataNew.FunctionMap[0] = confirmCallback;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		void confirmCallback()
		{
			CloseMe();
		}
	}

	private void OnClickActivityCorniceMeetingTab(int levelPlayId)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		ActivityCorniceMeetingData currentActivityData = ActivityCorniceMeetingController.Instance.GetCurrentActivityData();
		currentActivityData.CurrentSelectLevelPlayId = levelPlayId;
		CurrentActivity = currentActivityData.GetLevelEntryData(levelPlayId);
		RefreshRewardView();
		RefreshContainer();
		RefreshBestScore();
		PlaySequenceAsync("Switch", blockClick: true);
	}

	protected override void OnBeforeShow()
	{
		RefreshLoopScrollView();
		RefreshRewardView();
		RefreshContainer();
		RefreshBestScore();
	}

	protected override void OnBeforeDestroy()
	{
		if (RefreshTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(RefreshTimer);
			RefreshTimer = null;
		}
		RedDotController.Instance.UnBindRedDot(ERedDotName.ActivityCorniceMeeting);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityCorniceMeetingController.Instance.GetCurrentActivityData().Id);
	}

	private void InitCaptionItem()
	{
		ActivityCorniceMeetingData currentActivityData = ActivityCorniceMeetingController.Instance.GetCurrentActivityData();
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnClickBackBtn);
		CaptionItem.SetHelpCallBack(OnClickMoreButton);
		CaptionItem.SetTitle(currentActivityData.GetTitle());
	}

	private ActivityCorniceMeetingTabItem CreateActivityItem()
	{
		ActivityCorniceMeetingTabItem activityCorniceMeetingTabItem = new ActivityCorniceMeetingTabItem();
		TabItemProxyList.Add(activityCorniceMeetingTabItem);
		return activityCorniceMeetingTabItem;
	}

	private ActivityCorniceMeetingRewardItem CreateTaskItem()
	{
		return new ActivityCorniceMeetingRewardItem();
	}

	private void OnClickBackBtn()
	{
		CloseMe();
	}

	private void OnClickMoreButton()
	{
		int helpId = ActivityCorniceMeetingController.Instance.GetCurrentActivityData().GetHelpId();
		HelpController.Instance.OpenHelpById(helpId);
	}

	private void OnTimerRefresh(float _)
	{
		RefreshCountDownText();
		ActivityCorniceMeetingData currentActivityData = ActivityCorniceMeetingController.Instance.GetCurrentActivityData();
		if (currentActivityData != null)
		{
			bool isShow = currentActivityData.GetIsShow(currentActivityData.CurrentSelectLevelPlayId);
			if (isShow && IsLastShow != isShow)
			{
				int selectedGridIndex = TabLoopScrollView.GetSelectedGridIndex();
				TabLoopScrollView.RefreshGridProxy(selectedGridIndex);
				RefreshBestScore();
				RefreshContainer();
			}
			IsLastShow = isShow;
		}
	}

	private void RefreshCountDownText()
	{
		ActivityCorniceMeetingData currentActivityData = ActivityCorniceMeetingController.Instance.GetCurrentActivityData();
		if (!currentActivityData.GetIsShow(currentActivityData.CurrentSelectLevelPlayId))
		{
			ActivityCorniceMeetingLevelEntryData levelEntryData = currentActivityData.GetLevelEntryData(currentActivityData.CurrentSelectLevelPlayId);
			string remainTimeText = GetRemainTimeText(levelEntryData.UnlockTime / 1000, "ActiveToOpenTime");
			GetText(8).SetText(remainTimeText, true);
		}
	}

	private string GetRemainTimeText(float dataTime, string timeText)
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		double remainTime = (double)(int)dataTime - serverTime;
		ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3(remainTime);
		return ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById(timeText), (string)null).Replace("{0}", remainTimeDataFormat.CountDownText);
	}

	private void RefreshRewardView()
	{
		List<int> rewardList = CurrentActivity.GetRewardList();
		List<ActivityCorniceMeetingRewardItemData> list = new List<ActivityCorniceMeetingRewardItemData>(rewardList.Count);
		for (int i = 0; i < rewardList.Count; i++)
		{
			list.Add(new ActivityCorniceMeetingRewardItemData
			{
				RewardId = rewardList[i],
				OnClickFinishBtnCb = OnClickGetReward
			});
		}
		RewardLayout.RefreshByData(list);
	}

	private void OnClickGetReward()
	{
		ActivityCorniceMeetingData currentActivityData = ActivityCorniceMeetingController.Instance.GetCurrentActivityData();
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		int levelPlayId = TabItemProxyList[TabLoopScrollView.GetSelectedGridIndex()].LevelPlayId;
		ActivityCorniceMeetingLevelEntryData levelEntryData = currentActivityData.GetLevelEntryData(levelPlayId);
		if (levelEntryData == null)
		{
			return;
		}
		List<int> rewardList = levelEntryData.GetRewardList();
		for (int i = 0; i < rewardList.Count; i++)
		{
			if (currentActivityData.GetRewardState(levelPlayId, i) == ECorniceMeetingRewardState.Finished)
			{
				if (dictionary.ContainsKey(levelPlayId))
				{
					dictionary[levelPlayId].Add(i);
					continue;
				}
				dictionary[levelPlayId] = new List<int> { i };
			}
		}
		ActivityCorniceMeetingController.Instance.MultiCorniceMeetingRewardRequest(currentActivityData.Id, dictionary, () =>
		{
			RefreshRewardView();
			RefreshLoopScrollView();
		});
	}

	private void RefreshLoopScrollView()
	{
		ActivityCorniceMeetingData activityData = ActivityCorniceMeetingController.Instance.GetCurrentActivityData();
		List<int> levelPlayIdList = activityData.GetLevelPlayIdList();
		TabLoopScrollView.BindOnScrollValueChanged((FVector2D progress) =>
		{
			bool uIActive = false;
			bool uIActive2 = false;
			for (int i = 0; i < TabItemProxyList.Count; i++)
			{
				ActivityCorniceMeetingTabItem activityCorniceMeetingTabItem = TabItemProxyList[i];
				if (activityCorniceMeetingTabItem != null)
				{
					ActivityCorniceMeetingLevelEntryData levelEntryData = ActivityCorniceMeetingController.Instance.GetCurrentActivityData().GetLevelEntryData(activityCorniceMeetingTabItem.LevelPlayId);
					if (levelEntryData != null)
					{
						if (levelEntryData.GetRedDot() && i < TabLoopScrollView.GetDisplayGridStartIndex())
						{
							uIActive = true;
						}
						if (levelEntryData.GetRedDot() && i > TabLoopScrollView.GetDisplayGridEndIndex())
						{
							uIActive2 = true;
						}
					}
				}
			}
			GetItem(10).SetUIActive(uIActive);
			GetItem(11).SetUIActive(uIActive2);
		});
		TabLoopScrollView.RefreshByData(levelPlayIdList, keepContentPosition: false, () =>
		{
			TabLoopScrollView?.SelectGridProxy(activityData.GetSelectLevelPlayIdIndex());
		});
	}

	private void RefreshContainer()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		ActivityCorniceMeetingData? currentActivityData = ActivityCorniceMeetingController.Instance.GetCurrentActivityData();
		bool isShow = currentActivityData.GetIsShow(currentActivityData.CurrentSelectLevelPlayId);
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(4);
		if (verticalLayout != null)
		{
			((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(isShow);
		}
		GetItem(3).SetUIActive(!isShow);
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(isShow);
		}
	}

	private void RefreshBestScore()
	{
		ActivityCorniceMeetingData? currentActivityData = ActivityCorniceMeetingController.Instance.GetCurrentActivityData();
		ActivityCorniceMeetingLevelEntryData levelEntryData = currentActivityData.GetLevelEntryData(currentActivityData.CurrentSelectLevelPlayId);
		string timeString = TimeUtil.Instance.GetTimeString(levelEntryData.RemainTime);
		if (levelEntryData != null && levelEntryData.MaxScore == 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "ActivityCorniceMeetingScoreNoRecord");
		}
		else
		{
			int maxScore = levelEntryData.MaxScore;
			int num = levelEntryData?.GetMaxScoreConfig() ?? 0;
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "Text_ItemCost_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				((maxScore > num) ? num : maxScore).ToString(),
				num.ToString()
			}));
		}
		GetItem(9).SetUIActive(levelEntryData.IsAllFinished());
		GetText(6).SetText(timeString, true);
		GetItem(12).SetUIActive(levelEntryData.IsUnlock());
	}
}
