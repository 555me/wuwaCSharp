using System;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Skin;

public class CalabashSkinItemData : ItemDataBase
{
	public CalabashSkin CalabashSkin
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			return GetConfig().As<CalabashSkin>().Value;
		}
	}

	public CalabashSkinItemData(int configId, int count, InventoryDefine.EItemDataType itemDataType)
		: base(configId, count, itemDataType)
	{
	}

	public override TItemConfig? GetConfig()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return SkinConfig.Instance.GetCalabashSkinConfig(ConfigId);
	}

	public override InventoryDefine.EItemMainTypeId? GetMainType()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (GetConfig() == null)
		{
			return null;
		}
		CalabashSkin calabashSkin = CalabashSkin;
		return (InventoryDefine.EItemMainTypeId)calabashSkin.MainTypeId;
	}

	public override InventoryDefine.EItemType? GetType()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (GetConfig() == null)
		{
			return null;
		}
		CalabashSkin calabashSkin = CalabashSkin;
		return (InventoryDefine.EItemType)calabashSkin.ItemType;
	}

	public override int GetMaxStackCount()
	{
		return 1;
	}

	public override int GetQuality()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (GetConfig() == null)
		{
			return 0;
		}
		CalabashSkin calabashSkin = CalabashSkin;
		return calabashSkin.QualityId;
	}

	public override int GetSortIndex()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (GetConfig() == null)
		{
			return 0;
		}
		CalabashSkin calabashSkin = CalabashSkin;
		return calabashSkin.SortIndex;
	}

	public override Span<int> GetItemAccess()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (GetConfig() != null)
		{
			CalabashSkin calabashSkin = CalabashSkin;
			return calabashSkin.GetItemAccessBytes();
		}
		return Span<int>.Empty;
	}

	public override int GetUseCountLimit()
	{
		return 1;
	}

	public override InventoryDefine.ERedDotDisableRule GetRedDotDisableRule()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		CalabashSkin calabashSkin = CalabashSkin;
		return (InventoryDefine.ERedDotDisableRule)calabashSkin.RedDotDisableRule;
	}

	public override bool HasRedDot()
	{
		int configId = GetConfigId();
		return InventoryModel.Instance.IsCommonItemHasRedDot(configId);
	}

	public override bool IsValid()
	{
		return true;
	}

	public override bool GetIsShowUseButton()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		CalabashSkin value = GetConfig().As<CalabashSkin>().Value;
		return value.ShowUseButton;
	}

	protected override bool OnIsShowInInventory()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (GetType() == InventoryDefine.EItemType.Virtual)
		{
			return false;
		}
		CalabashSkin value = GetConfig().As<CalabashSkin>().Value;
		return value.ShowInInventory;
	}

	public override InventoryDefine.IItemViewDataInfo GetItemViewDataInfo(ItemViewDefine.EItemOperationMode viewMode)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (GetConfig() == null)
		{
			return null;
		}
		CalabashSkin value = GetConfig().As<CalabashSkin>().Value;
		InventoryModel instance = InventoryModel.Instance;
		int uniqueId = GetUniqueId();
		return new InventoryDefine.ItemViewDataInfo(value.Id, 1, 0, value.QualityId, GetIsLock(), GetIsDeprecated(), instance.IsNewAttributeItem(uniqueId), ItemDataType, this, instance.IsCommonItemHasRedDot(uniqueId), viewMode, isSelectOn: false, 0);
	}
}
