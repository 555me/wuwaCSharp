using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Skin;

public class WeaponSkinData
{
	public readonly int SkinId;

	public readonly int RoleId;

	public bool IsEmptyData => SkinId == -1;

	public int? QualityId
	{
		get
		{
			if (IsEmptyData)
			{
				return null;
			}
			return InventoryConfig.Instance.GetItemConfigData(SkinId)?.QualityId;
		}
	}

	public string Name
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			if (IsEmptyData)
			{
				return SkinConfig.Instance.GetDefaultWeaponSkinName();
			}
			WeaponSkin weaponSkinConfig = SkinConfig.Instance.GetWeaponSkinConfig(SkinId);
			return weaponSkinConfig.Name;
		}
	}

	public string Description
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			if (IsEmptyData)
			{
				return SkinConfig.Instance.GetDefaultWeaponSkinDescription();
			}
			WeaponSkin weaponSkinConfig = SkinConfig.Instance.GetWeaponSkinConfig(SkinId);
			return weaponSkinConfig.BgDescription;
		}
	}

	public bool IsNew
	{
		get
		{
			if (IsEmptyData)
			{
				return false;
			}
			return NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.WeaponSkinRedDot, SkinId);
		}
	}

	public WeaponSkinData(int skinId, int roleId)
	{
		SkinId = skinId;
		RoleId = roleId;
	}

	public bool GetIsLock()
	{
		if (IsEmptyData)
		{
			return false;
		}
		return InventoryModel.Instance.GetItemCountByConfigId(SkinId) <= 0;
	}

	public bool IsCurrentEquipSkinId()
	{
		int skinIdByRoleId = WeaponSkinModel.Instance.GetSkinIdByRoleId(RoleId);
		return SkinId == skinIdByRoleId;
	}
}
