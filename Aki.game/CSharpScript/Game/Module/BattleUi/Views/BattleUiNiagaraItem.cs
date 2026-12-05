using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleUiNiagaraItem
{
	private const int DEFAULT_DURATION = 1000;

	public UUINiagara Item;

	public float Duration;

	private TimerHandle? TimerId;

	public BattleUiNiagaraItem(UUINiagara item)
	{
		Item = item;
		Duration = 1000f;
		((UUIBaseRenderable)Item).bIsAlphaZeroClip = false;
	}

	public void Play()
	{
		((UUIItem)Item).SetUIActive(true);
		Item.ActivateSystem(true);
		RemoveTimer();
		AddTimer();
	}

	private void OnTimer(float _)
	{
		TimerId = null;
		StopInternal();
	}

	public void Stop()
	{
		if (TimerId != null)
		{
			RemoveTimer();
			StopInternal();
		}
	}

	private void StopInternal()
	{
		((UUIItem)Item).SetUIActive(false);
	}

	private void AddTimer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		TimerId = TimerSystem.Instance.Delay((TTimerAction)OnTimer, Duration, (Stat)null, (string)null, true, 1f);
	}

	private void RemoveTimer()
	{
		if (TimerId != null)
		{
			TimerSystem.Instance.Remove(TimerId);
			TimerId = null;
		}
	}
}
