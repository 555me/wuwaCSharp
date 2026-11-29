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
		List<SceneTeamItem> teamItems = SceneTeamModel.Instance.GetTeamItems();
		int count = teamItems.Count;
		int num = teamItems.IndexOf(getCurrentTeamItem);
		for (int i = 1; i < count; i++)
		{
			int num2 = num + i;
			if (num2 >= count)
			{
				num2 -= count;
			}
			SceneTeamItem sceneTeamItem = teamItems[num2];
			if ((!roleId.HasValue || roleId.Value == 0 || RoleConfig.Instance.GetBaseRoleId(sceneTeamItem.GetConfigId) == roleId.Value) && sceneTeamItem != null && sceneTeamItem.CanGoBattle() == EGoBattleResultType.Success)
			{
				CooperationController.Instance.TryCooperate(sceneTeamItem.GetCreatureDataId());
				break;
			}
		}
	}
}
