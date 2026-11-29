using System.Collections.Generic;
using CSharpScript.Game.Module.Inventory;
using FilterDefine;

public class ItemFilter : CommonFilter
{
	private object GetPhantomItemId(object data, Dictionary<int, string> currentSelectMap)
	{
		ItemViewData itemViewData = (ItemViewData)data;
		int configId = itemViewData.GetConfigId();
		if (InventoryConfig.Instance.GetItemDataTypeByConfigId(configId) == InventoryDefine.EItemDataType.PhantomItem)
		{
			int uniqueId = itemViewData.GetUniqueId();
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId);
			if (phantomBattleData == null)
			{
				return null;
			}
			return phantomBattleData.GetMonsterId();
		}
		return null;
	}

	protected override void OnInitFilterMap()
	{
		FilterMap.Add(FilterDefine.EFilterType.Phantom, GetPhantomItemId);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity1, GetPhantomItemId);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity2, GetPhantomItemId);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity3, GetPhantomItemId);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity4, GetPhantomItemId);
	}
}
