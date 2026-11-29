internal class AnimNotifyStateUiEffectParams
{
	public int? EffectHandle { get; set; }

	public UiEffectAnsContext? UiEffectAnsContext { get; set; }

	public bool HasSeekTo { get; set; }

	public AnimNotifyStateUiEffectParams(int? effectHandle, UiEffectAnsContext? uiEffectAnsContext, bool hasSeekTo)
	{
		EffectHandle = effectHandle;
		UiEffectAnsContext = uiEffectAnsContext;
		HasSeekTo = hasSeekTo;
	}
}
