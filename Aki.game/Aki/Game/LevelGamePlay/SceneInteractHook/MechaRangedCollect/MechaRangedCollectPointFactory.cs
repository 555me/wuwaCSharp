using Aki.Game.LevelGamePlay.SceneInteract.Point;

namespace Aki.Game.LevelGamePlay.SceneInteractHook.MechaRangedCollect;

public class MechaRangedCollectPointFactory : SceneInteractPointFactory<MechaRangedCollectPointContext>
{
	protected override ISceneInteractPoint CreateTyped(MechaRangedCollectPointContext context)
	{
		return new MechaRangedCollectPoint(context);
	}
}
