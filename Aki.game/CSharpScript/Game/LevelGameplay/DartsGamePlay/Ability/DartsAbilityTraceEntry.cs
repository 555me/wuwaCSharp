namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Ability;

public readonly struct DartsAbilityTraceEntry(in DartsEffectCommand command, in DartsAbilityEvaluationContext context, int matchedConditionCount, int requiredConditionCount, float probabilityRollPercent, EDartsAbilityTraceResult result)
{
	public DartsEffectCommand Command { get; } = command;

	public DartsAbilityEvaluationContext Context { get; } = context;

	public int MatchedConditionCount { get; } = matchedConditionCount;

	public int RequiredConditionCount { get; } = requiredConditionCount;

	public float ProbabilityRollPercent { get; } = probabilityRollPercent;

	public EDartsAbilityTraceResult Result { get; } = result;
}
