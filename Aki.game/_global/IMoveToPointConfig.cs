using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay;

public interface IMoveToPointConfig
{
	Vector Position { get; set; }

	Func<Vector>? ReferencePosition { get; set; }

	bool? IsFly { get; set; }

	bool? IsForward { get; set; }

	double? Distance { get; set; }

	ECharMoveState? MoveState { get; set; }

	float? MoveSpeed { get; set; }

	float? TurnSpeed { get; set; }

	Queue<Vector>? NextMovePointConfig { get; set; }

	List<Action<ELevelEventState>>? CallbackList { get; set; }

	Func<bool>? ResetCondition { get; set; }

	bool? UseNearestDirection { get; set; }

	Vector? FaceToPosition { get; set; }

	float? ReturnTimeoutFailed { get; set; }

	bool? ForceResetOnLargeDelta { get; set; }

	int? LargeDeltaResetMinMove { get; set; }
}
