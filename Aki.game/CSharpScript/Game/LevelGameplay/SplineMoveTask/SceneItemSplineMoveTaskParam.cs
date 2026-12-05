using System;

namespace CSharpScript.Game.LevelGamePlay.SplineMoveTask;

public class SceneItemSplineMoveTaskParam : ISceneItemSplineMoveTaskParam
{
	public int SplineId { get; set; }

	public ISceneItemSplineMoveConfig SplineMoveConfig { get; set; }

	public bool EnableSplineMoveSync { get; set; }

	public bool EnableMovementSync { get; set; }

	public bool NeedMoveToStartPoint { get; set; }

	public ISceneItemSplineMoveRuntimeData SplineMoveRuntimeData { get; set; }

	public Action<bool>? Callback { get; set; }

	public GeneralContext? Context { get; set; }

	public bool? UseSplineMoveSyncSwitchOnStart { get; set; }
}
