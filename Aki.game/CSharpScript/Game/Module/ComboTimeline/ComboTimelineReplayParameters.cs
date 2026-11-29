namespace CSharpScript.Game.Module.ComboTimeline;

public class ComboTimelineReplayParameters
{
	public readonly int RollbackMinBlackScreenDurationMs;

	public readonly float FixedLocationX;

	public readonly float FixedLocationY;

	public readonly float FixedLocationZ;

	public readonly float FixedYaw;

	public readonly int ScreenRevealDelayMs;

	public ComboTimelineReplayParameters(int rollbackMinBlackScreenDurationMs, float fixedLocationX, float fixedLocationY, float fixedLocationZ, float fixedYaw, int screenRevealDelayMs)
	{
		RollbackMinBlackScreenDurationMs = rollbackMinBlackScreenDurationMs;
		FixedLocationX = fixedLocationX;
		FixedLocationY = fixedLocationY;
		FixedLocationZ = fixedLocationZ;
		FixedYaw = fixedYaw;
		ScreenRevealDelayMs = screenRevealDelayMs;
	}
}
