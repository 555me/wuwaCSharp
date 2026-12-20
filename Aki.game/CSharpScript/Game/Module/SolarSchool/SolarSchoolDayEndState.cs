using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.ActivityAction;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolDayEndState : SolarSchoolTaskStateBase
{
	private ESolarSchoolTimeTransition TransitionType;

	private int DayAdvanceCount;

	private int StartDayIndex;

	private int TargetDayIndex;

	private int NextSkippedDayIndex;

	private bool TransitionStarted;

	private bool CurrentDayFlushed;

	protected override void OnEnterState(ESolarSchoolStageStateType? prev)
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		SolarSchoolTimeData timeData = instance.TimeData;
		Log.Instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] DayEnd", new ReadOnlySpan<(string, object)>(("dayIndex", (object)timeData.DayIndex)));
		timeData.SyncDisplaySlot();
		TransitionType = ESolarSchoolTimeTransition.None;
		DayAdvanceCount = instance.GetDayEndAdvanceDays();
		StartDayIndex = timeData.DayIndex;
		TargetDayIndex = instance.GetDayEndTargetDayIndex();
		NextSkippedDayIndex = timeData.DayIndex + 1;
		TransitionStarted = false;
		CurrentDayFlushed = false;
		List<SolarSchoolActionBase> list = SolarSchoolSpecialBehaviorCenter.Instance.SettleDeadlineFailures(timeData.DayIndex);
		instance.SummaryRecordData.TrySettleMonth(timeData.DayIndex);
		instance.AdvanceBuffDays();
		int totalDay = instance.TotalDay;
		if (totalDay <= 0)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("activityId", instance.ActivityId);
			buffer[1] = ("dayIndex", timeData.DayIndex);
			instance2.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 总天数读取失败，跳过结局判定继续下一天，检查 SolarSchoolParam 的 TotalDays 配置", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (instance.IsLastDay(timeData.DayIndex))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("lastDayIndex", timeData.DayIndex);
			buffer2[1] = ("totalDay", totalDay);
			instance3.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 已到总天数，进入结局流程", (ReadOnlySpan<(string, object)>)buffer2);
			SolarSchoolController.Instance.FlushDayEndBatchSync();
			instance.ChangeState(ESolarSchoolStageStateType.Ending);
			return;
		}
		if (list.Count > 0)
		{
			RunTask(new SolarSchoolDayEndTask(list));
		}
		else
		{
			ContinueDayEnd(instance);
		}
	}

	protected override void OnTaskFinish(int taskId)
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		if (!TransitionStarted)
		{
			ContinueDayEnd(instance);
			return;
		}
		if (TransitionType == ESolarSchoolTimeTransition.DaySmall)
		{
			instance.SetDaySmallTransitionUnplayed();
		}
		bool flag = TransitionType == ESolarSchoolTimeTransition.DayBig;
		if (flag)
		{
			instance.ClearSlotTransitionUnplayed();
			instance.RootViewModel?.StopTimeSlotTransition?.Invoke();
		}
		int days = instance.ConsumeDayEndAdvanceDays();
		instance.TimeData.AdvanceDays(days);
		if (flag)
		{
			instance.RootViewModel?.SnapTimeDisplay?.Invoke();
		}
		instance.ChangeState(ESolarSchoolStageStateType.DayStart);
	}

	public override bool CanPlayerFreeChoose()
	{
		return false;
	}

	private void ContinueDayEnd(SolarSchoolGamePlayModel model)
	{
		if (!CurrentDayFlushed)
		{
			CurrentDayFlushed = true;
			SolarSchoolController.Instance.FlushDayEndBatchSync();
		}
		while (NextSkippedDayIndex < TargetDayIndex)
		{
			List<SolarSchoolActionBase> list = model.SettleSkippedDay(NextSkippedDayIndex);
			NextSkippedDayIndex++;
			if (list.Count != 0)
			{
				RunTask(new SolarSchoolDayEndTask(list));
				return;
			}
		}
		StartDayTransition(model);
	}

	private void StartDayTransition(SolarSchoolGamePlayModel model)
	{
		TransitionStarted = true;
		if (DayAdvanceCount > 1)
		{
			TransitionType = ESolarSchoolTimeTransition.DayBig;
		}
		else
		{
			TransitionType = model.GetDayTransitionType(model.TimeData.DayIndex);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("dayIndex", model.TimeData.DayIndex);
		buffer[1] = ("advanceDays", DayAdvanceCount);
		buffer[2] = ("dayTransition", TransitionType);
		instance.Info((ELogModule)355, (ELogAuthor)59, "[SolarSchool] DayEnd 跨天动效", (ReadOnlySpan<(string, object)>)buffer);
		List<SolarSchoolActionBase> list = new List<SolarSchoolActionBase>();
		SolarSchoolActionBase solarSchoolActionBase = CreateDayTransitionAction(model);
		if (solarSchoolActionBase != null)
		{
			list.Add(solarSchoolActionBase);
		}
		RunTask(new SolarSchoolDayEndTask(list));
	}

	private SolarSchoolActionBase? CreateDayTransitionAction(SolarSchoolGamePlayModel model)
	{
		switch (TransitionType)
		{
		case ESolarSchoolTimeTransition.None:
		case ESolarSchoolTimeTransition.DaySmall:
			return null;
		case ESolarSchoolTimeTransition.DayBig:
			return model.CreateAction(EActivityActionType.SolarSchoolFullScreenDayTransition, new Dictionary<string, string>
			{
				{
					"DayTransitionStartDayIndex",
					StartDayIndex.ToString()
				},
				{
					"DayTransitionTargetDayIndex",
					TargetDayIndex.ToString()
				}
			});
		default:
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int transitionType = (int)TransitionType;
			dictionary.Add("SolarSchoolDayTransitionType", transitionType.ToString());
			return model.CreateAction(EActivityActionType.SolarSchoolDayTransition, dictionary);
		}
		}
	}
}
