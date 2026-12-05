using System;

public class NoUiTimer : LogicTreeTimerBase
{
	private double TimerEndTime;

	private double TimerPauseTime;

	public NoUiTimer(long treeIncId, string timerType, bool needTick = true, double intervalTime = 20.0)
		: base(treeIncId, timerType, needTick, intervalTime)
	{
	}

	public override void StartShowTimer(double endTime, double pauseTime)
	{
		TimerEndTime = endTime;
		TimerPauseTime = pauseTime;
	}

	public override double GetRemainTime()
	{
		double val = (TimerEndTime - TimeUtil.Instance.GetServerStopTimeStamp()) / 1000.0;
		double val2 = ((TimerPauseTime != 0.0) ? ((TimerEndTime - TimerPauseTime) / 1000.0) : (-1.0));
		return Math.Max(val, Math.Max(val2, 0.0));
	}
}
