using System;
using Aki.Game.NewWorld.MechaScore.UI;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace Aki.Game.Module.GeneralLogicTree.Timer;

public sealed class MechaScoreCountDownTimer(long treeIncId, ETimerType timerType, double intervalTime = 20.0, int? configuredTotalSeconds = null) : LogicTreeTimerBase(treeIncId, ETimerTypeExtensions.ToEnumString(timerType), needTick: true, intervalTime)
{
	private bool EventsRegistered;

	private bool IsOpeningView;

	private bool IsRunning;

	private bool RequestedEnd;

	private int? OwnedViewId;

	private double SegmentTotalSeconds;

	private double TimerEndTime;

	private double TimerPauseTime;

	private int ViewGeneration;

	public override void StartShowTimer(double endTime, double pauseTime)
	{
		if (endTime == 0.0)
		{
			EndShowTimer();
			return;
		}
		bool isRunning = IsRunning;
		RequestedEnd = false;
		TimerEndTime = endTime;
		TimerPauseTime = pauseTime;
		double remainTime = GetRemainTime();
		SegmentTotalSeconds = configuredTotalSeconds.GetValueOrDefault();
		IsRunning = remainTime > 0.0;
		if (!isRunning && IsRunning)
		{
			ViewGeneration++;
		}
		AddEvents();
		if (!IsRunning)
		{
			RequestTimerEnd();
			EndShowTimer();
		}
		else
		{
			EnsureViewOpen(remainTime, SegmentTotalSeconds);
			NotifyUi(remainTime);
		}
	}

	public override void EndShowTimer()
	{
		RemoveEvents();
		IsRunning = false;
		IsOpeningView = false;
		ViewGeneration++;
		NotifyUi(0.0);
		CloseView();
	}

	public override void Destroy()
	{
		EndShowTimer();
		base.Destroy();
	}

	protected override void OnTick(float delta)
	{
		if (IsRunning)
		{
			double remainTime = GetRemainTime();
			if (remainTime <= 0.0)
			{
				RequestTimerEnd();
				EndShowTimer();
			}
			else
			{
				EnsureViewOpen(remainTime, SegmentTotalSeconds);
				NotifyUi(remainTime);
			}
		}
	}

	public override double GetRemainTime()
	{
		double val = (TimerEndTime - TimeUtil.Instance.GetServerStopTimeStamp()) / 1000.0;
		double val2 = ((TimerPauseTime != 0.0) ? ((TimerEndTime - TimerPauseTime) / 1000.0) : (-1.0));
		return Math.Max(val, Math.Max(val2, 0.0));
	}

	private void AddEvents()
	{
		if (!EventsRegistered)
		{
			EventSystem.Instance.Add<long, ETimerType, TimerSetType, int>(EEventName.GeneralLogicTreeTimerInfoChanged, OnTimerInfoChanged);
			EventsRegistered = true;
		}
	}

	private void RemoveEvents()
	{
		if (EventsRegistered)
		{
			EventSystem.Instance.Remove<long, ETimerType, TimerSetType, int>(EEventName.GeneralLogicTreeTimerInfoChanged, OnTimerInfoChanged);
			EventsRegistered = false;
		}
	}

	private void OnTimerInfoChanged(long treeIncId, ETimerType timerType, TimerSetType setType, int seconds)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected I4, but got Unknown
		if (treeIncId == TreeId && !(ETimerTypeExtensions.ToEnumString(timerType) != InnerTimerType))
		{
			double num = (double)seconds * 1000.0;
			switch ((int)setType)
			{
			default:
				return;
			case 0:
				TimerEndTime += num;
				SegmentTotalSeconds += seconds;
				break;
			case 1:
				TimerEndTime -= num;
				SegmentTotalSeconds = Math.Max(SegmentTotalSeconds - (double)seconds, 0.0);
				break;
			case 2:
				TimerPauseTime = 0.0;
				TimerEndTime = TimeUtil.Instance.GetServerStopTimeStamp() + num;
				SegmentTotalSeconds = seconds;
				break;
			}
			bool isRunning = IsRunning;
			double remainTime = GetRemainTime();
			IsRunning = remainTime > 0.0;
			if (!isRunning && IsRunning)
			{
				ViewGeneration++;
			}
			if (!IsRunning)
			{
				RequestTimerEnd();
				EndShowTimer();
			}
			else
			{
				EnsureViewOpen(remainTime, SegmentTotalSeconds);
				NotifyUi(remainTime);
			}
		}
	}

	private void RequestTimerEnd()
	{
		if (!RequestedEnd)
		{
			RequestedEnd = true;
			GeneralLogicTreeController.Instance.RequestTimerEnd(TreeId, TimerType);
		}
	}

	private void EnsureViewOpen(double remainSeconds, double totalSeconds)
	{
		MechaScoreCountDownFloatTips mechaScoreCountDownFloatTips = UiManager.Instance.GetViewByName(EUiViewName.MechaScoreCountDownFloatTips) as MechaScoreCountDownFloatTips;
		if (mechaScoreCountDownFloatTips != null && mechaScoreCountDownFloatTips.IsOwnedBy(TreeId))
		{
			OwnedViewId = mechaScoreCountDownFloatTips.GetViewId();
		}
		else
		{
			if (mechaScoreCountDownFloatTips != null || IsOpeningView || UiManager.Instance.IsViewCreating(EUiViewName.MechaScoreCountDownFloatTips))
			{
				return;
			}
			IsOpeningView = true;
			int generation = ViewGeneration;
			UiManager.Instance.OpenView(EUiViewName.MechaScoreCountDownFloatTips, new MechaScoreCountDownFloatTipsParam
			{
				TreeIncId = TreeId,
				InitialRemainSeconds = remainSeconds,
				InitialTotalSeconds = totalSeconds
			}, (bool success, int viewId) =>
			{
				IsOpeningView = false;
				if (success)
				{
					if (!IsRunning || generation != ViewGeneration)
					{
						UiManager.Instance.CloseViewById(viewId);
					}
					else
					{
						OwnedViewId = viewId;
						NotifyUi(GetRemainTime());
					}
				}
			});
		}
	}

	private void NotifyUi(double remainSeconds)
	{
		EventSystem.Instance.Emit(EEventName.OnMechaScoreCountDownChanged, TreeId, remainSeconds, SegmentTotalSeconds);
	}

	private void CloseView()
	{
		int? ownedViewId = OwnedViewId;
		if (ownedViewId.HasValue)
		{
			int valueOrDefault = ownedViewId.GetValueOrDefault();
			OwnedViewId = null;
			UiManager.Instance.CloseViewById(valueOrDefault);
		}
	}
}
