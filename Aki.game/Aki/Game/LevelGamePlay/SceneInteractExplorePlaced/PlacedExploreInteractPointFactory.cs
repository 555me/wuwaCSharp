using Aki.Game.LevelGamePlay.SceneInteract.Point;

namespace Aki.Game.LevelGamePlay.SceneInteractExplorePlaced;

public class PlacedExploreInteractPointFactory : SceneInteractPointFactory<PlacedExploreInteractSkillPointContext>
{
	protected override ISceneInteractPoint CreateTyped(PlacedExploreInteractSkillPointContext context)
	{
		return new PlacedExploreInteractPoint(context);
	}
}
