using System;
using AkiClient.Game.Aki.Data.Fight.Struct;
using UnrealEngine;

public class QteCooperationHandler : ICooperationHandler
{
	public bool Trigger(SceneTeamItem goDownRole, SceneTeamItem goBattleRole, ICooperationParams? @params = null)
	{
		if (!goBattleRole.IsMyRole())
		{
			if (goDownRole.IsMecha() || goBattleRole.IsMecha())
			{
				return true;
			}
			Log.Instance.Info((ELogModule)43, (ELogAuthor)49, "上场角色为其他玩家的角色", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)goBattleRole.GetCreatureDataId())));
			SceneTeamController.Instance.TryUseMultiQte(goBattleRole.EntityHandle);
			return true;
		}
		EntityHandle entityHandle = goDownRole.EntityHandle;
		EntityHandle entityHandle2 = goBattleRole.EntityHandle;
		RoleQteComponent component = ((Entity)entityHandle.Entity).GetComponent<RoleQteComponent>();
		RoleQteComponent component2 = ((Entity)entityHandle2.Entity).GetComponent<RoleQteComponent>();
		BaseTagComponent component3 = ((Entity)entityHandle.Entity).GetComponent<BaseTagComponent>();
		if (component == null || component2 == null)
		{
			return false;
		}
		SQteTag qteTagData = component2.GetQteTagData();
		if ((UnrealScriptStructProxy)(object)qteTagData == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		_003C_003Ey__InlineArray3<int> buffer = default;
		buffer[0] = GameplayTagDefine.EGameplayTagId["行为状态.位置状态.攀爬"];
		buffer[1] = GameplayTagDefine.EGameplayTagId["行为状态.位置状态.水中"];
		buffer[2] = GameplayTagDefine.EGameplayTagId["角色.机甲通用.状态.水中"];
		bool num = !component3.HasAnyTag((ReadOnlySpan<int>)buffer) && component2.IsQteReady(entityHandle);
		bool flag = false;
		if (num)
		{
			component.UseExitSkill(entityHandle2);
			flag = component2.ExecuteQte(entityHandle);
		}
		return !(flag ? qteTagData.ChangeRoleOnQte : qteTagData.ChangeRole);
	}

	public void Clear()
	{
	}
}
