namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Ability;

public readonly struct DartsAbilityCondition(EDartsAbilityConditionType type, int value)
{
	public EDartsAbilityConditionType Type { get; } = type;

	public int Value { get; } = value;
}
