using CSharpScript.Game.Module.RoleDev;

public class NotObtainedRoleDevWeaponViewItemData : RoleDevWeaponViewItemDataBase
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
			RoleDevViewModelInternal?.SetRoleWeaponTabType(roleId, ERoleDevWeaponTabType.WeaponDev);
		}
	}

	private void InitBaseInfo(int roleId)
	{
		if (RoleDevConfig.Instance.GetRoleDevProjectConfig(roleId).HasValue)
		{
			IsWeaponHighQualityInternal = true;
		}
	}

	private void InitItemData(int roleId)
	{
		DevItemDataInternal = RoleDevWeaponDevItemDataFactory.Create(roleId);
		RecommendItemDataInternal = RoleDevWeaponRecommendItemDataFactory.Create(roleId);
	}

	protected override bool GetIsRoleObtained()
	{
		return false;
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
