using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SceneInteract;

public interface IEntitySceneInteractPoint : ISceneInteractPoint
{
	EntityHandle GetEntityHandle();

	AActor? GetOwnerActor();
}
