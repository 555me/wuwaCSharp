using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using AkiClient.Game.Aki.Character.Input.Structures;

namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor;

public sealed class SceneInteractInputRouter
{
	public SInputCommand? HandlePress(ISceneInteractPoint? bestPoint, SceneInteractInputContext context)
	{
		ESceneInteractType? eSceneInteractType = bestPoint?.GetInteractType();
		if (!eSceneInteractType.HasValue)
		{
			return null;
		}
		return SceneInteractSessionHostResolver.ResolveForOwner((Entity?)(object)context.CurrentRoleHandle?.Entity)?.HandlePress(bestPoint, context, eSceneInteractType.Value);
	}
}
