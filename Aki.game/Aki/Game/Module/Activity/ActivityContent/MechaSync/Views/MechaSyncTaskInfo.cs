using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync.Views;

public class MechaSyncTaskInfo : UiPanelBase
{
	private enum EComponents
	{
		BtnSelf,
		ItemRedDot,
		TxtTaskProgressNum,
		TxtTimeCountDown
	}

	private ActivityMechaSyncData? ActivityData;

	private TimerHandle? CountDownTimerHandle;

	private const float CountDownInterval = 1000f;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickSelf));
		BtnBindInfo = list2;
	}

	protected override void OnAfterShow()
	{
		RefreshView();
		StartCountDownTimer();
	}

	protected override void OnBeforeDestroy()
	{
		StopCountDownTimer();
	}

	public void SetData(ActivityMechaSyncData data)
	{
		ActivityData = data;
	}

	public void RefreshView()
	{
		RefreshTaskProgress();
		RefreshRedDot();
		RefreshCountDown();
	}

	private void RefreshTaskProgress()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<ConditionTask> readOnlyList = ActivityData?.GetConditionTasks() ?? Array.Empty<ConditionTask>();
		int num = 0;
		foreach (ConditionTask item in readOnlyList)
		{
			if ((int)item.Status != 0)
			{
				num++;
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "MechaSync_TaskTargetAward", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, readOnlyList.Count }));
	}

	private void RefreshRedDot()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(ActivityData?.HasClaimableTaskReward ?? false);
		}
	}

	private void RefreshCountDown()
	{
		double remainTime = Math.Max((double)(ActivityData?.EndOpenTime ?? 0) - TimeUtil.Instance.GetServerTime(), 0.0);
		string text = TimeUtil.Instance.GetRemainTimeDataFormat3(remainTime).CountDownText ?? string.Empty;
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}

	private void StartCountDownTimer()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		StopCountDownTimer();
		CountDownTimerHandle = TimerSystem.RealTimeInstance.Forever((TTimerAction)OnCountDownTick, 1000f, 1f, (Stat)null, (string)null, true);
	}

	private void StopCountDownTimer()
	{
		if (CountDownTimerHandle != null && TimerSystem.RealTimeInstance.Has(CountDownTimerHandle))
		{
			TimerSystem.RealTimeInstance.Remove(CountDownTimerHandle);
		}
		CountDownTimerHandle = null;
	}

	private void OnCountDownTick(float _)
	{
		RefreshCountDown();
	}

	private void OnClickSelf()
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityMechaSyncRewardView);
	}
}
