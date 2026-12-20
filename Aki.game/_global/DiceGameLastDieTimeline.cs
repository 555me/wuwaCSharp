internal readonly record struct DiceGameLastDieTimeline(string ZoomInBlendName, float ZoomInExtraDelaySeconds, float FollowDurationSeconds, string ZoomOutBlendName, float ZoomOutExtraDelaySeconds, float DiceRiseDurationSeconds, float SlowSpeedScale, float SlowInStartSeconds, float SlowInEndSeconds, float SlowOutStartSeconds, float SlowOutEndSeconds)
{
	internal static readonly DiceGameLastDieTimeline Default = new DiceGameLastDieTimeline("11000", 0.25f, 2.06f, "11001", 0.2f, 0.36f, 0.6f, 0.36f, 0.67f, 2.73f, 3.08f);

	internal float EvaluateSpeed(float elapsedSeconds)
	{
		if (elapsedSeconds <= SlowInStartSeconds)
		{
			return 1f;
		}
		if (elapsedSeconds < SlowInEndSeconds)
		{
			float num = (elapsedSeconds - SlowInStartSeconds) / (SlowInEndSeconds - SlowInStartSeconds);
			return 1f + (SlowSpeedScale - 1f) * num;
		}
		if (elapsedSeconds <= SlowOutStartSeconds)
		{
			return SlowSpeedScale;
		}
		if (elapsedSeconds < SlowOutEndSeconds)
		{
			float num2 = (elapsedSeconds - SlowOutStartSeconds) / (SlowOutEndSeconds - SlowOutStartSeconds);
			return SlowSpeedScale + (1f - SlowSpeedScale) * num2;
		}
		return 1f;
	}
}
