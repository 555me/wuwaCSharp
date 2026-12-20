public class MechaCooperationHandler : ICooperationHandler
{
	public bool Trigger(SceneTeamItem goDownRole, SceneTeamItem goBattleRole, ICooperationParams? @params = null)
	{
		if (!goDownRole.IsMyRole() || !goDownRole.IsMecha())
		{
			return false;
		}
		if (!goBattleRole.IsMyRole())
		{
			return false;
		}
		bool globalIsInFight = FormationDataController.Instance.GlobalIsInFight;
		ECooperationActionSource? eCooperationActionSource = @params?.Source;
		if (eCooperationActionSource != ECooperationActionSource.MechaCommonSkill && eCooperationActionSource != ECooperationActionSource.QteChangeRole && !globalIsInFight)
		{
			return ProcessMechaChangeRoleWithoutBattle(goDownRole, goBattleRole);
		}
		EntityHandle? entityHandle = goDownRole.EntityHandle;
		BaseTagComponent baseTagComponent = ((entityHandle != null) ? ((Entity)entityHandle.Entity).CheckGetComponent<BaseTagComponent>() : null);
		if (goDownRole != null && goDownRole.IsMecha() && baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.禁止下机甲"]) && (goBattleRole == null || !goBattleRole.IsMecha()))
		{
			return ProcessMechaChangeRoleWithoutBattle(goDownRole, goBattleRole);
		}
		return false;
	}

	private bool ProcessMechaChangeRoleWithoutBattle(SceneTeamItem goDownRole, SceneTeamItem goBattleRole)
	{
		if (((Entity)goBattleRole.EntityHandle.Entity).CheckGetComponent<RoleTeamComponent>().IsChangeRoleCoolDown())
		{
			ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamInCD");
			return true;
		}
		MechaController.Instance.RequestChangeMechDriver(goBattleRole.GetCreatureDataId());
		return true;
	}

	public void Clear()
	{
	}
}
