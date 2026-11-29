using System;

public class GameBudgetModeEffect
{
	public readonly string Name;

	public readonly EGameBudgetEffectKind Kind;

	public readonly Action Apply;

	public readonly Action Revert;

	public bool Held;

	public GameBudgetModeEffect(string name, EGameBudgetEffectKind kind, Action apply, Action revert)
	{
		Name = name;
		Kind = kind;
		Apply = apply;
		Revert = revert;
	}
}
