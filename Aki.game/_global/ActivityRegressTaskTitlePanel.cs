using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityRegressTaskTitlePanel : UiPanelBase
{
	private class EComponents
	{
		public const int TxtTitle = 0;

		public const int TxtTips = 1;

		public const int TexBG1 = 2;

		public const int TexBG2 = 3;
	}

	private TimerHandle? TimerHandle;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnBeforeDestroy()
	{
		RemoveTimerCheck();
	}

	public void RefreshByData(ActivityRegressTaskDynamicData data)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		bool flag = data.TaskType != ERegressTaskType.Constant;
		GetItem(2).SetUIActive(flag);
		GetItem(3).SetUIActive(!flag);
		UUIText text = GetText(0);
		string textStringId = ((data.TaskType == ERegressTaskType.Constant) ? "RecallActivity_Task_Resident" : "RecallActivity_Task_Daily");
		LguiUtil.Instance.SetLocalTextNew(text, textStringId);
		UUIText? text2 = GetText(1);
		bool flag2 = data.TaskType == ERegressTaskType.Daily;
		((UUIItem)text2).SetUIActive(flag2);
		if (flag2)
		{
			RemoveTimerCheck();
			TimerHandle = TimerSystem.RealTimeInstance.Forever((TTimerAction)RefreshTimerView, (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
			RefreshTimerView(0f);
		}
	}

	private void RefreshTimerView(float _)
	{
		UUIText text = GetText(1);
		LguiUtil.Instance.SetLocalTextNew(text, "RecallActivity_Task_Daily_Countdown", new _003C_003Ez__ReadOnlySingleElementList<object>(ActivityRegressModel.Instance.ActivityData.GetNextRefreshTime()));
	}

	private void RemoveTimerCheck()
	{
		if (TimerHandle != null)
		{
			TimerSystem.RealTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}
}
