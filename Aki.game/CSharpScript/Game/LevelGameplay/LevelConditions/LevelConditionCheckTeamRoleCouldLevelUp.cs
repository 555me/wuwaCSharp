using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckTeamRoleCouldLevelUp : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		ItemInfo[] roleCostExpList = RoleModel.Instance.GetRoleCostExpList();
		bool flag = false;
		ItemInfo[] array = roleCostExpList;
		for (int i = 0; i < array.Length; i++)
		{
			ItemInfo val = array[i];
			if (InventoryModel.Instance.GetItemCountByConfigId(val.Id) > 0)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		foreach (SceneTeamItem teamNormalRoleItem in SceneTeamModel.Instance.GetTeamNormalRoleItems(onlyMyRole: true))
		{
			int getConfigId = teamNormalRoleItem.GetConfigId;
			RoleLevelData levelData = RoleModel.Instance.GetRoleDataById(getConfigId).GetLevelData();
			if (levelData.GetLevel() < levelData.GetCurrentMaxLevel())
			{
				return true;
			}
		}
		return false;
	}
}
