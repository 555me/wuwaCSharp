using System;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;

public abstract class ItemDataBase
{
	protected readonly int ConfigId;

	protected int Count;

	protected int LastCount;

	protected InventoryDefine.EItemDataType ItemDataType;

	public ItemDataBase(int configId, int count, InventoryDefine.EItemDataType itemDataType)
	{
		ConfigId = configId;
		Count = count;
		ItemDataType = itemDataType;
	}

	public int GetConfigId()
	{
		return ConfigId;
	}

	public virtual int GetUniqueId()
	{
		return 0;
	}

	public void SetCount(int count)
	{
		LastCount = Count;
		Count = count;
	}

	public int GetCount()
	{
		return Count;
	}

	public int GetLastCount()
	{
		return LastCount;
	}

	public InventoryDefine.EItemDataType GetItemDataType()
	{
		return ItemDataType;
	}

	public Nullable GetItemTypeConfig()
	{
		InventoryDefine.EItemType? type = GetType();
		if (!type.HasValue)
		{
			return null;
		}
		return InventoryConfig.Instance.GetItemTypeConfig((int)type.Value);
	}

	public bool CanLock()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemTypeConfig = GetItemTypeConfig();
		if (!itemTypeConfig.HasValue)
		{
			return false;
		}
		TypeInfo value = itemTypeConfig.Value;
		return value.Lock;
	}

	public bool CanDeprecate()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemTypeConfig = GetItemTypeConfig();
		if (!itemTypeConfig.HasValue)
		{
			return false;
		}
		TypeInfo value = itemTypeConfig.Value;
		return value.Deprecate;
	}

	public QualityInfo GetQualityConfig()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		int quality = GetQuality();
		return InventoryConfig.Instance.GetItemQualityConfig(quality).Value;
	}

	public virtual bool GetIsLock()
	{
		return false;
	}

	public virtual bool GetIsDeprecated()
	{
		return false;
	}

	public virtual bool GetIsShowUseButton()
	{
		return false;
	}

	public virtual bool IsBuffEquipItem()
	{
		return false;
	}

	public virtual bool IsBuffEquippedItem()
	{
		return false;
	}

	public virtual bool IsBuffItem()
	{
		return false;
	}

	public bool IsShowInInventory()
	{
		return OnIsShowInInventory();
	}

	protected virtual bool OnIsShowInInventory()
	{
		return GetType() != InventoryDefine.EItemType.Virtual;
	}

	public abstract TItemConfig GetConfig();

	public abstract InventoryDefine.EItemMainTypeId? GetMainType();

	public new abstract InventoryDefine.EItemType? GetType();

	public abstract int GetSortIndex();

	public abstract Span<int> GetItemAccess();

	public abstract int GetQuality();

	public abstract int GetMaxStackCount();

	public abstract int GetUseCountLimit();

	public abstract InventoryDefine.ERedDotDisableRule GetRedDotDisableRule();

	public abstract bool HasRedDot();

	public abstract bool IsValid();

	public abstract InventoryDefine.IItemViewDataInfo? GetItemViewDataInfo(ItemViewDefine.EItemOperationMode viewMode);
}
