namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;

public readonly struct DartsProjectionSample
{
	public required DartsBoardLocal LocalMm { get; init; }

	public required float ExpectedXpx { get; init; }

	public required float ExpectedYpx { get; init; }

	public required float ProjectedXpx { get; init; }

	public required float ProjectedYpx { get; init; }

	public required float ErrorPx { get; init; }
}
