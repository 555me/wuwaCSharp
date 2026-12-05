using CSharpScript.Game.Module.Inventory;

public class ConsumeItemUtil
{
	public static ConsumeItemData? GetConsumeItemData(InventoryDefine.IGetItemData getItemData, int count)
	{
		ItemDataBase itemDataBase = InventoryModel.Instance.GetItemDataBase(getItemData)[0];
		if (itemDataBase == null)
		{
			return null;
		}
		if (itemDataBase.GetType() == InventoryDefine.EItemType.Weapon)
		{
			return WeaponConsumeData(itemDataBase);
		}
		return MaterialConsumeData(itemDataBase, count);
	}

	protected static ConsumeItemData WeaponConsumeData(ItemDataBase itemDataBase)
	{
		ConsumeItemData consumeItemData = new ConsumeItemData();
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(itemDataBase.GetUniqueId());
		consumeItemData.IncId = itemDataBase.GetUniqueId();
		consumeItemData.ItemId = itemDataBase.GetConfigId();
		consumeItemData.ResonanceLevel = weaponDataByIncId.GetResonanceLevel();
		string text = TextConfig.Instance.GetTextById("LevelShow") ?? "";
		consumeItemData.BottomText = text.Replace("{0}", weaponDataByIncId.GetLevel().ToString());
		return consumeItemData;
	}

	protected static ConsumeItemData MaterialConsumeData(ItemDataBase itemDataBase, int count)
	{
		return new ConsumeItemData
		{
			IncId = itemDataBase.GetUniqueId(),
			ItemId = itemDataBase.GetConfigId(),
			BottomText = count + "/" + itemDataBase.GetCount()
		};
	}
}
