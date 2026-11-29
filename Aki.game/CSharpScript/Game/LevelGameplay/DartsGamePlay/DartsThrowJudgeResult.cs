namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

public readonly struct DartsThrowJudgeResult
{
	public required EDartsThrowResult Result { get; init; }

	public required int AppliedScore { get; init; }

	public required int NextRemain { get; init; }
}
