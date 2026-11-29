using Aki.Game.LevelGamePlay.SceneInteract;

namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor;

public readonly record struct SceneInteractLease(int OwnerEntityId, ESceneInteractType InteractType, long SessionToken);
