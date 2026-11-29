using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay;

public class MoveToPointConfigImpl : IMoveToPointConfig
{
	public Vector Position { get; set; }

	public Func<Vector>? ReferencePosition { get; set; }

	public bool? IsFly { get; set; }

	public bool? IsForward { get; set; }

	public double? Distance { get; set; }

	public ECharMoveState? MoveState { get; set; }

	public float? MoveSpeed { get; set; }

	public float? TurnSpeed { get; set; }

	public Queue<Vector>? NextMovePointConfig { get; set; }

	public List<Action<ELevelEventState>>? CallbackList { get; set; }

	public Func<bool>? ResetCondition { get; set; }

	public bool? UseNearestDirection { get; set; }

	public Vector? FaceToPosition { get; set; }

	public float? ReturnTimeoutFailed { get; set; }

	public bool? ForceResetOnLargeDelta { get; set; }

	public int? LargeDeltaResetMinMove { get; set; }
}
