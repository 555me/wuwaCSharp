public class SceneTeamItem
{
	private bool IsMyRoleInternal;

	private bool IsAutoRoleInternal;

	private ETeamGroupType GroupType;

	private int PlayerId;

	private int ConfigId;

	private long CreatureDataId;

	private EntityHandle? EntityHandleInternal;

	private bool? IsMechaInternal;

	private bool RemoteIsControl;

	public int GetConfigId => ConfigId;

	public EntityHandle? EntityHandle
	{
		get
		{
			if (EntityHandleInternal == null || !EntityHandleInternal.Valid)
			{
				EntityHandle entity = CreatureModel.Instance.GetEntity(CreatureDataId);
				if (entity == null || !entity.Valid)
				{
					return null;
				}
				EntityHandleInternal = entity;
			}
			if (!EntityHandleInternal.IsInit)
			{
				return null;
			}
			return EntityHandleInternal;
		}
	}

	public static SceneTeamItem Create(ETeamGroupType groupType, int playerId, int configId, long creatureDataId)
	{
		SceneTeamItem sceneTeamItem = new SceneTeamItem();
		sceneTeamItem.GroupType = groupType;
		sceneTeamItem.IsMyRoleInternal = playerId == CreatureModel.Instance.GetPlayerId();
		sceneTeamItem.PlayerId = playerId;
		sceneTeamItem.ConfigId = configId;
		sceneTeamItem.CreatureDataId = creatureDataId;
		sceneTeamItem.UpdateEntityHandle();
		EntityHandle? entityHandleInternal = sceneTeamItem.EntityHandleInternal;
		object obj;
		if (entityHandleInternal == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityHandleInternal.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		}
		CreatureDataComponent creatureDataComponent = (CreatureDataComponent)obj;
		if (creatureDataComponent != null && creatureDataComponent.IsAutoRole())
		{
			sceneTeamItem.IsAutoRoleInternal = true;
		}
		sceneTeamItem.IsMechaInternal = creatureDataComponent?.IsMecha();
		return sceneTeamItem;
	}

	public void Reset()
	{
		CreatureDataId = 0L;
		EntityHandleInternal = null;
	}

	public ETeamGroupType GetGroupType()
	{
		return GroupType;
	}

	public int GetPlayerId()
	{
		return PlayerId;
	}

	public bool IsMyRole()
	{
		return IsMyRoleInternal;
	}

	public bool IsAutoRole()
	{
		return IsAutoRoleInternal;
	}

	public bool IsMecha()
	{
		if (IsMechaInternal.HasValue)
		{
			return IsMechaInternal.Value;
		}
		EntityHandle? entityHandleInternal = EntityHandleInternal;
		object obj;
		if (entityHandleInternal == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityHandleInternal.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		}
		IsMechaInternal = ((CreatureDataComponent)obj)?.IsMecha();
		return IsMechaInternal == true;
	}

	public bool IsControl()
	{
		if (!IsMyRoleInternal)
		{
			return RemoteIsControl;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null && EntityHandle != null)
		{
			int id = getCurrentEntity.Id;
			int id2 = EntityHandle.Id;
			return id == id2;
		}
		return false;
	}

	public bool IsAiControl()
	{
		if (!IsMyRoleInternal)
		{
			return IsAutoRole();
		}
		EntityHandle? entityHandleInternal = EntityHandleInternal;
		object obj;
		if (entityHandleInternal == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityHandleInternal.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<RoleTeamComponent>() : null);
		}
		if (obj == null || ((RoleTeamComponent)obj).GetTeamState() != ETeamState.OnStageWithAi)
		{
			return IsAutoRole();
		}
		return true;
	}

	public long GetCreatureDataId()
	{
		return CreatureDataId;
	}

	public void UpdateEntityHandle()
	{
		EntityHandleInternal = CreatureModel.Instance.GetEntity(CreatureDataId);
	}

	public bool IsDead()
	{
		WorldEntity worldEntity = EntityHandle?.Entity;
		if (worldEntity == null)
		{
			return true;
		}
		return ((Entity)worldEntity).GetComponent<BaseDeathComponent>()?.IsDead() ?? true;
	}

	public EGoBattleResultType CanGoBattle()
	{
		WorldEntity worldEntity = EntityHandle?.Entity;
		if (worldEntity == null)
		{
			return EGoBattleResultType.NoEntity;
		}
		CreatureDataComponent component = ((Entity)worldEntity).GetComponent<CreatureDataComponent>();
		if (component != null && component.GetRemoveState())
		{
			return EGoBattleResultType.EntityRemoving;
		}
		BaseDeathComponent component2 = ((Entity)worldEntity).GetComponent<BaseDeathComponent>();
		if (component2 == null || component2.IsDead())
		{
			return EGoBattleResultType.IsDead;
		}
		BaseTagComponent baseTagComponent = ((Entity)worldEntity).CheckGetComponent<BaseTagComponent>();
		if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.幻象变身中"]) && !baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["GameplayEvent.幻象.变身.允许切回"]))
		{
			return EGoBattleResultType.InPhantom;
		}
		return EGoBattleResultType.Success;
	}

	public bool CanControl(bool skipCheckDead = false)
	{
		WorldEntity worldEntity = EntityHandle?.Entity;
		if (worldEntity == null)
		{
			return false;
		}
		if (!skipCheckDead)
		{
			BaseDeathComponent component = ((Entity)worldEntity).GetComponent<BaseDeathComponent>();
			if (component == null || component.IsDead())
			{
				return false;
			}
		}
		if (IsAutoRoleInternal)
		{
			return false;
		}
		return true;
	}

	public void SetRemoteIsControl(bool isControl)
	{
		RemoteIsControl = isControl;
	}

	public bool IsNormalRole()
	{
		return !IsMecha();
	}
}
