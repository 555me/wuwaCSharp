using CSharpScript.Game.Module.RoleDev;

public class ObtainedRoleDevWeaponViewItemData : RoleDevWeaponViewItemDataBase
{
	private RoleDevWeaponDevItemDataBase? DevItemDataInternal;

	private RoleDevWeaponRecommendItemDataBase? RecommendItemDataInternal;

	private bool IsWeaponHighQualityInternal;

	protected override void InitByRoleType(int roleId, RoleDevViewModel roleDevViewModel)
	{
		InitBaseInfo(roleId);
		InitItemData(roleId);
		if (RoleDevViewModelInternal == null || !RoleDevViewModelInternal.CheckRoleIdIsCreated(roleId))
		{
			ERoleDevWeaponTabType weaponTabType = (IsWeaponHighQualityInternal ? ERoleDevWeaponTabType.WeaponDev : ERoleDevWeaponTabType.WeaponRecommend);
			RoleDevViewModelInternal.SetRoleWeaponTabType(roleId, weaponTabType);
		}
		else if (!IsWeaponHighQualityInternal)
		{
			RoleDevViewModelInternal.SetRoleWeaponTabType(roleId, ERoleDevWeaponTabType.WeaponRecommend);
		}
	}

	private void InitBaseInfo(int roleId)
	{
		WeaponInstance weaponInstanceByRoleId = WeaponModel.Instance.GetWeaponInstanceByRoleId(roleId);
		if (weaponInstanceByRoleId == null)
		{
			IsWeaponHighQualityInternal = true;
		}
		else
		{
			IsWeaponHighQualityInternal = WeaponModel.Instance.IsWeaponHighQuality(weaponInstanceByRoleId);
		}
	}

	private void InitItemData(int roleId)
	{
		DevItemDataInternal = RoleDevWeaponDevItemDataFactory.Create(roleId);
		RecommendItemDataInternal = RoleDevWeaponRecommendItemDataFactory.Create(roleId);
	}

	protected override bool GetIsRoleObtained()
	{
		return true;
	}

	protected override RoleDevWeaponDevItemDataBase? GetDevItemData()
	{
		return DevItemDataInternal;
	}

	protected override RoleDevWeaponRecommendItemDataBase? GetRecommendItemData()
	{
		return RecommendItemDataInternal;
	}

	protected override bool GetIsWeaponHighQuality()
	{
		return IsWeaponHighQualityInternal;
	}
}
