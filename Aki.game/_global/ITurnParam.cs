using System;

public interface ITurnParam : IActionParamMap
{
	Vector? TargetLocation { get; set; }

	Vector? Direction { get; set; }

	float? TurnSpeed { get; set; }

	bool? ContainZ { get; set; }

	float? MinTurnTimeSeconds { get; set; }

	bool? UseLookAtForThisTurn { get; set; }

	Nullable SightTarget { get; set; }
}
