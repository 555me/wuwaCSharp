using System;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleLevelUpCostItem : GridProxyAbstract<ISelectedData>
{
	private ItemGridVariantSelect? ItemGridVariantSelect;

	private LongPressButtonItem? ItemLongPressButton;

	private LongPressButtonItem? ReduceLongPressButton;

	private readonly Action<int>? OnItemClickCallBack;

	private readonly Action<int>? OnItemReduceCallBack;

	private readonly Func<int, bool>? CanItemLongPress;

	private readonly Func<int, bool>? CanItemReduceLongPress;

	public EUiViewName? BelongView;

	private int GetConfigId()
	{
		return ItemGridVariantSelect.GetConfigId();
	}

	public override void Refresh(ISelectedData data, bool isSelected, int gridIndex)
	{
		RefreshBySelectedData(data);
	}

	public RoleLevelUpCostItem(UUIItem? uiItem = null, Action<int>? onItemClickCallBack = null, Action<int>? onItemReduceCallBack = null, Func<int, bool>? canItemLongPress = null, Func<int, bool>? canItemReduceLongPress = null, EUiViewName? belongView = null)
	{
		OnItemClickCallBack = onItemClickCallBack;
		OnItemReduceCallBack = onItemReduceCallBack;
		CanItemLongPress = canItemLongPress;
		CanItemReduceLongPress = canItemReduceLongPress;
		BelongView = belongView;
		if (uiItem != null)
		{
			CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		}
	}

	protected override void OnStart()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		ItemGridVariantSelect = new ItemGridVariantSelect(((UActorComponent)RootItem).GetOwner(), null, BelongView);
		Action<bool> pointClickAction = (bool _) =>
		{
			OnItemClickCallBack?.Invoke(GetConfigId());
		};
		Func<bool> tickConditionDelegate = () => CanItemLongPress?.Invoke(GetConfigId()) ?? false;
		ItemLongPressButton = new LongPressButtonItem(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(ItemGridVariantSelect.GetClickToggle()), LongPressButtonItem.ELongPressConfigId.LongPressOne, pointClickAction);
		ItemLongPressButton.SetTickConditionDelegate(tickConditionDelegate);
		Action<bool> pointClickAction2 = (bool _) =>
		{
			OnItemReduceCallBack?.Invoke(GetConfigId());
		};
		Func<bool> tickConditionDelegate2 = () => CanItemReduceLongPress?.Invoke(GetConfigId()) ?? false;
		ReduceLongPressButton = new LongPressButtonItem(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(ItemGridVariantSelect.GetReduceButton()), LongPressButtonItem.ELongPressConfigId.LongPressOne, pointClickAction2);
		ReduceLongPressButton.SetTickConditionDelegate(tickConditionDelegate2);
		Action<int, ItemConfig> toggleClickEvent = (int itemId, ItemConfig itemConfigId) =>
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			UUIExtendToggle? clickToggle = ItemGridVariantSelect.GetClickToggle();
			if (clickToggle != null)
			{
				clickToggle.SetToggleState((EToggleState)0, false, false, false);
			}
		};
		ItemGridVariantSelect.SetToggleClickEvent(toggleClickEvent);
		((ULGUIBehaviour)ItemGridVariantSelect.GetAddButton()).RootUIComp.Get().SetUIActive(false);
		ItemGridVariantSelect.RefreshItemShowState(showState: true);
	}

	public void RefreshBySelectedData(ISelectedData data)
	{
		ItemGridVariantSelect.RefreshByItemId(data.ItemId);
		RefreshCountBySelectedData(data);
	}

	public void RefreshCountBySelectedData(ISelectedData data)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		int selectedCount = data.SelectedCount;
		int count = data.Count;
		ItemGridVariantSelect.RefreshTextDown(showState: true, $"{selectedCount}/{count}");
		((ULGUIBehaviour)ItemGridVariantSelect.GetReduceButton()).RootUIComp.Get().SetUIActive(selectedCount > 0);
	}

	protected override void OnBeforeDestroy()
	{
		ItemLongPressButton.Clear();
		ReduceLongPressButton.Clear();
	}

	public UUIItem GetUiItemForGuide()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		ItemGridVariantSelect? itemGridVariantSelect = ItemGridVariantSelect;
		object obj;
		if (itemGridVariantSelect == null)
		{
			obj = null;
		}
		else
		{
			UUIExtendToggle? clickToggle = itemGridVariantSelect.GetClickToggle();
			obj = ((clickToggle != null) ? ((UActorComponent)clickToggle).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
		}
		return (UUIItem)((obj is UUIItem) ? obj : null);
	}
}
