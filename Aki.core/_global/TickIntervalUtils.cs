using System;

public static class TickIntervalUtils
{
	private const int MAX_INTERVAL = 60;

	[StaticVariableRuleIgnore]
	private static readonly TickIntervalConfig characterConfig = new TickIntervalConfig(5000, 5000, 1.3089969158172607, 0.1745329201221466, 60);

	[StaticVariableRuleIgnore]
	private static readonly TickIntervalConfig commonNpcConfig = new TickIntervalConfig(5000, 5000, 1.3089969158172607, 0.1745329201221466, 60);

	[StaticVariableRuleIgnore]
	private static readonly TickIntervalConfig simpleNpcConfig = new TickIntervalConfig(5000, 3500, 1.3089969158172607, 0.1745329201221466, 60);

	[StaticVariableRuleIgnore]
	private static readonly TickIntervalConfig sceneItemConfig = new TickIntervalConfig(1500, 1000, 1.3089969158172607, 0.1745329201221466, 60);

	private static int GetTickInterval(double distance, double radio, TickIntervalConfig config)
	{
		if (distance < (double)config.TickPerFrameThreshold && radio < config.TickPerFrameThresholdRadio)
		{
			return 0;
		}
		double num = 1.0;
		if (distance > (double)config.TickPerFrameThreshold)
		{
			num = 1.0 + (distance - (double)config.TickPerFrameThreshold) / (double)config.TickFramePeriod;
			num *= num;
		}
		double num2 = 1.0;
		if (radio > config.TickPerFrameThresholdRadio)
		{
			num2 = 1.0 + (radio - config.TickPerFrameThresholdRadio) / config.TickFramePeriodRatio;
			num2 *= num2;
		}
		return (int)Math.Min(num * num2, config.MaxInterval);
	}

	public static double GetCharacterTickInterval(double distance, double radio)
	{
		return GetTickInterval(distance, radio, characterConfig);
	}

	public static double GetCommonNpcTickInterval(double distance, double radio)
	{
		return GetTickInterval(distance, radio, commonNpcConfig);
	}

	public static int GetSimpleNpcTickInterval(double distance, double radio)
	{
		return GetTickInterval(distance, radio, simpleNpcConfig);
	}

	public static int GetSceneItemTickInterval(double distance, double radio)
	{
		return GetTickInterval(distance, radio, sceneItemConfig);
	}
}
