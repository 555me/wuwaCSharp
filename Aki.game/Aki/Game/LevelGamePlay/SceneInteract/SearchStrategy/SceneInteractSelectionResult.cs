using Aki.Game.LevelGamePlay.SceneInteract.Point;

namespace Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;

public readonly record struct SceneInteractSelectionResult(ISceneInteractPoint? Point, bool IsLegal);
