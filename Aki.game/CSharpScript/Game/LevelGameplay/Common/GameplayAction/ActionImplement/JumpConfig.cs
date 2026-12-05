using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Common.GameplayAction.ActionImplement;

public class JumpConfig : IJumpConfig, IMoveConfig
{
	public float RotateSpeed { get; set; }

	public float JumpTime { get; set; }

	public float MoveBaseHeightOffset { get; set; }

	public float MaxRiseHeightEdge { get; set; }

	public float MaxFallHeightEdge { get; set; }

	public UCurveFloat MoveRiseCurve { get; set; }

	public UCurveFloat MoveFallCurve { get; set; }
}
