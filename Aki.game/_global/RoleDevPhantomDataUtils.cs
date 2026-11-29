using System.Collections.Generic;

public class RoleDevPhantomDataUtils
{
	public static List<RoleDevPhantomSuitItemData> RefreshSuitDataListByRecommendInfo(int roleId, List<VisionFetterRecommendInfo> recommendInfo, int selectedRecommendPlanId)
	{
		List<RoleDevPhantomSuitItemData> list = new List<RoleDevPhantomSuitItemData>();
		if (recommendInfo == null || recommendInfo.Count == 0)
		{
			return list;
		}
		VisionFetterRecommendInfo visionFetterRecommendInfo = null;
		foreach (VisionFetterRecommendInfo item in recommendInfo)
		{
			if (item.GetPlanId() == selectedRecommendPlanId)
			{
				visionFetterRecommendInfo = item;
				break;
			}
		}
		if (visionFetterRecommendInfo == null)
		{
			foreach (VisionFetterRecommendInfo item2 in recommendInfo)
			{
				if (item2.GetRecommendFetterGroupId() == selectedRecommendPlanId)
				{
					visionFetterRecommendInfo = item2;
					break;
				}
			}
		}
		if (visionFetterRecommendInfo == null)
		{
			return list;
		}
		int recommendFetterGroupId = visionFetterRecommendInfo.GetRecommendFetterGroupId();
		EFetterGroupType fetterType = visionFetterRecommendInfo.GetFetterType();
		if (!(RoleDevConfig.Instance?.GetPhantomJumpGroupConfig(recommendFetterGroupId)).HasValue)
		{
			return list;
		}
		RoleDevPhantomSuitItemData roleDevPhantomSuitItemData = new RoleDevPhantomSuitItemData();
		roleDevPhantomSuitItemData.Init(recommendFetterGroupId, roleId, visionFetterRecommendInfo);
		list.Add(roleDevPhantomSuitItemData);
		if (fetterType == EFetterGroupType.Special)
		{
			int specialFetterSubGroupId = visionFetterRecommendInfo.GetSpecialFetterSubGroupId();
			if (specialFetterSubGroupId > 0 && (RoleDevConfig.Instance?.GetPhantomJumpGroupConfig(specialFetterSubGroupId)).HasValue)
			{
				RoleDevPhantomSuitItemData roleDevPhantomSuitItemData2 = new RoleDevPhantomSuitItemData();
				roleDevPhantomSuitItemData2.Init(specialFetterSubGroupId, roleId, visionFetterRecommendInfo);
				list.Add(roleDevPhantomSuitItemData2);
			}
		}
		return list;
	}

	public static List<VisionFetterRecommendInfo> SortRecommendInfo(List<VisionFetterRecommendInfo> recommendInfo)
	{
		recommendInfo.Sort((VisionFetterRecommendInfo a, VisionFetterRecommendInfo b) => b.GetUsage() - a.GetUsage());
		return recommendInfo;
	}

	public static List<RoleDevPhantomSuitItemData> RefreshSuitDataListByFetterGroupId(int roleId, int fetterGroupId)
	{
		List<RoleDevPhantomSuitItemData> list = new List<RoleDevPhantomSuitItemData>();
		if (!(RoleDevConfig.Instance?.GetPhantomJumpGroupConfig(fetterGroupId)).HasValue)
		{
			return list;
		}
		RoleDevPhantomSuitItemData roleDevPhantomSuitItemData = new RoleDevPhantomSuitItemData();
		roleDevPhantomSuitItemData.Init(fetterGroupId, roleId, null);
		list.Add(roleDevPhantomSuitItemData);
		return list;
	}

	public static int GetDefaultRecommendPlanId(int roleId)
	{
		List<VisionFetterRecommendInfo> roleFetterRecommendInfo = VisionRecommendModel.Instance.GetRoleFetterRecommendInfo(roleId);
		if (roleFetterRecommendInfo == null || roleFetterRecommendInfo.Count == 0)
		{
			return 0;
		}
		SortRecommendInfo(roleFetterRecommendInfo);
		return roleFetterRecommendInfo[0].GetPlanId();
	}
}
