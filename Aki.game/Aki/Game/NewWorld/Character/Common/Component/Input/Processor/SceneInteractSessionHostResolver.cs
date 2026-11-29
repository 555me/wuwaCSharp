namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor;

public static class SceneInteractSessionHostResolver
{
	public static SceneInteractSessionHostComponent? ResolveForOwner(Entity? ownerEntity)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		if (ownerEntity == null)
		{
			return null;
		}
		CreatureDataComponent component = ownerEntity.GetComponent<CreatureDataComponent>();
		if (component != null && (int)component.GetEntityType() == 10)
		{
			SceneInteractSessionHostComponent component2 = ownerEntity.GetComponent<SceneInteractSessionHostComponent>();
			if (component2 != null)
			{
				return component2;
			}
		}
		int num = component?.GetPlayerId() ?? 0;
		if (num == 0 && component != null && (int)component.GetEntityType() == 10)
		{
			num = CreatureModel.Instance.GetPlayerId();
		}
		if (num != 0)
		{
			WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(num);
			if (playerEntity == null)
			{
				return null;
			}
			return ((Entity)playerEntity).GetComponent<SceneInteractSessionHostComponent>();
		}
		return null;
	}

	public static SceneInteractSessionHostComponent? ResolveForOwnerId(int ownerEntityId)
	{
		return ResolveForOwner(EntitySystem.Instance.Get(ownerEntityId));
	}
}
