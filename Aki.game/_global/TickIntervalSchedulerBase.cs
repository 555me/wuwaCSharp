using System;

public class TickIntervalSchedulerBase
{
	protected double MaxNoIntervalCount;

	protected double AverageOtherTickCount;

	protected double NoIntervalThreshold;

	protected double MinTickCountDelta;

	protected double MaxTickCountDelta;

	protected double CurrentCountDelta;

	protected double DeltaRatio = 1.0;

	private readonly Stat Stat = Stat.CreateNoFlameGraph(typeof(TickIntervalSchedulerBase).Name, "", "");

	public void SetBaseConfigs(double maxNoIntervalCount, double averageOtherTickCount, double noIntervalThreshold)
	{
		MaxNoIntervalCount = Math.Max(0.0, maxNoIntervalCount);
		AverageOtherTickCount = Math.Max(1.0, averageOtherTickCount);
		NoIntervalThreshold = noIntervalThreshold;
	}

	public void SetCountDelta(double newDelta)
	{
		CurrentCountDelta = MathUtils.Instance.Clamp(newDelta * DeltaRatio, MinTickCountDelta, MaxTickCountDelta);
	}

	public void Schedule()
	{
		GetScores();
		ScheduleTickInterval();
	}

	public virtual void ChangeTickFramePeriodByFrameRate(double frameRate)
	{
	}

	protected virtual void GetScores()
	{
	}

	protected virtual void ScheduleTickInterval()
	{
	}
}
