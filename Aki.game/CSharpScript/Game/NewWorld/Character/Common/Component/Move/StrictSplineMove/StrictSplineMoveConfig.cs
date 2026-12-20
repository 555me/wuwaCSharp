using System;
using CSharpScript.Game.LevelGamePlay;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move.StrictSplineMove;

public sealed class StrictSplineMoveConfig
{
	public int SplineId { get; set; }

	public EStrictSplineMoveDirection Direction { get; set; }

	public bool Loop { get; set; }

	public bool CircleMove { get; set; }

	public EStrictSplineEntryMode EntryMode { get; set; }

	public bool IsFly { get; set; }

	public bool DontStopMontage { get; set; }

	public ECharMoveState? MoveState { get; set; }

	public float? MoveSpeed { get; set; }

	public EStrictSplineFlyFacingMode FlyFacingMode { get; set; }

	public Action<int>? OnPointReached { get; set; }

	public Action<ELevelEventState>? Callback { get; set; }
}
