namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

public readonly struct DartsAimInputFrame
{
	public required EDartsInputDevice Device { get; init; }

	public required float AxisX { get; init; }

	public required float AxisY { get; init; }

	public required float MouseDeltaX { get; init; }

	public required float MouseDeltaY { get; init; }

	public required bool HasAimIntent { get; init; }

	public required bool DeviceChangedThisFrame { get; init; }

	public required bool ThrowPressedThisFrame { get; init; }
}
