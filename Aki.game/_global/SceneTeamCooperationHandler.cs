using System;
using System.Collections.Generic;

public class SceneTeamCooperationHandler : ICooperationHandler
{
	public bool Trigger(SceneTeamItem goDownRole, SceneTeamItem goBattleRole)
	{
		EntityHandle? entityHandle = goBattleRole.EntityHandle;
		bool isInQte = ((Entity)entityHandle.Entity).GetComponent<RoleQteComponent>().IsInQte;
		bool flag = ((Entity)entityHandle.Entity).CheckGetComponent<RoleTeamComponent>().IsChangeRoleCoolDown();
		if (!isInQte)
		{
			if (flag)
			{
				ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamInCD");
				return false;
			}
			BaseTagComponent component = ((Entity)goDownRole.EntityHandle.Entity).GetComponent<BaseTagComponent>();
			if (component.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.被击硬直时间"]) && component.HasAnyTag((IEnumerable<int>)SceneTeamDefine.beHitTagList))
			{
				Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "被击硬直时间无法换人", new ReadOnlySpan<(string, object)>(("roleId", (object)goDownRole.GetConfigId)));
				return false;
			}
		}
		SceneTeamController.Instance.RequestChangeRole(goBattleRole.GetCreatureDataId(), new RequestChangeRoleParams
		{
			FilterSameRole = true,
			GoDownWaitSkillEnd = true,
			ForceInheritTransform = false
		});
		return true;
	}

	public void Clear()
	{
	}
}
