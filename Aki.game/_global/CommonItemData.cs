using System;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;

public class CommonItemData : ItemDataBase
{
	protected readonly int UniqueId;

	protected long EndTime;

	public CommonItemData(int configId, int uniqueId, int count, InventoryDefine.EItemDataType itemDataType, long? endTime = null)
		: base(configId, count, itemDataType)
	{
		UniqueId = uniqueId;
		EndTime = endTime.GetValueOrDefault();
	}

	public override TItemConfig? GetConfig()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(ConfigId);
		if (!itemConfig.HasValue)
		{
			return null;
		}
		return itemConfig.GetValueOrDefault();
	}

	public override int GetUniqueId()
	{
		return UniqueId;
	}

	public override InventoryDefine.EItemMainTypeId? GetMainType()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		TItemConfig config = GetConfig();
		if (config == null)
		{
			return null;
		}
		ItemInfo value = config.As<ItemInfo>().Value;
		return (InventoryDefine.EItemMainTypeId)value.MainTypeId;
	}

	public override InventoryDefine.EItemType? GetType()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		TItemConfig config = GetConfig();
		if (config == null)
		{
			return null;
		}
		ItemInfo value = config.As<ItemInfo>().Value;
		return (InventoryDefine.EItemType)value.ItemType;
	}

	public override int GetMaxStackCount()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		TItemConfig config = GetConfig();
		if (config == null)
		{
			return 0;
		}
		if (config == null)
		{
			return 0;
		}
		ItemInfo value = config.As<ItemInfo>().Value;
		return value.MaxStackableNum;
	}

	public override int GetQuality()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		TItemConfig config = GetConfig();
		if (config == null)
		{
			return 0;
		}
		ItemInfo value = config.As<ItemInfo>().Value;
		return value.QualityId;
	}

	public override int GetSortIndex()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		TItemConfig config = GetConfig();
		if (config == null)
		{
			return 0;
		}
		ItemInfo value = config.As<ItemInfo>().Value;
		return value.SortIndex;
	}

	public override Span<int> GetItemAccess()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		TItemConfig config = GetConfig();
		if (config == null)
		{
			return default;
		}
		ItemInfo value = config.As<ItemInfo>().Value;
		return value.GetItemAccessBytes();
	}

	public Span<int> GetShowTypeList()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		TItemConfig config = GetConfig();
		if (config == null)
		{
			return Span<int>.Empty;
		}
		ItemInfo value = config.As<ItemInfo>().Value;
		return value.GetShowTypesBytes();
	}

	public override int GetUseCountLimit()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		ItemInfo value = GetConfig().As<ItemInfo>().Value;
		return value.UseCountLimit;
	}

	public override InventoryDefine.ERedDotDisableRule GetRedDotDisableRule()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		ItemInfo value = GetConfig().As<ItemInfo>().Value;
		return (InventoryDefine.ERedDotDisableRule)value.RedDotDisableRule;
	}

	public override bool HasRedDot()
	{
		int configId = GetConfigId();
		return InventoryModel.Instance.IsCommonItemHasRedDot(configId);
	}

	public void SetEndTime(long endTime)
	{
		EndTime = endTime;
	}

	public bool IsLimitTimeItem()
	{
		if (EndTime > 0)
		{
			return !IsOverTime();
		}
		return false;
	}

	public long GetEndTime()
	{
		return EndTime;
	}

	public bool IsOverTime()
	{
		if (EndTime <= 0)
		{
			return false;
		}
		return (double)EndTime <= TimeUtil.Instance.GetServerTimeStamp();
	}

	public override bool IsValid()
	{
		return !IsOverTime();
	}

	public override bool IsBuffEquipItem()
	{
		return BuffItemConfig.Instance.IsEquipBuffItem(ConfigId);
	}

	public override bool IsBuffEquippedItem()
	{
		if (IsBuffEquipItem())
		{
			return BuffItemModel.Instance.IsEquippedBuffItem(ConfigId);
		}
		return false;
	}

	public override bool IsBuffItem()
	{
		return BuffItemConfig.Instance.IsBuffItem(ConfigId);
	}

	public override bool GetIsShowUseButton()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		ItemInfo value = GetConfig().As<ItemInfo>().Value;
		return value.ShowUseButton;
	}

	public override InventoryDefine.IItemViewDataInfo? GetItemViewDataInfo(ItemViewDefine.EItemOperationMode viewMode)
	{
		return null;
	}
}
