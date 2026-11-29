using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Inventory;

public class ItemViewData
{
	private InventoryDefine.IItemViewDataInfo ItemViewInfo;

	public ItemViewData(InventoryDefine.IItemViewDataInfo itemViewInfo)
	{
		ItemViewInfo = itemViewInfo;
	}

	public void SetItemViewInfo(InventoryDefine.IItemViewDataInfo itemViewInfo)
	{
		ItemViewInfo = itemViewInfo;
	}

	public InventoryDefine.IItemViewDataInfo GetItemViewInfo()
	{
		return ItemViewInfo;
	}

	private void SetIsNew(bool isNew)
	{
		ItemViewInfo.IsNewItem = isNew;
	}

	public void SetIsLock(bool bIsLock)
	{
		ItemViewInfo.IsLock = bIsLock;
	}

	public void SetIsDeprecate(bool isDeprecate)
	{
		ItemViewInfo.IsDeprecate = isDeprecate;
	}

	public void SetHasRedDot(bool hasRedDot)
	{
		ItemViewInfo.HasRedDot = hasRedDot;
	}

	public InventoryDefine.ERedDotDisableRule GetRedDotDisableRule()
	{
		int configId = GetConfigId();
		return InventoryConfig.Instance.GetItemConfigData(configId)?.RedDotDisableRule ?? InventoryDefine.ERedDotDisableRule.None;
	}

	public int GetConfigId()
	{
		return ItemViewInfo.ConfigId;
	}

	public int? GetUniqueId()
	{
		return GetItemDataBase()?.GetUniqueId();
	}

	public int GetQuality()
	{
		return GetItemDataBase()?.GetQuality() ?? 0;
	}

	public void SetCount(int count)
	{
		ItemViewInfo.Count = count;
	}

	public int GetCount()
	{
		return ItemViewInfo.Count;
	}

	public void SetStackId(int stackId)
	{
		ItemViewInfo.StackId = stackId;
	}

	public int GetStackId()
	{
		return ItemViewInfo.StackId;
	}

	public void SetSelectOn(bool isSelectOn)
	{
		ItemViewInfo.IsSelectOn = isSelectOn;
	}

	public bool GetSelectOn()
	{
		return ItemViewInfo.IsSelectOn;
	}

	public void SetSelectNum(int selectNum)
	{
		ItemViewInfo.SelectOnNum = selectNum;
	}

	public int GetSelectNum()
	{
		return ItemViewInfo.SelectOnNum;
	}

	public ItemDataBase? GetItemDataBase()
	{
		return ItemViewInfo.ItemDataBase;
	}

	public InventoryDefine.EItemDataType GetItemDataType()
	{
		return ItemViewInfo.ItemDataType;
	}

	public int GetSortIndex()
	{
		return GetItemDataBase()?.GetSortIndex() ?? 0;
	}

	public void RemoveNewItem()
	{
		InventoryModel instance = InventoryModel.Instance;
		InventoryDefine.EItemDataType itemDataType = GetItemDataType();
		int configId = GetConfigId();
		int? uniqueId = GetUniqueId();
		if (itemDataType == InventoryDefine.EItemDataType.CommonItem)
		{
			instance.RemoveNewCommonItem(configId, uniqueId.Value);
		}
		else
		{
			instance.RemoveNewAttributeItem(uniqueId.Value);
		}
		SetIsNew(isNew: false);
	}

	public void RemoveRedDotItem()
	{
		InventoryModel instance = InventoryModel.Instance;
		InventoryDefine.EItemDataType itemDataType = GetItemDataType();
		int configId = GetConfigId();
		int? uniqueId = GetUniqueId();
		if (itemDataType == InventoryDefine.EItemDataType.CommonItem)
		{
			instance.RemoveRedDotCommonItem(configId, uniqueId.Value);
		}
		else
		{
			instance.RemoveRedDotAttributeItem(uniqueId.Value);
		}
		SetHasRedDot(hasRedDot: false);
	}

	public bool IsBuffItem()
	{
		return BuffItemConfig.Instance.IsBuffItem(GetConfigId());
	}

	public bool IsTeamBuffItem()
	{
		return BuffItemConfig.Instance.IsTeamBuffItem(GetConfigId());
	}

	public Nullable GetUiPlayItem()
	{
		return ConfigUiPlayItemById.GetConfig(GetConfigId(), true);
	}

	public InventoryDefine.EItemType? GetItemType()
	{
		return GetItemDataBase()?.GetType();
	}

	public int GetAttributeLevel()
	{
		InventoryDefine.EItemDataType itemDataType = GetItemDataType();
		int? uniqueId = GetUniqueId();
		return itemDataType switch
		{
			InventoryDefine.EItemDataType.PhantomItem => PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId.Value)?.GetPhantomLevel() ?? 0, 
			InventoryDefine.EItemDataType.WeaponItem => WeaponModel.Instance.GetWeaponLevelById(uniqueId.GetValueOrDefault()), 
			_ => 0, 
		};
	}

	public ItemViewDefine.EItemOperationMode GetItemOperationType()
	{
		return ItemViewInfo.ItemOperationMode;
	}

	public bool IsItemCanDestroy()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		switch (GetItemDataType())
		{
		case InventoryDefine.EItemDataType.CommonItem:
		{
			if (!(GetItemDataBase() is CommonItemData commonItemData))
			{
				return false;
			}
			ItemInfo value3 = commonItemData.GetConfig().As<ItemInfo>().Value;
			return value3.Destructible;
		}
		case InventoryDefine.EItemDataType.WeaponItem:
		{
			if (!(GetItemDataBase() is WeaponItemData weaponItemData))
			{
				return false;
			}
			int uniqueId2 = weaponItemData.GetUniqueId();
			WeaponInstance weaponInstance = ((uniqueId2 > 0) ? WeaponModel.Instance.GetWeaponDataByIncId(uniqueId2) : null);
			bool isLock2 = weaponItemData.GetIsLock();
			bool flag2 = weaponInstance != null && weaponInstance.GetRoleId() != 0;
			WeaponConf value2 = weaponItemData.GetConfig().As<WeaponConf>().Value;
			bool destructible = value2.Destructible;
			bool flag3 = weaponInstance?.HasWeaponCultivated() ?? false;
			if (destructible && !isLock2 && !flag2)
			{
				return !flag3;
			}
			return false;
		}
		case InventoryDefine.EItemDataType.PhantomItem:
		{
			if (!(GetItemDataBase() is PhantomItemData phantomItemData))
			{
				return false;
			}
			int uniqueId = phantomItemData.GetUniqueId();
			bool isLock = phantomItemData.GetIsLock();
			int? equipRole = PhantomBattleController.Instance.GetEquipRole(uniqueId);
			bool flag = equipRole.HasValue && equipRole.Value != 0;
			PhantomItem value = phantomItemData.GetConfig().As<PhantomItem>().Value;
			if (value.Destructible && !isLock)
			{
				return !flag;
			}
			return false;
		}
		default:
			return false;
		}
	}

	public bool IsEqual(ItemViewData itemViewDataB, bool? needStackEqual = null)
	{
		bool flag = GetConfigId() == itemViewDataB.GetConfigId();
		bool flag2 = GetUniqueId() == itemViewDataB.GetUniqueId();
		bool flag3 = GetStackId() == itemViewDataB.GetStackId();
		if (needStackEqual == true)
		{
			return flag & flag2 & flag3;
		}
		return flag & flag2;
	}
}
