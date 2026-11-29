using System.Collections.Generic;
using Aki.Config;
using FilterDefine;

public class VisionDestroyFilter : CommonFilter
{
	protected object GetPhantomItemId(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		ItemViewData itemViewData = (ItemViewData)data;
		PhantomItem value = PhantomBattleModel.Instance.GetPhantomInstanceByItemId(itemViewData.GetConfigId()).PhantomItem.Value;
		return value.MonsterId;
	}

	private object GetPhantomFirstMainProp(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		PhantomItemData phantomItemData = (PhantomItemData)data;
		int phantomPropId = PhantomBattleModel.Instance.GetPhantomDataBase(phantomItemData.GetUniqueId()).GetPhantomFirstMainProp().PhantomPropId;
		PhantomMainPropItem phantomMainPropertyItemId = PhantomBattleConfig.Instance.GetPhantomMainPropertyItemId(phantomPropId);
		int addType = phantomMainPropertyItemId.AddType;
		int propId = phantomMainPropertyItemId.PropId;
		return PhantomBattleModel.Instance.GetSortRuleIdByPropIndex(propId, addType);
	}

	private object GetPhantomCost(object data, Dictionary<int, string> currentSelectMap)
	{
		PhantomItemData phantomItemData = (PhantomItemData)data;
		return PhantomBattleModel.Instance.GetPhantomDataBase(phantomItemData.GetUniqueId())?.GetCost() ?? 0;
	}

	protected override void OnInitFilterMap()
	{
		FilterMap.Add(FilterDefine.EFilterType.Phantom, GetPhantomItemId);
		FilterMap.Add(FilterDefine.EFilterType.PhantomRarity, VisionDestroyFilterLogic.GetPhantomRarity);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity1, GetPhantomItemId);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity2, GetPhantomItemId);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity3, GetPhantomItemId);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity4, GetPhantomItemId);
		FilterMap.Add(FilterDefine.EFilterType.VisionDestroyCost, VisionDestroyFilterLogic.GetPhantomCost);
		FilterMap.Add(FilterDefine.EFilterType.VisionDestroyQuality, VisionDestroyFilterLogic.GetPhantomQuality);
		FilterMap.Add(FilterDefine.EFilterType.VisionDestroyFetterGroup, VisionDestroyFilterLogic.GetVisionDestroyFetterGroup);
		FilterMap.Add(FilterDefine.EFilterType.VisionDestroyAttribute, VisionDestroyFilterLogic.GetVisionDestroyAttribute);
		FilterMap.Add(FilterDefine.EFilterType.PhantomDeprecate, VisionDestroyFilterLogic.GetPhantomDeprecate);
		FilterMap.Add(FilterDefine.EFilterType.PhantomManageFirstMainProp, GetPhantomFirstMainProp);
		FilterMap.Add(FilterDefine.EFilterType.PhantomManageCost, GetPhantomCost);
	}
}
