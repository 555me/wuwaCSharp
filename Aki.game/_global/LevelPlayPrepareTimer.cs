using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;

public class LevelPlayPrepareTimer : LogicTreeTimerBase
{
	private double TimerEndTime;

	private double TimerPauseTime;

	private bool RequestedEnd;

	public LevelPlayPrepareTimer(long treeIncId, string timerType, bool needTick = true, double intervalTime = 20.0)
		: base(treeIncId, timerType, needTick, intervalTime)
	{
	}

	public override void StartShowTimer(double endTime, double pauseTime)
	{
		TimerEndTime = endTime;
		TimerPauseTime = pauseTime;
		GenericPromptController.Instance.ShowPromptByItsType<object>(EPromptSubViewType.PrepareCountdownPrompt);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
	}

	public override void EndShowTimer()
	{
		if (EventSystem.Instance.Has(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView)))
		{
			EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
		}
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.PrepareCountdownFloatTips);
		if (viewByName != null)
		{
			CustomPromise? closePromise = viewByName.ClosePromise;
			if (closePromise == null || !closePromise.IsPending)
			{
				UiManager.Instance.CloseView(EUiViewName.PrepareCountdownFloatTips);
			}
		}
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.PrepareCountdownFloatTips))
		{
			RequestTimerEnd();
		}
	}

	private void RequestTimerEnd()
	{
		if (!RequestedEnd)
		{
			RequestedEnd = true;
			EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
			GeneralLogicTreeController.Instance.RequestTimerEnd(TreeId, TimerType);
		}
	}

	public override double GetRemainTime()
	{
		double val = (TimerEndTime - TimeUtil.Instance.GetServerStopTimeStamp()) / 1000.0;
		double val2 = ((TimerPauseTime != 0.0) ? ((TimerEndTime - TimerPauseTime) / 1000.0) : (-1.0));
		return Math.Max(val, Math.Max(val2, 0.0));
	}
}
