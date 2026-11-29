using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.PathDrivenActorSpawner;

public class PathDrivenSplineRuntimeData : IPathDrivenSplineRuntimeData
{
	public int SplineEntityId { get; set; }

	public USplineComponent SplineComponent { get; set; }

	public SceneItemMoveComponent.SceneItemSplineMoveAtConstantTimeParam MoveParamTemplate { get; set; }
}
