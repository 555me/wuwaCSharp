using System;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using FilterDefine;

public class PhantomItemData(int configId, int uniqueId, int functionValue, InventoryDefine.EItemDataType itemDataType) : AttributeItemData(configId, uniqueId, functionValue, itemDataType), IPhantomFilterData
{
	private int FetterGroupId;

	private int StackCount = 1;

	private long AddTime;

	public PhantomItem PhantomItem
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			return GetConfig().As<PhantomItem>().Value;
		}
	}

	public void SetFetterGroupId(int id)
	{
		FetterGroupId = id;
	}

	public void SetStackCount(int stackCount)
	{
		StackCount = stackCount;
	}

	public int GetStackCount()
	{
		return StackCount;
	}

	public bool IsStack()
	{
		return StackCount > 1;
	}

	public void SetAddTime(long addTime)
	{
		AddTime = addTime;
	}

	public long GetAddTime()
	{
		return AddTime;
	}

	public override TItemConfig GetConfig()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable phantomItemConfig = InventoryConfig.Instance.GetPhantomItemConfig(ConfigId);
		if (!phantomItemConfig.HasValue)
		{
			return null;
		}
		return phantomItemConfig.GetValueOrDefault();
	}

	public override InventoryDefine.EItemMainTypeId? GetMainType()
	{
		return InventoryDefine.EItemMainTypeId.Phantom;
	}

	public override InventoryDefine.EItemType? GetType()
	{
		return InventoryDefine.EItemType.Phantom;
	}

	public override int GetQuality()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem phantomItem = PhantomItem;
		return phantomItem.QualityId;
	}

	public override int GetSortIndex()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem phantomItem = PhantomItem;
		return phantomItem.SortIndex;
	}

	public override Span<int> GetItemAccess()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem phantomItem = PhantomItem;
		return phantomItem.GetItemAccessBytes();
	}

	public override int GetMaxStackCount()
	{
		return 1;
	}

	protected override void OnSetFunctionValue(int functionValue)
	{
		PhantomBattleModel.Instance.GetPhantomBattleData(UniqueId)?.OnFunctionValueChange(functionValue);
	}

	public override string GetDefaultDownText()
	{
		return ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById("VisionLevel"), (string)null) ?? "";
	}

	public override InventoryDefine.ERedDotDisableRule GetRedDotDisableRule()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem phantomItem = PhantomItem;
		return (InventoryDefine.ERedDotDisableRule)phantomItem.RedDotDisableRule;
	}

	public Nullable GetFetterGroupConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (FetterGroupId != 0)
		{
			return PhantomBattleConfig.Instance.GetFetterGroupById(FetterGroupId);
		}
		return PhantomBattleModel.Instance.GetPhantomBattleData(UniqueId)?.GetFetterGroupConfig();
	}

	public override InventoryDefine.IItemViewDataInfo GetItemViewDataInfo(ItemViewDefine.EItemOperationMode viewMode)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (GetConfig() == null)
		{
			return null;
		}
		PhantomItem phantomItem = PhantomItem;
		InventoryModel instance = InventoryModel.Instance;
		int uniqueId = GetUniqueId();
		return new InventoryDefine.ItemViewDataInfo(phantomItem.ItemId, 1, 0, phantomItem.QualityId, GetIsLock(), GetIsDeprecated(), instance.IsNewAttributeItem(uniqueId), ItemDataType, this, instance.IsAttributeItemHasRedDot(uniqueId), viewMode, isSelectOn: false, 0);
	}
}
