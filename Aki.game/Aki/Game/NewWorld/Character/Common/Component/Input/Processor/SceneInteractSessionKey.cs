using Aki.Game.LevelGamePlay.SceneInteract;

namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor;

public readonly record struct SceneInteractSessionKey(int OwnerEntityId, ESceneInteractType InteractType);
