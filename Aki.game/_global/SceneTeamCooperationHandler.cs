using System;
using System.Collections.Generic;

public class SceneTeamCooperationHandler : ICooperationHandler
{
	public bool Trigger(SceneTeamItem goDownRole, SceneTeamItem goBattleRole, ICooperationParams? @params = null)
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
		bool value = ((@params == null || @params.Source != ECooperationActionSource.MechaCommonSkill) && goDownRole.IsMecha() && !goBattleRole.IsMecha()) || @params?.ShouldAiPossess == true;
		SceneTeamController.Instance.RequestChangeRole(goBattleRole.GetCreatureDataId(), new RequestChangeRoleParams
		{
			FilterSameRole = true,
			GoDownWaitSkillEnd = true,
			ForceInheritTransform = (@params?.ForceInheritTransform == true),
			AiPossessWhenGoDown = value,
			MechaDriverPoly = CalcMechaDriverChangeMethod(goDownRole, goBattleRole, @params),
			CanUseGoBattleSkill = @params?.UseGoBattleSkill
		});
		return true;
	}

	private EMechaDriverUpdatePoly CalcMechaDriverChangeMethod(SceneTeamItem goDownRole, SceneTeamItem goBattleRole, ICooperationParams? @params = null)
	{
		bool flag = @params != null && @params.Source == ECooperationActionSource.MechaCommonSkill;
		if (goDownRole.IsMecha())
		{
			return EMechaDriverUpdatePoly.Clear;
		}
		if (flag && !goDownRole.IsMecha() && goBattleRole.IsMecha())
		{
			return EMechaDriverUpdatePoly.UseGoDown;
		}
		return EMechaDriverUpdatePoly.Keep;
	}

	public void Clear()
	{
	}
}
