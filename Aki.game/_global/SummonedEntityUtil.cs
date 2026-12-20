using System.Collections.Generic;
using Aki.Protocol;
using Aki.Protocol.Summon;

public static class SummonedEntityUtil
{
	public static EntityHandle? GetSummonedEntity(Entity owner, ESummonType summonType, int position = 1)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected I4, but got Unknown
		CreatureDataComponent component = owner.GetComponent<CreatureDataComponent>();
		long creatureDataId = 0L;
		switch (summonType - 1)
		{
		case 1:
		{
			IList<long> customServerEntityIds = component.CustomServerEntityIds;
			if (customServerEntityIds.Count == 0)
			{
				return null;
			}
			if (position < 1 || position > customServerEntityIds.Count)
			{
				CombatLog instance2 = CombatLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("position", position);
				buffer[1] = ("serverEntityIds", customServerEntityIds);
				instance2.Error(CombatLog.EDebugModule.Skill, owner, "获取伴生物实体失败，位置参数错误", buffer);
				return null;
			}
			creatureDataId = customServerEntityIds[position - 1];
			break;
		}
		case 0:
		{
			int num = owner.GetComponent<CharacterVisionComponent>()?.GetCurrentPosition() ?? 0;
			if (num < 0 || num >= component.VisionServerEntityIds.Count)
			{
				return null;
			}
			creatureDataId = component.VisionServerEntityIds[num];
			break;
		}
		case 2:
			creatureDataId = component.VisionControlCreatureDataId.GetValueOrDefault();
			break;
		case 3:
			creatureDataId = component.BossRushCreatureDataId;
			break;
		case 4:
		{
			MathUtils instance = MathUtils.Instance;
			FollowEntityComponentPb? followerInfo = component.FollowerInfo;
			creatureDataId = instance.LongToNumber((followerInfo != null) ? followerInfo.EntityId : 0);
			break;
		}
		}
		return CreatureModel.Instance.GetEntity(creatureDataId);
	}

	public static EntityHandle? GetConcomitantByConfigId(Entity owner, int summonCfgId)
	{
		if (!((ObjectBase)owner).Valid || summonCfgId <= 0)
		{
			return null;
		}
		IList<long> list = owner.GetComponent<CreatureDataComponent>()?.CustomServerEntityIds;
		if (list == null)
		{
			return null;
		}
		foreach (long item in list)
		{
			EntityHandle entity = CreatureModel.Instance.GetEntity(item);
			WorldEntity worldEntity = entity?.Entity;
			if (entity != null && entity.Valid && worldEntity != null && ((ObjectBase)worldEntity).Valid)
			{
				CreatureDataComponent component = ((Entity)worldEntity).GetComponent<CreatureDataComponent>();
				if (component != null && component.SummonCfgId == summonCfgId)
				{
					return entity;
				}
			}
		}
		return null;
	}

	public static EntityHandle? GetSummonedEntityByOwnerId(int ownerEntityId, ESummonType summonType, int position = 1)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle entityHandle = CharacterModel.Instance?.GetHandle(ownerEntityId);
		if (entityHandle == null || !entityHandle.Valid)
		{
			return null;
		}
		EntityHandle summonedEntity = GetSummonedEntity((Entity)(object)entityHandle.Entity, summonType, position);
		if (summonedEntity == null || !summonedEntity.Valid)
		{
			return null;
		}
		return summonedEntity;
	}
}
