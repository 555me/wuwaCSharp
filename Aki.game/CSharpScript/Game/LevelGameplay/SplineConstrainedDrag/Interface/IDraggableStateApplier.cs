using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Define;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.Interface;

public interface IDraggableStateApplier
{
	void Initialize(AActor actor);

	void ApplyState(AActor actor, EDraggableState state);

	void Dispose(AActor actor);
}
