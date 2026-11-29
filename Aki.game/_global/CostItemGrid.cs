using System;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class CostItemGrid : GridProxyAbstract<ISelectedData>
{
	private ItemGridVariantSelect? ItemGridVariantSelect;

	public CostItemGrid(UUIItem? uiItem = null)
	{
		if (uiItem != null)
		{
			CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		}
	}

	public override void Refresh(ISelectedData data, bool isSelected, int gridIndex)
	{
		RefreshBySelectedData(data);
	}

	protected override void OnStart()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		ItemGridVariantSelect = new ItemGridVariantSelect();
		ItemGridVariantSelect.CreateThenShowByActor(((UActorComponent)RootItem).GetOwner());
		Action<int, CSharpScript.Game.Module.Inventory.ItemConfig> toggleClickEvent = (int _, CSharpScript.Game.Module.Inventory.ItemConfig _) =>
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			ItemController.Instance.OpenItemTipsByItemId(ItemGridVariantSelect.GetConfigId());
			ItemGridVariantSelect.GetClickToggle().SetToggleState((EToggleState)0, false, false, false);
		};
		ItemGridVariantSelect.SetToggleClickEvent(toggleClickEvent);
		((ULGUIBehaviour)ItemGridVariantSelect.GetAddButton()).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)ItemGridVariantSelect.GetReduceButton()).RootUIComp.Get().SetUIActive(false);
		ItemGridVariantSelect.RefreshItemShowState(showState: true);
	}

	public void RefreshBySelectedData(ISelectedData data)
	{
		ItemGridVariantSelect.RefreshByItemId(data.ItemId);
		RefreshCountBySelectedData(data);
	}

	protected override void OnBeforeDestroy()
	{
		ItemGridVariantSelect?.Destroy();
	}

	public void RefreshCountBySelectedData(ISelectedData data)
	{
		int selectedCount = data.SelectedCount;
		int count = data.Count;
		string text = "Text_ItemEnoughText_Text";
		if (selectedCount < count)
		{
			text = "Text_ItemNotEnoughText_Text";
		}
		ItemGridVariantSelect.RefreshTextDownByTextId(true, text, selectedCount, count);
	}
}
