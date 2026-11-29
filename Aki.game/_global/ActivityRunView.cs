using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class ActivityRunView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private class EComponents
	{
		public const int CaptionItem = 0;

		public const int LeftScroller = 1;

		public const int LeftItem = 2;

		public const int PnlRight = 3;

		public const int BestPointText = 4;

		public const int BestTimeText = 5;

		public const int BtnConfirm = 6;

		public const int RightScroller = 7;

		public const int RightItem = 8;

		public const int LockContainer = 9;

		public const int LockText = 10;

		public const int BtnUp = 11;

		public const int BtnDown = 12;

		public const int UpRed = 13;

		public const int DownRed = 14;

		public const int BestPointTextTitle = 15;

		public const int BestTimeTextTitle = 16;

		public const int TxtFunc = 17;
	}

	private const int TIMERGAP = 1000;

	private TimerHandle? RefreshTimer;

	private List<ActivityRunData>? ActivityRunDataArray;

	private ActivityRun? CurrentActivity;

	private GenericLayout<ActivityRunItem, int>? TaskScroller;

	private LoopScrollView<ActivityRunCycleItem, int>? ExhibitionView;

	private PopupCaptionItem? CaptionItem;

	private readonly Func<ActivityRunItem> CreateTaskItem = () => new ActivityRunItem();

	private readonly Func<ActivityRunCycleItem> CreateActivityItem = () => new ActivityRunCycleItem();

	private bool IsLastShow;

	protected override void OnRegisterComponent()
	{
		int num = 18;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickConfirmBtn));
		BtnBindInfo = list2;
	}

	private void InitCaptionItem()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnClickBackBtn);
		CaptionItem.SetHelpCallBack(OnClickMoreButton);
		CaptionItem.SetTitle(CurrentActivity.GetTitle());
	}

	protected override void OnStart()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		CurrentActivity = OpenParam as ActivityRun;
		ActivityRunDataArray = CurrentActivity.GetChallengeDataArray();
		InitCaptionItem();
		UUIVerticalLayout verticalLayout = GetVerticalLayout(7);
		TaskScroller = new GenericLayout<ActivityRunItem, int>((UUILayoutBase)(object)verticalLayout, CreateTaskItem);
		UActorComponent componentByClass = ((UActorComponent)GetItem(1)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILoopScrollViewComponent.StaticClass()));
		UUILoopScrollViewComponent scrollView = (UUILoopScrollViewComponent)(object)((componentByClass is UUILoopScrollViewComponent) ? componentByClass : null);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		ExhibitionView = new LoopScrollView<ActivityRunCycleItem, int>(scrollView, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateActivityItem);
		GetItem(2).SetUIActive(false);
		((ULGUIBehaviour)GetButton(11)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(false);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnSelectActivityRunChallengeItem, (Action)OnSelectActivityRunChallengeItem);
		EventSystem.Instance.Add<ActivityRunCycleItem>(EEventName.OnClickActivityRunChallenge, OnClickActivityRunChallenge);
		EventSystem.Instance.Add<int>(EEventName.OnGetRunActivityReward, OnGetRunActivityReward);
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnSelectActivityRunChallengeItem, (Action)OnSelectActivityRunChallengeItem);
		EventSystem.Instance.Remove<ActivityRunCycleItem>(EEventName.OnClickActivityRunChallenge, OnClickActivityRunChallenge);
		EventSystem.Instance.Remove<int>(EEventName.OnGetRunActivityReward, OnGetRunActivityReward);
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		if (closeActivities.Contains(CurrentActivity.Id))
		{
			Action value = () =>
			{
				CloseMe();
			};
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ActivityEnd);
			confirmBoxDataNew.FunctionMap[1] = value;
			confirmBoxDataNew.FunctionMap[0] = value;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void OnSelectActivityRunChallengeItem()
	{
		RefreshTaskScroller();
		RefreshConfirmButton();
		RefreshPointText();
		RefreshContainer();
		RefreshCountDownText();
		PlaySwitchAnimation();
	}

	private void RefreshContainer()
	{
		bool isShow = ActivityRunModel.Instance.GetActivityRunData(ActivityRunModel.Instance.CurrentSelectChallengeId).GetIsShow();
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(isShow);
		}
		GetItem(9).SetUIActive(!isShow);
	}

	private void RefreshConfirmButton()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		ActivityRunData activityRunData = ActivityRunModel.Instance.GetActivityRunData(ActivityRunModel.Instance.CurrentSelectChallengeId);
		if (activityRunData != null)
		{
			((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(activityRunData.GetIsShow());
		}
	}

	private void PlaySwitchAnimation()
	{
		if (UiViewSequence.HasSequenceNameInPlaying("Switch"))
		{
			UiViewSequence.ReplaySequence("Switch");
		}
		else
		{
			UiViewSequence.PlaySequence("Switch");
		}
	}

	private void OnClickActivityRunChallenge(ActivityRunCycleItem item)
	{
		ExhibitionView.ScrollToGridIndex(item.GridIndex);
	}

	private void OnGetRunActivityReward(int i)
	{
		ExhibitionView?.RefreshAllGridProxies();
	}

	private void OnClickConfirmBtn()
	{
		if (ActivityRunModel.Instance.GetActivityRunData(ActivityRunModel.Instance.CurrentSelectChallengeId).GetIsShow())
		{
			int activityRunMarkId = ActivityRunConfig.Instance.GetActivityRunMarkId(ActivityRunModel.Instance.CurrentSelectChallengeId);
			WorldMapViewOpenParams data = new WorldMapViewOpenParams
			{
				MarkId = activityRunMarkId,
				MarkType = EMarkType.Parkour,
				OpenFogId = 0
			};
			WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
		}
	}

	private void OnClickBackBtn()
	{
		CloseMe();
	}

	private void OnClickMoreButton()
	{
		OpenHelpView();
	}

	protected void OpenHelpView()
	{
		int helpId = CurrentActivity.GetHelpId();
		HelpController.Instance.OpenHelpById(helpId);
	}

	protected override void OnBeforeShow()
	{
		ActivityRunController.Instance.SelectDefaultChallengeId(CurrentActivity);
		RefreshActivityScroller();
		InitTimer();
	}

	private void InitTimer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		RefreshTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnTimerRefresh, 1000f, 1f, (Stat)null, (string)null, true);
	}

	private void OnTimerRefresh(float deltaTime)
	{
		RefreshCountDownText();
		ActivityRunData activityRunData = ActivityRunModel.Instance.GetActivityRunData(ActivityRunModel.Instance.CurrentSelectChallengeId);
		if (activityRunData != null)
		{
			bool isShow = activityRunData.GetIsShow();
			if (isShow && IsLastShow != isShow)
			{
				int selectedGridIndex = ExhibitionView.GetSelectedGridIndex();
				ExhibitionView.RefreshGridProxy(selectedGridIndex);
				RefreshTaskScroller();
				RefreshPointText();
				RefreshConfirmButton();
				RefreshContainer();
			}
			IsLastShow = isShow;
		}
	}

	private void RefreshCountDownText()
	{
		ActivityRunData activityRunData = ActivityRunModel.Instance.GetActivityRunData(ActivityRunModel.Instance.CurrentSelectChallengeId);
		if (!activityRunData.GetIsShow())
		{
			string remainTimeText = GetRemainTimeText(activityRunData.BeginOpenTime, "ActiveToOpenTime");
			GetText(10).SetText(remainTimeText, true);
		}
	}

	private string GetRemainTimeText(long dataTime, string timeText)
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		double num = (double)dataTime - serverTime;
		if (num <= 10.0)
		{
			num = 10.0;
		}
		ICountDown countDownData = TimeUtil.Instance.GetCountDownData(num);
		if (num >= 86400.0)
		{
			countDownData = TimeUtil.Instance.GetCountDownData(num, (ETimeType)3, (ETimeType)2);
		}
		return ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById(timeText), (string)null).Replace("{0}", countDownData.CountDownText);
	}

	private void RefreshActivityScroller()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		int count = ActivityRunDataArray.Count;
		List<int> list = new List<int>();
		for (int i = 0; i < count; i++)
		{
			list.Add(ActivityRunDataArray[i].Id);
		}
		UniTaskExtensions.ContinueWith(ExhibitionView.RefreshByDataAsync(list), (Action)(() =>
		{
			ExhibitionView.SelectGridProxy(ActivityRunModel.Instance.GetStartViewSelectIndex(), fireEvent: true);
		}));
	}

	private void RefreshTaskScroller()
	{
		ActivityRunData activityRunData = ActivityRunModel.Instance.GetActivityRunData(ActivityRunModel.Instance.CurrentSelectChallengeId);
		if (activityRunData != null)
		{
			List<int> scoreArray = activityRunData.GetScoreArray();
			TaskScroller.RefreshByData(scoreArray);
		}
	}

	private void RefreshPointText()
	{
		ActivityRunData activityRunData = ActivityRunModel.Instance.GetActivityRunData(ActivityRunModel.Instance.CurrentSelectChallengeId);
		if (activityRunData == null)
		{
			return;
		}
		LguiUtil.Instance.SetLocalText(GetText(15), "ActiveRunMaxPoint");
		LguiUtil.Instance.SetLocalText(GetText(16), "ActiveRunMinTime");
		if (activityRunData.GetMiniTime() == 0)
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById("ActivityRunNoPoint"), (string)null);
			UUIText? text = GetText(4);
			if (text != null)
			{
				text.SetText(localTextNew, true);
			}
			UUIText? text2 = GetText(5);
			if (text2 != null)
			{
				text2.SetText(localTextNew, true);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalText(GetText(15), "ActiveRunMaxPoint");
			UUIText? text3 = GetText(4);
			if (text3 != null)
			{
				text3.SetText(activityRunData.GetMaxScore().ToString(), true);
			}
			string timeString = TimeUtil.Instance.GetTimeString(activityRunData.GetMiniTime());
			UUIText? text4 = GetText(5);
			if (text4 != null)
			{
				text4.SetText(timeString.ToString(), true);
			}
		}
		GetText(17).ShowTextNew("ReadyToFightText");
	}

	protected override void OnBeforeDestroy()
	{
		if (RefreshTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(RefreshTimer);
			RefreshTimer = null;
		}
		RedDotController.Instance.UnBindRedDot(ERedDotName.ActivityRun);
	}
}
