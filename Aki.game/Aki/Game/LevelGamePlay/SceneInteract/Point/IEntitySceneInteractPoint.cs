using UnrealEngine;

namespace Aki.Game.LevelGamePlay.SceneInteract.Point;

public interface IEntitySceneInteractPoint : ISceneInteractPoint
{
	EntityHandle GetEntityHandle();

	AActor? GetOwnerActor();
}
