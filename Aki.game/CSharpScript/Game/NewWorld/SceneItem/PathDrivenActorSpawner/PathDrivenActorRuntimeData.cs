using System;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.PathDrivenActorSpawner;

public class PathDrivenActorRuntimeData : IPathDrivenActorRuntimeData
{
	public Entity OwnerEntity { get; set; }

	public AActor Actor { get; set; }

	public UKuroSceneItemMoveComponent MoveComponent { get; set; }

	public IPathDrivenActorBehavior? Behavior { get; set; }

	public bool Finished { get; set; }

	public bool PendingRecycle { get; set; }

	public int CurrentTrackIndex { get; set; }

	public bool? PendingTrackSwitch { get; set; }

	public Action<EPathDrivenActorFinishReason> RequestFinish { get; set; }

	public Action OnMoveStoppedHandler { get; set; }

	public bool? HasStartedMove { get; set; }

	public SceneItemMoveComponent.SceneItemSplineMoveAtConstantTimeParam? LaunchMoveParam { get; set; }
}
