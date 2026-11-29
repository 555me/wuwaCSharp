using CSharpScript.Game.Module.RoleDev;

public abstract class RoleDevWeaponViewItemDataBase
{
	protected int RoleIdInternal;

	protected ERoleDevDataType RoleTypeInternal;

	protected RoleDevViewModel? RoleDevViewModelInternal;

	public int RoleId => RoleIdInternal;

	public ERoleDevDataType RoleType => RoleTypeInternal;

	public bool IsRoleObtained => GetIsRoleObtained();

	public RoleDevWeaponDevItemDataBase? DevItemData => GetDevItemData();

	public RoleDevWeaponRecommendItemDataBase? RecommendItemData => GetRecommendItemData();

	public bool IsWeaponHighQuality => GetIsWeaponHighQuality();

	public bool IsRoleObtainedType => RoleType == ERoleDevDataType.Obtained;

	public ERoleDevWeaponTabType TabType
	{
		get
		{
			if (RoleDevViewModelInternal == null)
			{
				return ERoleDevWeaponTabType.None;
			}
			return RoleDevViewModelInternal.GetRoleWeaponTabType(RoleId);
		}
		set
		{
			if (RoleDevViewModelInternal != null)
			{
				RoleDevViewModelInternal.SetRoleWeaponTabType(RoleId, value);
			}
		}
	}

	public void InitByRoleId(int roleId, ERoleDevDataType roleType, RoleDevViewModel roleDevViewModel)
	{
		RoleIdInternal = roleId;
		RoleTypeInternal = roleType;
		RoleDevViewModelInternal = roleDevViewModel;
		InitByRoleType(roleId, roleDevViewModel);
	}

	protected abstract void InitByRoleType(int roleId, RoleDevViewModel roleDevViewModel);

	protected virtual void CheckTabType()
	{
	}

	protected abstract bool GetIsRoleObtained();

	protected abstract RoleDevWeaponDevItemDataBase? GetDevItemData();

	protected abstract RoleDevWeaponRecommendItemDataBase? GetRecommendItemData();

	protected abstract bool GetIsWeaponHighQuality();
}
