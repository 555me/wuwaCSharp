using CSharpScript.Game.Module.RoleDev;

public class ForecastRoleDevWeaponViewItemData : RoleDevWeaponViewItemDataBase
{
	private RoleDevWeaponDevItemDataBase? DevItemDataInternal;

	private readonly RoleDevWeaponRecommendItemDataBase? RecommendItemDataInternal;

	private bool IsWeaponHighQualityInternal;

	protected override void InitByRoleType(int roleId, RoleDevViewModel roleDevViewModel)
	{
		InitBaseInfo(roleId);
		InitItemData(roleId);
		RoleDevViewModelInternal?.SetRoleWeaponTabType(roleId, ERoleDevWeaponTabType.WeaponDev);
	}

	private void InitBaseInfo(int roleId)
	{
		IsWeaponHighQualityInternal = true;
	}

	private void InitItemData(int roleId)
	{
		DevItemDataInternal = RoleDevWeaponDevItemDataFactory.Create(roleId);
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
