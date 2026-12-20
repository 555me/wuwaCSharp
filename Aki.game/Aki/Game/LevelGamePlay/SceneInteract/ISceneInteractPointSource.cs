using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract.Point;

namespace Aki.Game.LevelGamePlay.SceneInteract;

public interface ISceneInteractPointSource
{
	IReadOnlyList<ISceneInteractPoint> GetInteractPoints();
}
