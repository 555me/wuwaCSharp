using System;
using System.Collections.Generic;
using Aki.Config;

public class VisionDestroyFilterLogic
{
	private const int SUBATTRIBUTEID = 23;

	private const int COSTATTRIBUTEID = 1000;

	private static int GetDataConfigId(object data)
	{
		if (data is PhantomItemData phantomItemData)
		{
			return phantomItemData.GetConfigId();
		}
		if (data is ItemViewData itemViewData)
		{
			return itemViewData.GetConfigId();
		}
		return 0;
	}

	private static int GetDataUniqueId(object data)
	{
		if (data is PhantomItemData phantomItemData)
		{
			return phantomItemData.GetUniqueId();
		}
		if (data is ItemViewData itemViewData)
		{
			return itemViewData.GetUniqueId();
		}
		return 0;
	}

	public static object GetPhantomRarity(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem valueOrDefault = PhantomBattleModel.Instance.GetPhantomInstanceByItemId(GetDataConfigId(data)).PhantomItem.GetValueOrDefault();
		return valueOrDefault.Rarity;
	}

	public static object GetPhantomCost(object data, Dictionary<int, string> currentSelectMap)
	{
		int cost = PhantomBattleModel.Instance.GetPhantomDataBase(GetDataUniqueId(data)).GetCost();
		return PhantomBattleConfigDefine.COSTLIST.IndexOf(cost);
	}

	public static object GetPhantomQuality(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem valueOrDefault = PhantomBattleModel.Instance.GetPhantomInstanceByItemId(GetDataConfigId(data)).PhantomItem.GetValueOrDefault();
		return valueOrDefault.QualityId;
	}

	public static object GetVisionDestroyFetterGroup(object data, Dictionary<int, string> currentSelectMap)
	{
		return PhantomBattleModel.Instance.GetPhantomDataBase(GetDataUniqueId(data))?.GetFetterGroupId() ?? 0;
	}

	public static object GetVisionDestroyAttribute(object data, Dictionary<int, string> currentSelectMap)
	{
		List<int> list = new List<int>(currentSelectMap.Keys);
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomDataBase(GetDataUniqueId(data)) as PhantomBattleData;
		bool flag = false;
		foreach (int item in list)
		{
			int visionAttribute;
			if (item >= 1000)
			{
				List<PhantomSortStruct> propData = phantomBattleData?.GetMainPropArray();
				bool ifPercentage = Array.IndexOf(PhantomBattleConfig.Instance.GetVisionMainPercentageAttributeSortArray(), item) >= 0;
				int mainAttributeKey = PhantomBattleModel.Instance.GetMainAttributeKey(item);
				int mainAttributeCost = PhantomBattleModel.Instance.GetMainAttributeCost(item);
				if (phantomBattleData.GetCost() != mainAttributeCost)
				{
					continue;
				}
				visionAttribute = GetVisionAttribute(propData, mainAttributeKey, ifPercentage);
			}
			else if (item >= 23)
			{
				List<PhantomSortStruct> propData2 = phantomBattleData?.GetSubPropArray();
				bool ifPercentage2 = Array.IndexOf(PhantomBattleConfig.Instance.GetVisionSubPercentageAttributeSortArray(), item) >= 0;
				int subAttributeKey = PhantomBattleModel.Instance.GetSubAttributeKey(item);
				visionAttribute = GetVisionAttribute(propData2, subAttributeKey, ifPercentage2);
			}
			else
			{
				List<PhantomSortStruct> propData3 = phantomBattleData?.GetMainPropArray();
				bool ifPercentage3 = Array.IndexOf(PhantomBattleConfig.Instance.GetVisionMainPercentageAttributeSortArray(), item) >= 0;
				int mainAttributeKey2 = PhantomBattleModel.Instance.GetMainAttributeKey(item);
				visionAttribute = GetVisionAttribute(propData3, mainAttributeKey2, ifPercentage3);
			}
			if (visionAttribute > 0)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			return list.ToArray();
		}
		return new int[1];
	}

	private static int GetVisionAttribute(List<PhantomSortStruct>? propData, int propKey, bool ifPercentage = false)
	{
		if (propData == null)
		{
			return 0;
		}
		int count = propData.Count;
		for (int i = 0; i < count; i++)
		{
			if (propData[i].PhantomPropId == propKey)
			{
				if (ifPercentage && propData[i].IfPercentage)
				{
					return propData[i].Value;
				}
				if (!ifPercentage && !propData[i].IfPercentage)
				{
					return propData[i].Value;
				}
			}
		}
		return 0;
	}

	public static object GetPhantomDeprecate(object data, Dictionary<int, string> currentSelectMap)
	{
		PhantomDataBase phantomDataBase = PhantomBattleModel.Instance.GetPhantomDataBase(GetDataUniqueId(data));
		if (phantomDataBase != null && phantomDataBase.GetIsLock())
		{
			return 2;
		}
		return (phantomDataBase?.GetIsDeprecated() ?? false) ? 1 : 0;
	}
}
