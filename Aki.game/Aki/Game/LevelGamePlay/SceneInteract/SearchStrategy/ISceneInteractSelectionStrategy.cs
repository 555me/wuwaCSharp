using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract.Point;

namespace Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;

public interface ISceneInteractSelectionStrategy
{
	SceneInteractSelectionResult SelectWithState(IReadOnlyList<ISceneInteractPoint> points, ISceneInteractSearchParams searchParams);
}
