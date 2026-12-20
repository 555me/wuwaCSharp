namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public class DartsDebugPresentationRuntimeConfig
{
	public required bool IsDebugMode { get; init; }

	public required float MarkerSizePx { get; init; }

	public required bool ShowBoardRings { get; init; }

	public required bool ShowSectorNumbers { get; init; }

	public required bool ShowAimPoint { get; init; }

	public required bool ShowFinalPoint { get; init; }

	public required float ReleaseFallbackNormalizedTime { get; init; }

	public required float TaskTimeoutSeconds { get; init; }
}
