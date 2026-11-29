namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public sealed class DartsAiRuntimeConfig
{
	public const int DefaultCheckoutMaxRemain = 180;

	public const int DefaultCheckoutSearchMaxNodes = 256;

	public const int DefaultTargetSelectionMaxAttempts = 16;

	public const int DefaultAccuracySampleMaxAttempts = 8;

	public const int DefaultFinalRoundReplanMaxAttempts = 16;

	public required int CheckoutMaxRemain { get; init; }

	public required int CatchUpScoreGap { get; init; }

	public required int CheckoutSearchMaxNodes { get; init; }

	public required int TargetSelectionMaxAttempts { get; init; }

	public required int AccuracySampleMaxAttempts { get; init; }

	public required int FinalRoundReplanMaxAttempts { get; init; }

	public required int MaxProjectilesPerAction { get; init; }

	public required float AiActionIntervalSeconds { get; init; }

	public required float PresentationBarrierTimeoutSeconds { get; init; }

	public required bool EnablePlanTrace { get; init; }
}
