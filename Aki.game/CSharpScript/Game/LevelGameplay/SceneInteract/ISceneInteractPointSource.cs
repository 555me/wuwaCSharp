using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.SceneInteract;

public interface ISceneInteractPointSource
{
	IReadOnlyList<ISceneInteractPoint> GetInteractPoints();
}
