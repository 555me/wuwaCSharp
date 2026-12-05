using System;

public class TurnParam : ITurnParam, IActionParamMap
{
	public Vector? TargetLocation { get; set; }

	public Vector? Direction { get; set; }

	public float? TurnSpeed { get; set; }

	public bool? ContainZ { get; set; }

	public float? MinTurnTimeSeconds { get; set; }

	public bool? UseLookAtForThisTurn { get; set; }

	public Nullable SightTarget { get; set; }
}
