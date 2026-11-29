using Aki.Game.LevelGamePlay.SceneInteract.Point;

namespace Aki.Game.LevelGamePlay.SceneInteractHook.FixedHook;

public class FixedHookPointFactory : SceneInteractPointFactory<FixedHookPointContext>
{
	protected override ISceneInteractPoint CreateTyped(FixedHookPointContext context)
	{
		return new FixedHookPoint(context);
	}
}
