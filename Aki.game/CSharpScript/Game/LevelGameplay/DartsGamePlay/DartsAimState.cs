namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

public class DartsAimState
{
	public DartsBoardLocal CurrentLocal { get; internal set; }

	public DartsBoardLocal RandomLocal { get; internal set; }

	public DartsBoardLocal InputPointLocal { get; internal set; }

	public DartsVector2 RandomDirection { get; internal set; }

	public DartsVector2 RandomDesiredDirection { get; internal set; }

	public float RandomDirectionRemainSeconds { get; internal set; }

	public float MouseIntentRemainSeconds { get; internal set; }

	public EDartsInputDevice Device { get; internal set; }

	public bool HadAimIntent { get; internal set; }

	public int RandomState { get; internal set; }

	public int RandomSequence { get; internal set; }

	public float SimulationAccumulatorSeconds { get; internal set; }

	public float PendingMouseDeltaX { get; internal set; }

	public float PendingMouseDeltaY { get; internal set; }

	public bool IsSnapping { get; internal set; }

	public float EffectiveInputWeight { get; internal set; }

	public float StickBoundaryDistanceMm { get; internal set; }
}
