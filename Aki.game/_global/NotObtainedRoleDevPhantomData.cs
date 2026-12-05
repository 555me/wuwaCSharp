using System.Collections.Generic;

public class NotObtainedRoleDevPhantomData : RoleDevPhantomViewItemDataBase
{
	private List<RoleDevPhantomSuitItemData> SuitDataListInternal = new List<RoleDevPhantomSuitItemData>();

	protected override void InitByRoleType(int roleId)
	{
		if (RoleDevViewModel != null && !RoleDevViewModel.CheckRoleIdIsCreated(RoleId))
		{
			int defaultRecommendPlanId = RoleDevPhantomDataUtils.GetDefaultRecommendPlanId(RoleId);
			RoleDevViewModel.SetRoleRecommendPlanId(RoleId, defaultRecommendPlanId);
		}
		RefreshSuitDataList();
	}

	protected override List<RoleDevPhantomSuitItemData> GetSuitDataList()
	{
		return SuitDataListInternal;
	}

	public override void RefreshSuitDataList()
	{
		List<VisionFetterRecommendInfo> roleFetterRecommendInfo = VisionRecommendModel.Instance.GetRoleFetterRecommendInfo(RoleId);
		if (roleFetterRecommendInfo != null && RoleDevViewModel != null)
		{
			RoleDevPhantomDataUtils.SortRecommendInfo(roleFetterRecommendInfo);
			int roleRecommendPlanId = RoleDevViewModel.GetRoleRecommendPlanId(RoleId);
			SuitDataListInternal = RoleDevPhantomDataUtils.RefreshSuitDataListByRecommendInfo(RoleId, roleFetterRecommendInfo, roleRecommendPlanId);
		}
	}
}
