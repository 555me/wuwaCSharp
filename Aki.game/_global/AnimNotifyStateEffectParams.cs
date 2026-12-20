internal class AnimNotifyStateEffectParams
{
	public string? EffectPath;

	public int? EffectHandle;

	public UiEffectAnsContext? UiEffectAnsContext;

	public bool HasSeekTo;

	public bool ContinuousSeek;

	public bool IsInUi;

	private readonly float NotifyDuration;

	public float DelayedEndStartTime;

	public float LastNotifyTime;

	public bool StopBeforeDelayedEnd;

	public AnimNotifyStateEffectParams(int? effectHandle, UiEffectAnsContext? uiEffectAnsContext, bool hasSeekTo, bool continuousSeek, bool isInUi, float notifyDuration = 0f)
	{
		EffectHandle = effectHandle;
		UiEffectAnsContext = uiEffectAnsContext;
		HasSeekTo = hasSeekTo;
		ContinuousSeek = continuousSeek;
		IsInUi = isInUi;
		NotifyDuration = notifyDuration;
	}

	public bool IsNotifyInterrupted(float currentTimeLength)
	{
		if (float.IsFinite(NotifyDuration) && NotifyDuration > 0f && float.IsFinite(currentTimeLength) && currentTimeLength >= 0f)
		{
			return currentTimeLength < NotifyDuration - 0.001f;
		}
		return false;
	}
}
