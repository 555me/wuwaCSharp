namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Ability;

public readonly struct DartsAbilityConditionGroup(EDartsConditionGroupMode mode, int requiredCount, DartsAbilityCondition[] conditions)
{
	public EDartsConditionGroupMode Mode { get; } = mode;

	public int RequiredCount { get; } = requiredCount;

	public DartsAbilityCondition[] Conditions { get; } = conditions;
}
