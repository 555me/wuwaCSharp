namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View;

public class DartsOpponentDisplayData
{
	public required string OpponentId { get; init; }

	public required string MatchOpponentId { get; init; }

	public required int CompetitorId { get; init; }

	public required int LevelGroupId { get; init; }

	public required int MapMarkId { get; init; }

	public required string NameTextId { get; init; }

	public string? LevelTextId { get; init; }

	public string? IconPath { get; init; }

	public string? LockedDescTextId { get; init; }

	public required int SortOrder { get; init; }

	public required bool IsUnlocked { get; init; }

	public required bool CanChallenge { get; init; }

	public required bool IsIdentityHidden { get; init; }

	public required bool IsCompleted { get; init; }
}
