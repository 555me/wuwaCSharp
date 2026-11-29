using System;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;

public class WeaponItemData : AttributeItemData
{
	public WeaponConf WeaponConfig
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			return GetConfig().As<WeaponConf>().Value;
		}
	}

	public WeaponItemData(int configId, int uniqueId, int functionValue, InventoryDefine.EItemDataType itemDataType)
		: base(configId, uniqueId, functionValue, itemDataType)
	{
	}

	public override TItemConfig GetConfig()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable weaponItemConfig = InventoryConfig.Instance.GetWeaponItemConfig(ConfigId);
		if (!weaponItemConfig.HasValue)
		{
			return null;
		}
		return weaponItemConfig.GetValueOrDefault();
	}

	public override InventoryDefine.EItemMainTypeId? GetMainType()
	{
		return InventoryDefine.EItemMainTypeId.Weapon;
	}

	public override InventoryDefine.EItemType? GetType()
	{
		return InventoryDefine.EItemType.Weapon;
	}

	public override int GetQuality()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		WeaponConf weaponConfig = WeaponConfig;
		return weaponConfig.QualityId;
	}

	public override int GetSortIndex()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		WeaponConf weaponConfig = WeaponConfig;
		return weaponConfig.SortIndex;
	}

	public override Span<int> GetItemAccess()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		WeaponConf weaponConfig = WeaponConfig;
		return weaponConfig.GetItemAccessBytes();
	}

	public override int GetMaxStackCount()
	{
		return 1;
	}

	public override string GetDefaultDownText()
	{
		return ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById("LevelShow"), (string)null) ?? "";
	}

	public override InventoryDefine.ERedDotDisableRule GetRedDotDisableRule()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		WeaponConf weaponConfig = WeaponConfig;
		return (InventoryDefine.ERedDotDisableRule)weaponConfig.RedDotDisableRule;
	}

	public override InventoryDefine.IItemViewDataInfo GetItemViewDataInfo(ItemViewDefine.EItemOperationMode viewMode)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (GetConfig() == null)
		{
			return null;
		}
		WeaponConf weaponConfig = WeaponConfig;
		InventoryModel instance = InventoryModel.Instance;
		int uniqueId = GetUniqueId();
		return new InventoryDefine.ItemViewDataInfo(weaponConfig.ItemId, 1, 0, weaponConfig.QualityId, GetIsLock(), GetIsDeprecated(), instance.IsNewAttributeItem(uniqueId), ItemDataType, this, instance.IsAttributeItemHasRedDot(uniqueId), viewMode, isSelectOn: false, 0);
	}
}
