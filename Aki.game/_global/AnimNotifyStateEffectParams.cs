internal class AnimNotifyStateEffectParams
{
	public string? EffectPath;

	public int? EffectHandle;

	public UiEffectAnsContext? UiEffectAnsContext;

	public bool HasSeekTo;

	public bool ContinuousSeek;

	public bool IsInUi;

	public AnimNotifyStateEffectParams(int? effectHandle, UiEffectAnsContext? uiEffectAnsContext, bool hasSeekTo, bool continuousSeek, bool isInUi)
	{
		EffectHandle = effectHandle;
		UiEffectAnsContext = uiEffectAnsContext;
		HasSeekTo = hasSeekTo;
		ContinuousSeek = continuousSeek;
		IsInUi = isInUi;
	}
}
