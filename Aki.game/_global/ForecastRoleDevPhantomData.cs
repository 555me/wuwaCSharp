using System.Collections.Generic;

public class ForecastRoleDevPhantomData : RoleDevPhantomViewItemDataBase
{
	private List<RoleDevPhantomSuitItemData> SuitDataListInternal = new List<RoleDevPhantomSuitItemData>();

	protected override void InitByRoleType(int roleId)
	{
		RefreshSuitDataList();
	}

	protected override List<RoleDevPhantomSuitItemData> GetSuitDataList()
	{
		return SuitDataListInternal;
	}

	public override void RefreshSuitDataList()
	{
		SuitDataListInternal.Clear();
	}
}
