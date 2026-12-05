using System;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;

public class RoleSkinData
{
	public readonly int ItemId;

	private readonly RoleSkin RoleSkinConfig;

	private bool IsLock = true;

	public RoleSkinData(int itemId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		ItemId = itemId;
		RoleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(ItemId).GetValueOrDefault();
	}

	public ItemConfig GetItemConfig()
	{
		return InventoryConfig.Instance.GetItemConfigData(ItemId);
	}

	public int GetItemId()
	{
		return ItemId;
	}

	public string GetName()
	{
		return GetItemConfig().Name;
	}

	public string GetTitleName()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = GetRoleSkinConfig();
		return roleSkinConfig.TitleName;
	}

	public string GetSubTitle()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = GetRoleSkinConfig();
		return roleSkinConfig.SubDecName;
	}

	public string GetDesc()
	{
		return GetItemConfig().BgDescription;
	}

	public string GetFunctionDesc()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = GetRoleSkinConfig();
		return roleSkinConfig.FunctionDesc;
	}

	public int GetQuality()
	{
		return GetItemConfig().QualityId;
	}

	public bool IsLocked()
	{
		return IsLock;
	}

	public void LockSkin()
	{
		IsLock = true;
	}

	public void UnlockSkin()
	{
		IsLock = false;
	}

	public bool IsWear()
	{
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(GetRoleId());
		if (roleInstanceById != null)
		{
			return roleInstanceById.GetRoleSkinId() == ItemId;
		}
		return false;
	}

	public bool IsOriginalSkin()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = RoleSkinConfig;
		int roleId = roleSkinConfig.RoleId;
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(roleId).Value;
		return value.SkinId == ItemId;
	}

	public int GetItemCount()
	{
		return (!IsLocked()) ? 1 : 0;
	}

	public RoleSkin GetRoleSkinConfig()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return RoleSkinConfig;
	}

	public int GetRoleId()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = GetRoleSkinConfig();
		return roleSkinConfig.RoleId;
	}

	public int GetUiMeshId()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = RoleSkinConfig;
		return roleSkinConfig.UiMeshId;
	}

	public bool GetIfHaveRole()
	{
		return RoleModel.Instance.GetRoleInstanceById(GetRoleId()) != null;
	}

	public bool IsWearWeaponSkin()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (IsLocked())
		{
			return false;
		}
		if (!IsWear())
		{
			return false;
		}
		RoleSkin roleSkinConfig = RoleSkinConfig;
		int suitWeaponSkinId = roleSkinConfig.SuitWeaponSkinId;
		if (suitWeaponSkinId <= 0)
		{
			return false;
		}
		return WeaponSkinModel.Instance.GetSkinIdByRoleId(GetRoleId()) == suitWeaponSkinId;
	}

	public string GetBuyPreviewRoleCardPath()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = GetRoleSkinConfig();
		return roleSkinConfig.PreviewRoleCard;
	}

	public string GetBuyPreviewRoleQualityBgPath()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		QualityInfo value = ConfigQualityInfoById.GetConfig(GetQuality(), true).Value;
		return value.RoleSkinQualityBg;
	}

	public string GetShopBuyPreviewCardPath()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = GetRoleSkinConfig();
		return roleSkinConfig.BuyShopPreviewRoleCard;
	}

	public string GetSuitWeaponPreviewTexturePath()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable suitWeaponSkinConfig = GetSuitWeaponSkinConfig();
		object obj;
		if (!suitWeaponSkinConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			WeaponSkin valueOrDefault = suitWeaponSkinConfig.GetValueOrDefault();
			obj = valueOrDefault.CardIconPath;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetSuitWeaponQualityBgPath()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Nullable suitWeaponSkinConfig = GetSuitWeaponSkinConfig();
		int num;
		if (!suitWeaponSkinConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			WeaponSkin valueOrDefault = suitWeaponSkinConfig.GetValueOrDefault();
			num = valueOrDefault.QualityId;
		}
		QualityInfo value = ConfigQualityInfoById.GetConfig(num, true).Value;
		return value.WeaponSkinQualityBg;
	}

	public Nullable GetSuitWeaponSkinConfig()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (GetSuitWeaponSkinId() <= 0)
		{
			return null;
		}
		return SkinConfig.Instance.GetWeaponSkinConfig(GetSuitWeaponSkinId());
	}

	public int[] GetSuitWeaponMeshData()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable suitWeaponSkinConfig = GetSuitWeaponSkinConfig();
		if (!suitWeaponSkinConfig.HasValue)
		{
			return Array.Empty<int>();
		}
		WeaponSkin value = suitWeaponSkinConfig.Value;
		return value.GetModelsArray();
	}

	public int GetRoleMeshId()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = GetRoleSkinConfig();
		return roleSkinConfig.MeshId;
	}

	public int GetRoleUiMeshId()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = GetRoleSkinConfig();
		return roleSkinConfig.UiMeshId;
	}

	public string GetRoleBody()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = GetRoleSkinConfig();
		return roleSkinConfig.RoleBody;
	}

	public int GetSuitWeaponSkinId()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = GetRoleSkinConfig();
		int suitWeaponSkinId = roleSkinConfig.SuitWeaponSkinId;
		if (suitWeaponSkinId <= 0)
		{
			return -1;
		}
		return suitWeaponSkinId;
	}

	public string GetRoleStandPath()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = GetRoleSkinConfig();
		return roleSkinConfig.RoleStand;
	}

	public string GetSpineSkeletonData()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = GetRoleSkinConfig();
		return roleSkinConfig.SpineSkeletonData;
	}

	public string GetSmallSpineAtlas()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = GetRoleSkinConfig();
		return roleSkinConfig.SmallSpineAtlas;
	}

	public string GetPayShopPreviewRoleTexturePath()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = GetRoleSkinConfig();
		return roleSkinConfig.PayShopPreviewRoleTexturePath;
	}

	public string GetPayShopPreviewRoleTextureBgPath()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = GetRoleSkinConfig();
		return roleSkinConfig.PayShopPreviewRoleTextureBgPath;
	}

	public string GetPayShopPreviewWeaponTexturePath()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = GetRoleSkinConfig();
		return roleSkinConfig.PayShopPreviewWeaponTexturePath;
	}

	public string GetObtainFrameColor1()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = GetRoleSkinConfig();
		return roleSkinConfig.RoleObtainColor1;
	}

	public string GetObtainFrameColor2()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = GetRoleSkinConfig();
		return roleSkinConfig.RoleObtainColor2;
	}

	public string GetPayShopPreviewBuyRoleTexturePath()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = GetRoleSkinConfig();
		return roleSkinConfig.PayShopPreviewBuyRoleTexturePath;
	}

	public string GetPayShopPreviewBuyRoleSuitWeaponTexturePath()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = GetRoleSkinConfig();
		return roleSkinConfig.PayShopPreviewBuyRoleSuitWeaponTexturePath;
	}

	public string GetShareTexturePath()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleSkin roleSkinConfig = GetRoleSkinConfig();
		return roleSkinConfig.ShareTexturePath;
	}

	public bool GetHasNewFlag()
	{
		return NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.RoleSkinRedDot, GetItemId());
	}
}
