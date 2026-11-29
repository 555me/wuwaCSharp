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
		if ((@params == null || @params.Source != ECooperationActionSource.MechaCommonSkill) && !globalIsInFight)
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
