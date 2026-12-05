using CSharpScript.Game.LevelGamePlay.SceneInteract;

namespace CSharpScript.Game.NewWorld.SceneItem.Common.Component;

public interface IExploreInteractPointSource : ISceneInteractPointSource
{
	void Activate();

	void Dispose();
}
