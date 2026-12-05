using System;

public class AnsContextTrigger
{
	public Action<UiAnsContextBase> OnBegin { get; }

	public Action<UiAnsContextBase> OnEnd { get; }

	public Action<UiAnsContextBase>? OnEffectPreHide { get; }

	public Action<UiAnsContextBase>? OnEffectPreHideRevert { get; }

	public AnsContextTrigger(Action<UiAnsContextBase> onBegin, Action<UiAnsContextBase> onEnd, Action<UiAnsContextBase>? onEffectPreHide = null, Action<UiAnsContextBase>? onEffectPreHideRevert = null)
	{
		OnBegin = onBegin;
		OnEnd = onEnd;
		OnEffectPreHide = onEffectPreHide;
		OnEffectPreHideRevert = onEffectPreHideRevert;
	}
}
