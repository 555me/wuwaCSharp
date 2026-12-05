using CSharpScript.Game.LevelGamePlay.SceneInteract;

namespace CSharpScript.Game.LevelGamePlay.SceneInteractExplorePlaced;

public class PlacedExploreInteractPointFactory : SceneInteractPointFactory<PlacedExploreInteractSkillPointContext>
{
	protected override ISceneInteractPoint CreateTyped(PlacedExploreInteractSkillPointContext context)
	{
		return new PlacedExploreInteractPoint(context);
	}
}
