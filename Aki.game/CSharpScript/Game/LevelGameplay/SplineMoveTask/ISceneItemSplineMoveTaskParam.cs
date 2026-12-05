using System;

namespace CSharpScript.Game.LevelGamePlay.SplineMoveTask;

public interface ISceneItemSplineMoveTaskParam
{
	int SplineId { get; set; }

	ISceneItemSplineMoveConfig SplineMoveConfig { get; set; }

	bool EnableSplineMoveSync { get; set; }

	bool EnableMovementSync { get; set; }

	bool NeedMoveToStartPoint { get; set; }

	ISceneItemSplineMoveRuntimeData SplineMoveRuntimeData { get; set; }

	Action<bool>? Callback { get; set; }

	GeneralContext? Context { get; set; }

	bool? UseSplineMoveSyncSwitchOnStart { get; set; }
}
