namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public sealed class DartsAimPresentationRuntimeConfig
{
	public required float AimScoreTipChangePosLimitMm { get; init; }

	public required string QteScaleBadPath { get; init; }

	public required string QteScaleGoodPath { get; init; }

	public required string QteScalePerfectPath { get; init; }

	public required string QteBackgroundBadPath { get; init; }

	public required string QteBackgroundGoodPath { get; init; }

	public required string QteBackgroundPerfectPath { get; init; }

	public required string DartGameScoreFrameYellowPath { get; init; }

	public required string DartGameScoreFrameRedPath { get; init; }
}
