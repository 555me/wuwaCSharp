using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public abstract class ItemGridAbstract : GridProxyAbstract<TItem>
{
	private ItemConfig? ItemConfig;

	private int ItemId;

	private int ItemCount;

	private int UniqueId;

	private EUiViewName? BelongViewName;

	private readonly ItemGridAbstract? SourceItem;

	public ItemGridAbstract(AActor? commonItemActor = null, ItemGridAbstract? source = null, EUiViewName? belongView = null)
	{
		SourceItem = source;
		SetBelongViewName(belongView);
		if (commonItemActor != null)
		{
			CreateThenShowByActor(commonItemActor);
		}
	}

	protected ItemConfig? GetItemConfig()
	{
		if (SourceItem != null)
		{
			return SourceItem.GetItemConfig();
		}
		return ItemConfig;
	}

	public int GetItemId()
	{
		if (SourceItem != null)
		{
			return SourceItem.GetItemId();
		}
		return ItemId;
	}

	protected EUiViewName GetBelongView()
	{
		if (SourceItem != null)
		{
			return SourceItem.GetBelongView();
		}
		return BelongViewName.Value;
	}

	public override void Refresh(TItem data, bool isSelected, int gridIndex)
	{
		InventoryDefine.IGetItemData itemData = data.ItemData;
		RefreshByItemId(itemData.ItemId);
		ItemCount = data.Count;
		UniqueId = itemData.IncId;
	}

	public void RefreshByItemId(int itemId)
	{
		ItemId = itemId;
		ItemConfig = InventoryConfig.Instance.GetItemConfigData(itemId);
		if (InstanceOfBehaviourPop(this))
		{
			((IItemGrid)this).RefreshQualitySprite();
			((IItemGrid)this).RefreshTextureIcon();
		}
	}

	public void ShowDefaultDownText()
	{
		if (InstanceOfBehaviourPop(this))
		{
			((IItemGrid)this).RefreshTextDown(showState: true, GetDefaultDownText());
		}
	}

	public string GetDefaultDownText()
	{
		AttributeItemData attributeItemData = InventoryModel.Instance.GetAttributeItemData(UniqueId);
		if (ItemCount > 1)
		{
			return ItemCount.ToString();
		}
		if (!StringUtils.IsEmpty(attributeItemData?.GetDefaultDownText()))
		{
			if (attributeItemData is PhantomItemData)
			{
				int phantomLevel = PhantomBattleModel.Instance.GetPhantomBattleData(UniqueId).GetPhantomLevel();
				return StringUtils.Format(attributeItemData.GetDefaultDownText(), new string[1] { phantomLevel.ToString() });
			}
			if (attributeItemData is WeaponItemData)
			{
				int level = WeaponModel.Instance.GetWeaponDataByIncId(UniqueId).GetLevel();
				return StringUtils.Format(attributeItemData.GetDefaultDownText(), new string[1] { level.ToString() });
			}
		}
		return ItemCount.ToString();
	}

	private bool InstanceOfBehaviourPop(object obj)
	{
		if (obj is IItemGrid itemGrid)
		{
			return itemGrid.IsItemGrid;
		}
		return false;
	}

	public void SetBelongViewName(EUiViewName? viewName)
	{
		BelongViewName = viewName;
	}
}
