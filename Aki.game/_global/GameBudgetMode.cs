using System;
using System.Collections.Generic;

public class GameBudgetMode(string modeName, EGameBudgetMode gameBudgetMode) : GameBudgetModeBase(modeName, gameBudgetMode)
{
	private readonly List<GameBudgetModeEffect> Effects = new List<GameBudgetModeEffect>();

	internal long LatestTokenId;

	public virtual bool AllowExternalCenter => true;

	protected void Active(string name, Action apply, Action revert)
	{
		Effects.Add(new GameBudgetModeEffect(name, EGameBudgetEffectKind.Active, apply, revert));
	}

	protected void Persistent(string name, Action apply, Action revert)
	{
		Effects.Add(new GameBudgetModeEffect(name, EGameBudgetEffectKind.Persistent, apply, revert));
	}

	public void EnterMode()
	{
		ApplyEffects();
		OnModeEnter();
	}

	public void SuspendMode()
	{
		OnModeSuspend();
		RevertEffects(EGameBudgetEffectKind.Active);
	}

	public void ResumeMode()
	{
		ApplyEffects();
		OnModeResume();
	}

	public void TerminateMode()
	{
		OnModeExit();
		RevertEffects(EGameBudgetEffectKind.Active);
		RevertEffects(EGameBudgetEffectKind.Persistent);
	}

	private void ApplyEffects()
	{
		foreach (GameBudgetModeEffect effect in Effects)
		{
			if (!effect.Held)
			{
				effect.Held = true;
				effect.Apply();
			}
		}
	}

	private void RevertEffects(EGameBudgetEffectKind kind)
	{
		for (int num = Effects.Count - 1; num >= 0; num--)
		{
			GameBudgetModeEffect gameBudgetModeEffect = Effects[num];
			if (gameBudgetModeEffect.Kind == kind && gameBudgetModeEffect.Held)
			{
				gameBudgetModeEffect.Held = false;
				gameBudgetModeEffect.Revert();
			}
		}
	}

	public virtual void OnModeEnter()
	{
	}

	public virtual void OnModeSuspend()
	{
	}

	public virtual void OnModeResume()
	{
	}

	public virtual void OnModeExit()
	{
	}
}
