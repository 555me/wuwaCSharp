public class MechaActionChangeRoleDisableHandler : DisableHandler<InputFunctionContext>
{
	protected override bool ShouldStop(InputFunctionContext context)
	{
		if (MechaFunctionHelper.CurrentIsOnMecha() && (context.SkillId == 800048 || context.SkillId == 800083))
		{
			return false;
		}
		return !CanChangeToEntity(GetNextCreature());
	}

	protected static long? GetNextCreature()
	{
		EntityHandle playerMecha = CharacterUtils.GetPlayerMecha();
		if (playerMecha == null)
		{
			return 0L;
		}
		long creatureDataId = playerMecha.CreatureDataId;
		if (MechaFunctionHelper.CurrentIsOnMecha())
		{
			EntityHandle? entity = CreatureModel.Instance.GetEntity(creatureDataId);
			object obj;
			if (entity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity2 = entity.Entity;
				obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<MechaPerformComponent>() : null);
			}
			long? num = ((MechaPerformComponent)obj)?.GetDriver();
			if (!num.HasValue || num.Value == 0L)
			{
				num = SceneTeamModel.Instance.FindFirstItemCanGoBattle();
			}
			return num.Value;
		}
		return creatureDataId;
	}

	protected static bool CanChangeToEntity(long? creatureDataId)
	{
		if (!creatureDataId.HasValue)
		{
			return false;
		}
		if (SceneTeamModel.Instance.ChangingRole)
		{
			return false;
		}
		SceneTeamModel instance = SceneTeamModel.Instance;
		long value = creatureDataId.Value;
		SceneTeamItem getCurrentTeamItem = instance.GetCurrentTeamItem;
		EntityHandle entityHandle = getCurrentTeamItem?.EntityHandle;
		if (entityHandle == null || (getCurrentTeamItem != null && getCurrentTeamItem.GetCreatureDataId() == value))
		{
			return false;
		}
		BaseTagComponent baseTagComponent = ((Entity)entityHandle.Entity).CheckGetComponent<BaseTagComponent>();
		bool flag = ((Entity)entityHandle.Entity).GetComponent<CharacterActionComponent>()?.IsSummonSitDownLocked ?? false;
		SceneTeamItem teamItem = instance.GetTeamItem(value, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.CreatureDataId
		});
		EntityHandle entityHandle2 = teamItem?.EntityHandle;
		if (entityHandle2 == null)
		{
			return false;
		}
		if (!teamItem.IsMyRole() || !teamItem.CanControl())
		{
			return false;
		}
		if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"]))
		{
			return false;
		}
		if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.溺水"]))
		{
			return false;
		}
		if (flag || baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"]))
		{
			return false;
		}
		if (instance.CurrentGroupType != ETeamGroupType.Battle)
		{
			return false;
		}
		if (teamItem.IsDead())
		{
			return false;
		}
		if (teamItem.CanGoBattle() != EGoBattleResultType.Success)
		{
			return false;
		}
		if (((Entity)entityHandle2.Entity).CheckGetComponent<RoleTeamComponent>().IsChangeRoleCoolDown())
		{
			return false;
		}
		return true;
	}
}
