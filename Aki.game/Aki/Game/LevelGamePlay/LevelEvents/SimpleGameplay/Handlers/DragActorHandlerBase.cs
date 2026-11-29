using System;
using CSharpScript.Game.LevelGamePlay;

namespace Aki.Game.LevelGamePlay.LevelEvents.SimpleGameplay.Handlers;

public class DragActorHandlerBase
{
	private const int SELF_ENTITY_PB_DATA_ID = -10000;

	protected Entity? GetTargetEntity(int targetEntityId, GeneralContext context)
	{
		if (!(context is EntityContext entityContext) || entityContext.Type != EGeneralContextType.Entity)
		{
			Log.Instance.Error((ELogModule)103, (ELogAuthor)73, "DragActorHandlerBase.GetTargetEntity: context is not EntityContext", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (targetEntityId != -10000)
		{
			return (Entity?)(object)CreatureModel.Instance.GetEntityByPbDataId(targetEntityId)?.Entity;
		}
		return EntitySystem.Instance.Get(entityContext.EntityId.Value);
	}
}
