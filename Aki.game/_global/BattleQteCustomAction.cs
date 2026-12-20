using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.RoleUi;

public static class BattleQteCustomAction
{
	public static void battleQteChangeRole(int? roleId = null)
	{
		SceneTeamItem getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
		if (getCurrentTeamItem != null)
		{
			EntityHandle? entityHandle = getCurrentTeamItem.EntityHandle;
			bool? flag;
			if (entityHandle == null)
			{
				flag = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				flag = ((entity == null) ? ((bool?)null) : ((Entity)entity).GetComponent<BaseTagComponent>()?.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"]));
			}
			bool? flag2 = flag;
			if (flag2 == true)
			{
				return;
			}
		}
		SceneTeamItem sceneTeamItem = FindChangeRoleTarget(getCurrentTeamItem, roleId);
		if (sceneTeamItem != null)
		{
			CooperationController.Instance.TryCooperate(sceneTeamItem.GetCreatureDataId(), new CooperationParams
			{
				Source = ECooperationActionSource.QteChangeRole
			});
		}
	}

	internal static SceneTeamItem? FindChangeRoleTarget(SceneTeamItem? currentItem, int? roleId = null)
	{
		bool flag = currentItem?.IsMecha() ?? false;
		List<SceneTeamItem> teamNormalRoleItems = SceneTeamModel.Instance.GetTeamNormalRoleItems();
		int num = 0;
		int num2 = teamNormalRoleItems.Count;
		if (flag)
		{
			long? num3;
			if (currentItem == null)
			{
				num3 = null;
			}
			else
			{
				EntityHandle? entityHandle = currentItem.EntityHandle;
				if (entityHandle == null)
				{
					num3 = null;
				}
				else
				{
					WorldEntity? entity = entityHandle.Entity;
					num3 = ((entity == null) ? ((long?)null) : ((Entity)entity).GetComponent<MechaPerformComponent>()?.GetDriver());
				}
			}
			long? driverId = num3;
			if (driverId.HasValue && driverId.Value != 0L)
			{
				num = Math.Max(0, teamNormalRoleItems.FindIndex((SceneTeamItem item) => item.GetCreatureDataId() == driverId.Value));
			}
		}
		else
		{
			int num4 = teamNormalRoleItems.IndexOf(currentItem);
			if (num4 >= 0)
			{
				num = num4 + 1;
				num2--;
			}
		}
		for (int num5 = 0; num5 < num2; num5++)
		{
			SceneTeamItem sceneTeamItem = teamNormalRoleItems[(num + num5) % teamNormalRoleItems.Count];
			if ((!flag || !sceneTeamItem.IsAutoRole()) && (!roleId.HasValue || roleId.Value == 0 || RoleConfig.Instance.GetBaseRoleId(sceneTeamItem.GetConfigId) == roleId.Value) && sceneTeamItem.CanGoBattle() == EGoBattleResultType.Success)
			{
				return sceneTeamItem;
			}
		}
		return null;
	}
}
