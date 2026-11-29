using System;

public class TickIntervalConfig
{
	public int TickPerFrameThreshold;

	public int TickFramePeriod;

	public double TickPerFrameThresholdRadio;

	public double TickFramePeriodRatio;

	public int MaxInterval;

	public TickIntervalConfig(int tickPerFrameThreshold, int tickFramePeriod, double tickPerFrameThresholdRadio, double tickFramePeriodRatio, int maxInterval)
	{
		TickPerFrameThreshold = tickPerFrameThreshold;
		TickFramePeriod = tickFramePeriod;
		TickPerFrameThresholdRadio = tickPerFrameThresholdRadio;
		TickFramePeriodRatio = tickFramePeriodRatio;
		MaxInterval = maxInterval;
	}

	public double GetScore(double distance, double radio)
	{
		return Math.Min(MaxInterval, Math.Max(0.0, distance - (double)TickPerFrameThreshold) / (double)TickFramePeriod + Math.Max(0.0, radio - TickPerFrameThresholdRadio) / TickFramePeriodRatio);
	}
}
