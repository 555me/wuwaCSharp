using System;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi;

public class OrnamentItemData : ItemDataBase
{
	public Ornament Ornament
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			return GetConfig().As<Ornament>().Value;
		}
	}

	public OrnamentItemData(int configId, int count, InventoryDefine.EItemDataType itemDataType)
		: base(configId, count, itemDataType)
	{
	}

	public override TItemConfig? GetConfig()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable ornamentConfig = RoleConfig.Instance.GetOrnamentConfig(ConfigId);
		if (!ornamentConfig.HasValue)
		{
			return null;
		}
		return ornamentConfig.GetValueOrDefault();
	}

	public override InventoryDefine.EItemMainTypeId? GetMainType()
	{
		return InventoryDefine.EItemMainTypeId.Special;
	}

	public override InventoryDefine.EItemType? GetType()
	{
		return InventoryDefine.EItemType.Ornament;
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
		Ornament ornament = Ornament;
		return ornament.QualityId;
	}

	public override int GetSortIndex()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (GetConfig() == null)
		{
			return 0;
		}
		Ornament ornament = Ornament;
		return ornament.SortIndex;
	}

	public override Span<int> GetItemAccess()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (GetConfig() == null)
		{
			return Span<int>.Empty;
		}
		Ornament ornament = Ornament;
		return ornament.GetItemAccessArray();
	}

	public override int GetUseCountLimit()
	{
		return 1;
	}

	public override InventoryDefine.ERedDotDisableRule GetRedDotDisableRule()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Ornament ornament = Ornament;
		return (InventoryDefine.ERedDotDisableRule)ornament.RedDotDisableRule;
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
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Ornament ornament = Ornament;
		if (!ornament.ShowUseButton)
		{
			return false;
		}
		return RoleOrnamentModel.Instance.IsOwnOrnament(ConfigId);
	}

	protected override bool OnIsShowInInventory()
	{
		return true;
	}

	public override InventoryDefine.IItemViewDataInfo GetItemViewDataInfo(ItemViewDefine.EItemOperationMode viewMode)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (GetConfig() == null)
		{
			return null;
		}
		InventoryModel instance = InventoryModel.Instance;
		int uniqueId = GetUniqueId();
		Ornament ornament = Ornament;
		int id = ornament.Id;
		ornament = Ornament;
		return new InventoryDefine.ItemViewDataInfo(id, 1, 0, ornament.QualityId, GetIsLock(), GetIsDeprecated(), instance.IsNewAttributeItem(uniqueId), ItemDataType, this, instance.IsCommonItemHasRedDot(uniqueId), viewMode, isSelectOn: false, 0);
	}
}
