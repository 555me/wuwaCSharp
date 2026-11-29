using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.PathDrivenActorSpawner;

public interface IPathDrivenCurveLoadRequest
{
	int HandleId { get; set; }

	CustomPromise<UCurveFloat?> Promise { get; set; }
}
