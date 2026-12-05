using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Common.GameplayAction.ActionImplement;

public interface IJumpConfig : IMoveConfig
{
	float JumpTime { get; set; }

	float MoveBaseHeightOffset { get; set; }

	float MaxRiseHeightEdge { get; set; }

	float MaxFallHeightEdge { get; set; }

	UCurveFloat MoveRiseCurve { get; set; }

	UCurveFloat MoveFallCurve { get; set; }
}
