using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using FilterDefine;

public class InventoryFilter : CommonFilter
{
	private object GetItemQualityId(object data, Dictionary<int, string> currentSelectMap)
	{
		return ((ItemViewData)data).GetQuality();
	}

	private object GetWeaponTypeId(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		ItemViewData itemViewData = (ItemViewData)data;
		int configId = itemViewData.GetConfigId();
		if (InventoryConfig.Instance.GetItemDataTypeByConfigId(configId) == InventoryDefine.EItemDataType.WeaponItem)
		{
			int uniqueId = itemViewData.GetUniqueId();
			WeaponItemData weaponItemData = InventoryModel.Instance.GetWeaponItemData(uniqueId);
			if (weaponItemData == null)
			{
				return null;
			}
			WeaponConf value = weaponItemData.GetConfig().As<WeaponConf>().Value;
			return value.WeaponType;
		}
		return null;
	}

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

	private bool GetSelectOnState(object data)
	{
		ItemViewData itemViewData = (ItemViewData)data;
		bool selectOn = itemViewData.GetSelectOn();
		bool flag = itemViewData.GetItemOperationType() == ItemViewDefine.EItemOperationMode.Destruction;
		return selectOn & flag;
	}

	protected override void OnInitFilterMap()
	{
		FilterMap.Add(FilterDefine.EFilterType.ItemQuality, GetItemQualityId);
		FilterMap.Add(FilterDefine.EFilterType.Weapon, GetWeaponTypeId);
		FilterMap.Add(FilterDefine.EFilterType.Phantom, GetPhantomItemId);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity1, GetPhantomItemId);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity2, GetPhantomItemId);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity3, GetPhantomItemId);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity4, GetPhantomItemId);
		FilterMap.Add(FilterDefine.EFilterType.PhantomRarity, VisionDestroyFilterLogic.GetPhantomRarity);
		FilterMap.Add(FilterDefine.EFilterType.VisionDestroyCost, VisionDestroyFilterLogic.GetPhantomCost);
		FilterMap.Add(FilterDefine.EFilterType.VisionDestroyQuality, VisionDestroyFilterLogic.GetPhantomQuality);
		FilterMap.Add(FilterDefine.EFilterType.VisionDestroyFetterGroup, VisionDestroyFilterLogic.GetVisionDestroyFetterGroup);
		FilterMap.Add(FilterDefine.EFilterType.VisionDestroyAttribute, VisionDestroyFilterLogic.GetVisionDestroyAttribute);
		FilterMap.Add(FilterDefine.EFilterType.PhantomDeprecate, VisionDestroyFilterLogic.GetPhantomDeprecate);
	}

	public override TDefaultFilter[] DefaultFilterList()
	{
		return new TDefaultFilter[1] { GetSelectOnState };
	}
}
