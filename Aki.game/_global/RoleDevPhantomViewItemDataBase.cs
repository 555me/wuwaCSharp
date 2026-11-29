using System.Collections.Generic;
using CSharpScript.Game.Module.RoleDev;

public abstract class RoleDevPhantomViewItemDataBase
{
	protected int RoleIdInternal;

	protected ERoleDevDataType RoleTypeInternal;

	protected RoleDevViewModel? RoleDevViewModelInternal;

	public int RoleId => RoleIdInternal;

	public ERoleDevDataType RoleType => RoleTypeInternal;

	public List<RoleDevPhantomSuitItemData> SuitDataList => GetSuitDataList();

	public bool IsRoleObtained => RoleType == ERoleDevDataType.Obtained;

	public bool IsForecast => RoleType == ERoleDevDataType.Forecast;

	public bool IsNotObtained => RoleType == ERoleDevDataType.NotObtained;

	public RoleDevViewModel? RoleDevViewModel => RoleDevViewModelInternal;

	public void InitByRoleId(int roleId, ERoleDevDataType roleType, RoleDevViewModel roleDevViewModel)
	{
		RoleIdInternal = roleId;
		RoleTypeInternal = roleType;
		RoleDevViewModelInternal = roleDevViewModel;
		InitByRoleType(roleId);
	}

	protected abstract void InitByRoleType(int roleId);

	protected abstract List<RoleDevPhantomSuitItemData> GetSuitDataList();

	public abstract void RefreshSuitDataList();
}
