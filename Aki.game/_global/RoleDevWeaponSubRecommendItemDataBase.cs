using System;
using Aki.Config;

public class RoleDevWeaponSubRecommendItemDataBase
{
	protected int RoleIdInternal;

	protected int WeaponIdInternal;

	public int RoleId => RoleIdInternal;

	public int WeaponId => WeaponIdInternal;

	public bool HasRole => RoleModel.Instance.GetRoleInstanceById(RoleId) != null;

	public string WeaponName
	{
		get
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(WeaponIdInternal);
			if (!weaponConfigByItemId.HasValue)
			{
				return "";
			}
			WeaponConf value = weaponConfigByItemId.Value;
			return value.WeaponName;
		}
	}

	public int WeaponQuality
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(WeaponIdInternal);
			if (!weaponConfigByItemId.HasValue)
			{
				return 0;
			}
			WeaponConf value = weaponConfigByItemId.Value;
			return value.QualityId;
		}
	}

	public Nullable WeaponJumpGroupConfig => RoleDevConfig.Instance?.GetWeaponJumpGroupConfigByWeaponId(WeaponIdInternal);

	public bool IsCall
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Nullable weaponJumpGroupConfig = WeaponJumpGroupConfig;
			if (!weaponJumpGroupConfig.HasValue)
			{
				return false;
			}
			RoleDevWeaponJumpGroup value = weaponJumpGroupConfig.Value;
			int jumpType = value.JumpType;
			if (jumpType == 1 || jumpType == 2)
			{
				return RoleDevUtils.GetRoleGachaIds(WeaponIdInternal).Length != 0;
			}
			return false;
		}
	}

	public int GachaId
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Nullable weaponJumpGroupConfig = WeaponJumpGroupConfig;
			if (!weaponJumpGroupConfig.HasValue)
			{
				return 0;
			}
			RoleDevWeaponJumpGroup value = weaponJumpGroupConfig.Value;
			int jumpType = value.JumpType;
			if (jumpType == 1 || jumpType == 2)
			{
				int[] roleGachaIds = RoleDevUtils.GetRoleGachaIds(WeaponIdInternal);
				if (roleGachaIds.Length != 0)
				{
					return roleGachaIds[0];
				}
			}
			return 0;
		}
	}

	public bool IsEquipped
	{
		get
		{
			if (!HasRole)
			{
				return false;
			}
			int? weaponIdByRoleDataId = WeaponModel.Instance.GetWeaponIdByRoleDataId(RoleId);
			if (weaponIdByRoleDataId.HasValue)
			{
				return weaponIdByRoleDataId.Value == WeaponId;
			}
			return false;
		}
	}

	public bool IsObtained => InventoryModel.Instance.GetItemCountByConfigId(WeaponId) > 0;

	public void InitByWeaponId(int weaponId, int roleId)
	{
		RoleIdInternal = roleId;
		WeaponIdInternal = weaponId;
	}
}
