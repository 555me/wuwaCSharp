using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace Aki.Game.Module.MechaSystem.View;

public abstract class MechaTabViewBase : UiTabViewBase
{
	public abstract bool ShouldPlayVoiceOnEnter { get; }

	protected MechaTabViewBase()
	{
		AddUiTabViewBehavior<MechaTabSequence>().SetTabView(this);
	}

	public void PlayShowSequence()
	{
		UiViewSequence?.PlayOrReplaySequenceByName("Start");
		OnPlayShowSequence();
	}

	public void StopShowSequence()
	{
		UiViewSequence?.StopSequenceByKey("Start");
	}

	protected virtual void OnPlayShowSequence()
	{
	}

	public UniTask PlayCloseSequenceAsync()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (!IsShowOrShowing || UiViewSequence == null)
		{
			return UniTask.CompletedTask;
		}
		return UniTask.WhenAll(new UniTask[2]
		{
			UiViewSequence.PlaySequenceAsync("Close", new CustomPromise<bool>()),
			OnPlayCloseSequenceAsync()
		});
	}

	protected virtual UniTask OnPlayCloseSequenceAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual void OnMechaChangedWhenShowing()
	{
	}

	public virtual void OnHideUiChanged(bool isHideUi)
	{
	}

	public virtual void OnTick(float delta)
	{
	}

	public virtual UUIItem? GetUiBlurOverrideItem()
	{
		return null;
	}
}
