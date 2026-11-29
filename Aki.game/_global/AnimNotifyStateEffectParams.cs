internal class AnimNotifyStateEffectParams
{
	public int? EffectHandle;

	public UiEffectAnsContext? UiEffectAnsContext;

	public bool HasSeekTo;

	public bool ContinuousSeek;

	public bool IsInUi;

	private readonly float UiNotifyDuration;

	public AnimNotifyStateEffectParams(int? effectHandle, UiEffectAnsContext? uiEffectAnsContext, bool hasSeekTo, bool continuousSeek, bool isInUi, float uiNotifyDuration = 0f)
	{
		EffectHandle = effectHandle;
		UiEffectAnsContext = uiEffectAnsContext;
		HasSeekTo = hasSeekTo;
		ContinuousSeek = continuousSeek;
		IsInUi = isInUi;
		UiNotifyDuration = uiNotifyDuration;
	}

	public bool IsUiNotifyInterrupted(float currentTimeLength)
	{
		if (float.IsFinite(UiNotifyDuration) && UiNotifyDuration > 0f && float.IsFinite(currentTimeLength) && currentTimeLength >= 0f)
		{
			return currentTimeLength < UiNotifyDuration - 0.001f;
		}
		return false;
	}
}
