using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using FilterDefine;

public class ItemViewData : IPhantomFilterData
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

	public int GetUniqueId()
	{
		return GetItemDataBase()?.GetUniqueId() ?? 0;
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

	public ItemDataBase GetItemDataBase()
	{
		return ItemViewInfo.ItemDataBase;
	}

	public InventoryDefine.EItemDataType GetItemDataType()
	{
		return ItemViewInfo.ItemDataType;
	}

	public int GetSortIndex()
	{
		return GetItemDataBase().GetSortIndex();
	}

	public void RemoveNewItem()
	{
		InventoryModel instance = InventoryModel.Instance;
		InventoryDefine.EItemDataType itemDataType = GetItemDataType();
		int configId = GetConfigId();
		int uniqueId = GetUniqueId();
		if (itemDataType == InventoryDefine.EItemDataType.CommonItem)
		{
			instance.RemoveNewCommonItem(configId, uniqueId);
		}
		else
		{
			instance.RemoveNewAttributeItem(uniqueId);
		}
		SetIsNew(isNew: false);
	}

	public void RemoveRedDotItem()
	{
		InventoryModel instance = InventoryModel.Instance;
		InventoryDefine.EItemDataType itemDataType = GetItemDataType();
		int configId = GetConfigId();
		int uniqueId = GetUniqueId();
		if (itemDataType == InventoryDefine.EItemDataType.CommonItem)
		{
			instance.RemoveRedDotCommonItem(configId, uniqueId);
		}
		else
		{
			instance.RemoveRedDotAttributeItem(uniqueId);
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

	public UiPlayItem GetUiPlayItem()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return ConfigUiPlayItemById.GetConfig(GetConfigId(), true).Value;
	}

	public InventoryDefine.EItemType GetItemType()
	{
		return GetItemDataBase().GetType().Value;
	}

	public int GetAttributeLevel()
	{
		InventoryDefine.EItemDataType itemDataType = GetItemDataType();
		int uniqueId = GetUniqueId();
		return itemDataType switch
		{
			InventoryDefine.EItemDataType.PhantomItem => PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId)?.GetPhantomLevel() ?? 0, 
			InventoryDefine.EItemDataType.WeaponItem => WeaponModel.Instance.GetWeaponLevelById(uniqueId), 
			_ => 0, 
		};
	}

	public ItemViewDefine.EItemOperationMode GetItemOperationType()
	{
		return ItemViewInfo.ItemOperationMode;
	}

	public bool IsItemCanDestroy()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		switch (GetItemDataType())
		{
		case InventoryDefine.EItemDataType.CommonItem:
		{
			ItemInfo value2 = (GetItemDataBase() as CommonItemData).GetConfig().As<ItemInfo>().Value;
			return value2.Destructible;
		}
		case InventoryDefine.EItemDataType.WeaponItem:
		{
			WeaponItemData obj2 = GetItemDataBase() as WeaponItemData;
			int uniqueId2 = obj2.GetUniqueId();
			WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(uniqueId2);
			bool isLock2 = obj2.GetIsLock();
			bool flag2 = weaponDataByIncId != null && weaponDataByIncId.GetRoleId() != 0;
			WeaponConf weaponConfig = obj2.WeaponConfig;
			bool destructible = weaponConfig.Destructible;
			bool flag3 = weaponDataByIncId?.HasWeaponCultivated() ?? false;
			if (destructible && !isLock2 && !flag2)
			{
				return !flag3;
			}
			return false;
		}
		case InventoryDefine.EItemDataType.PhantomItem:
		{
			PhantomItemData obj = GetItemDataBase() as PhantomItemData;
			int uniqueId = obj.GetUniqueId();
			bool isLock = obj.GetIsLock();
			int? equipRole = PhantomBattleController.Instance.GetEquipRole(uniqueId);
			bool flag = equipRole.HasValue && equipRole != 0;
			PhantomItem value = obj.GetConfig().As<PhantomItem>().Value;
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
		if (needStackEqual.HasValue && needStackEqual.Value)
		{
			return flag & flag2 & flag3;
		}
		return flag & flag2;
	}
}
