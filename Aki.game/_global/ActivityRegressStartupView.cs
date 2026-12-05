using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityRegressStartupView : UiViewBase
{
	private static class EComponents
	{
		public const int PnlHor = 0;

		public const int BtnContinue = 1;

		public const int NormalCoreCtrl = 2;

		public const int HyperCoreCtrl = 3;
	}

	private bool FormActityView;

	private RegressTransitionStateMachine? StateMachine;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	public ActivityRegressStartupView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnContinueBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RecallActivityInfoUpdate, (Action)RefreshReward);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RecallActivityInfoUpdate, (Action)RefreshReward);
	}

	protected override void OnStart()
	{
		FormActityView = OpenParam as bool? == true;
		StateMachine = new RegressTransitionStateMachine();
		RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(0), InitGridItem);
		ERegressGrade grade = ActivityRegressModel.Instance.Grade;
		RewardLayout.RefreshByData(GetRewardList(grade), () =>
		{
			foreach (CommonItemSmallItemGrid layoutItem in RewardLayout.GetLayoutItemList())
			{
				layoutItem.SetReceivedVisible(ActivityRegressModel.Instance.DisposableReward);
			}
		});
		GetItem(2).SetUIActive(grade == ERegressGrade.Normal);
		GetItem(3).SetUIActive(grade == ERegressGrade.Hyper);
	}

	protected override void OnBeforeShow()
	{
		ActivityRegressModel.Instance.AlreadyStartView = true;
		ActivityRegressModel.Instance.RecordActivityRecallSplashFirstShow();
		SplashScreenController.Instance.FinishCurTask(ESplashScreenSourceModuleType.Recall);
		StateMachine.Start();
	}

	protected override void OnBeforeDestroy()
	{
		StateMachine.ShutDown();
	}

	private CommonItemSmallItemGrid InitGridItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) => ActivityRegressModel.Instance.DisposableReward
		};
	}

	public List<TItem> GetRewardList(ERegressGrade grade)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Nullable regressDisposableReward = ActivityRegressConfig.Instance.GetRegressDisposableReward(ActivityRegressModel.Instance.ActivityId);
		if (!regressDisposableReward.HasValue)
		{
			return new List<TItem>();
		}
		RegressDisposableReward value;
		int num;
		if (grade != ERegressGrade.Hyper)
		{
			value = regressDisposableReward.Value;
			num = value.DropId;
		}
		else
		{
			value = regressDisposableReward.Value;
			num = value.HighDropId;
		}
		int id = num;
		return RewardConfig.Instance.GetDropPackagePreviewItemList(id);
	}

	public void GotoActivityViewAndCloseSelf()
	{
		ActivityRegressModel.Instance.SetFirstShowChecked();
		CloseMe();
		int activityId = ActivityRegressModel.Instance.ActivityId;
		if (activityId != 0 && !FormActityView)
		{
			ActivityController.Instance.OpenActivityById(activityId, EActivityViewOpenType.Other, null, (bool _) =>
			{
			});
		}
	}

	private void RefreshReward()
	{
		foreach (CommonItemSmallItemGrid layoutItem in RewardLayout.GetLayoutItemList())
		{
			layoutItem.SetReceivedVisible(ActivityRegressModel.Instance.DisposableReward);
		}
	}

	private void OnContinueBtnClick()
	{
		StateMachine.PlayNextState();
	}
}
