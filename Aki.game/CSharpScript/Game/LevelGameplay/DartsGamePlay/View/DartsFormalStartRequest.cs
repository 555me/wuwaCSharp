namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View;

public class DartsFormalStartRequest
{
	public required EDartsMode Mode { get; init; }

	public required string OpponentId { get; init; }

	public required int CompetitorId { get; init; }

	public required bool UseOpponentHologram { get; init; }

	public required int DartId { get; init; }

	public required int MachineEntityId { get; init; }

	public required int LevelGroupId { get; init; }

	public required int LevelId { get; init; }
}
