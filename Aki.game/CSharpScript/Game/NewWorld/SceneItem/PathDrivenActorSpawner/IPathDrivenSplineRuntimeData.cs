using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.PathDrivenActorSpawner;

public interface IPathDrivenSplineRuntimeData
{
	int SplineEntityId { get; set; }

	USplineComponent SplineComponent { get; set; }

	SceneItemMoveComponent.SceneItemSplineMoveAtConstantTimeParam MoveParamTemplate { get; set; }
}
