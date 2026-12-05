using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;

namespace CSharpScript.Game.Module.ItemReward;

public class ItemRewardRoleDevelopStateTagUtil
{
	private static EItemRequirementState? GetRewardExpItemDevelopUpgradeState(int itemId)
	{
		return (RoleDevelopModel.Instance as IRoleDevelopExpStateProvider)?.GetExpItemRequirementState?.Invoke(itemId);
	}

	private static ERoleDevelopStateTagType? ConvertRequirementStateToTagType(EItemRequirementState? state)
	{
		return state switch
		{
			EItemRequirementState.Satisfied => (ERoleDevelopStateTagType?)ERoleDevelopStateTagType.Completed, 
			EItemRequirementState.Supplement => ERoleDevelopStateTagType.CanBeFilled, 
			EItemRequirementState.NotSatisfied => ERoleDevelopStateTagType.Lack, 
			_ => null, 
		};
	}

	private static ERoleDevelopStateTagType? GetRewardRoleDevelopStateTagType(RewardItemData rewardItemData)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		RoleDevelopModel instance = RoleDevelopModel.Instance;
		RoleDevConfig instance2 = RoleDevConfig.Instance;
		if (instance == null || instance2 == null || instance.DevTargetRoleId == 0)
		{
			return null;
		}
		int configId = rewardItemData.ConfigId;
		if (!instance.IsDevelopRoleNeedItem(configId))
		{
			return null;
		}
		Nullable itemJumpGroupConfig = instance2.GetItemJumpGroupConfig(configId);
		int? num;
		if (!itemJumpGroupConfig.HasValue)
		{
			num = null;
		}
		else
		{
			RoleDevItemJumpGroup valueOrDefault = itemJumpGroupConfig.GetValueOrDefault();
			num = valueOrDefault.ItemType;
		}
		int? num2 = num;
		if (num2 == 1 || num2 == 2)
		{
			ERoleDevelopStateTagType? result = ConvertRequirementStateToTagType(GetRewardExpItemDevelopUpgradeState(configId));
			if (result.HasValue)
			{
				return result;
			}
		}
		int developRoleNeedItemCount = instance.GetDevelopRoleNeedItemCount(configId);
		if (developRoleNeedItemCount <= 0)
		{
			return null;
		}
		if (InventoryModel.Instance.GetItemCountByConfigId(configId) >= developRoleNeedItemCount)
		{
			return ERoleDevelopStateTagType.Completed;
		}
		if (instance.IsDevelopRoleNeedItemCanBeSupplemented(configId))
		{
			return ERoleDevelopStateTagType.CanBeFilled;
		}
		return ERoleDevelopStateTagType.Lack;
	}

	public static void FillRewardRoleDevelopStateTagType(List<RewardItemData> rewardItemDataList)
	{
		RoleDevelopModel instance = RoleDevelopModel.Instance;
		if (instance == null || instance.DevTargetRoleId == 0)
		{
			return;
		}
		foreach (RewardItemData rewardItemData in rewardItemDataList)
		{
			ERoleDevelopStateTagType? rewardRoleDevelopStateTagType = GetRewardRoleDevelopStateTagType(rewardItemData);
			if (rewardRoleDevelopStateTagType.HasValue)
			{
				rewardItemData.SetRoleDevelopStateTagType(rewardRoleDevelopStateTagType);
			}
		}
	}
}
