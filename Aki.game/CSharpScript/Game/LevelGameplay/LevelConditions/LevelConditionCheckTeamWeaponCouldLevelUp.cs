using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckTeamWeaponCouldLevelUp : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		foreach (SceneTeamItem teamNormalRoleItem in SceneTeamModel.Instance.GetTeamNormalRoleItems(onlyMyRole: true))
		{
			int getConfigId = teamNormalRoleItem.GetConfigId;
			if (!(WeaponModel.Instance.GetWeaponDataByRoleDataId(getConfigId) is WeaponInstance weaponInstance) || weaponInstance == null)
			{
				continue;
			}
			List<ItemDataBase> weaponExpItemList = WeaponModel.Instance.GetWeaponExpItemList(weaponInstance.GetIncId());
			bool flag = false;
			foreach (ItemDataBase item in weaponExpItemList)
			{
				if (InventoryModel.Instance.GetItemCountByConfigId(item.GetConfigId()) > 0)
				{
					flag = true;
					break;
				}
			}
			if (flag && weaponInstance.GetLevel() < weaponInstance.GetCurrentMaxLevel())
			{
				return true;
			}
		}
		return false;
	}
}
