using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.PathDrivenActorSpawner;

public class PathDrivenCurveLoadRequest : IPathDrivenCurveLoadRequest
{
	public int HandleId { get; set; }

	public CustomPromise<UCurveFloat?> Promise { get; set; }
}
