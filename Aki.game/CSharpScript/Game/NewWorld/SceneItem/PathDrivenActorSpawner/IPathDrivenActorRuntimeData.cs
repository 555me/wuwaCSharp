using System;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.PathDrivenActorSpawner;

public interface IPathDrivenActorRuntimeData
{
	Entity OwnerEntity { get; set; }

	AActor Actor { get; set; }

	UKuroSceneItemMoveComponent MoveComponent { get; set; }

	IPathDrivenActorBehavior? Behavior { get; set; }

	bool Finished { get; set; }

	bool PendingRecycle { get; set; }

	int CurrentTrackIndex { get; set; }

	bool? PendingTrackSwitch { get; set; }

	Action<EPathDrivenActorFinishReason> RequestFinish { get; set; }

	Action OnMoveStoppedHandler { get; set; }

	bool? HasStartedMove { get; set; }

	SceneItemMoveComponent.SceneItemSplineMoveAtConstantTimeParam? LaunchMoveParam { get; set; }
}
