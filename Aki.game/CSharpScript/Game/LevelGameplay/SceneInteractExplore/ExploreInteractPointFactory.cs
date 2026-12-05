using CSharpScript.Game.LevelGamePlay.SceneInteract;

namespace CSharpScript.Game.LevelGamePlay.SceneInteractExplore;

public class ExploreInteractPointFactory : SceneInteractPointFactory<ExploreInteractPointContext>
{
	protected override ISceneInteractPoint CreateTyped(ExploreInteractPointContext context)
	{
		return new ExploreInteractPoint(context);
	}
}
