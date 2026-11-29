using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class VisionRecoverySelectableComponent<T> : SelectableComponent<T> where T : ItemDataBase
{
	protected override SelectablePropMediumItemGrid InitItem()
	{
		SelectablePropVisionRecoveryItemGrid selectablePropVisionRecoveryItemGrid = new SelectablePropVisionRecoveryItemGrid();
		selectablePropVisionRecoveryItemGrid.BindLongPress(LongPressButtonItem.ELongPressConfigId.LongPressOne, (bool _1, ItemGridBase _2, object? _3) =>
		{
			if (!TryOpenStackCountPopup(_1, _2, _3))
			{
				AddFunction(_1, _2, _3);
			}
		}, CanItemLongPress);
		selectablePropVisionRecoveryItemGrid.BindReduceLongPress((bool _1, MediumItemGrid _2, object _3) =>
		{
			if (!TryClearStackSelection(_1, _2, _3))
			{
				ReduceFunction(_1, _2, _3);
			}
		});
		selectablePropVisionRecoveryItemGrid.BindAfterApply(OnAfterApplyMediumItemGrid);
		selectablePropVisionRecoveryItemGrid.BindOnCanExecuteChange(OnRecoveryCanExecuteChange);
		return selectablePropVisionRecoveryItemGrid;
	}

	private bool OnRecoveryCanExecuteChange(object? data, bool isForceSelected, EToggleState state)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (data is SelectablePropData selectablePropData && GetStackItemData(selectablePropData.IncId) != null)
		{
			return false;
		}
		return OnCanExecuteChange(data, isForceSelected, state);
	}

	protected override bool CanAddMaterial(SelectablePropData propData, bool isShowTip = false)
	{
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(propData.IncId);
		if (phantomBattleData == null)
		{
			return false;
		}
		if (phantomBattleData.GetPhantomLevel() > 0 || phantomBattleData.GetExp() > 0)
		{
			if (isShowTip)
			{
				ScrollingTipsController.Instance.ShowTipsById("Text_EchoFull_Text");
			}
			return false;
		}
		if (propData.GetIsLock())
		{
			if (isShowTip)
			{
				ScrollingTipsController.Instance.ShowTipsById("WeaponLockTipsText");
			}
			return false;
		}
		if (propData.OnlyGold && phantomBattleData.GetQuality() < 5)
		{
			if (isShowTip)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("DirectionalFusion_OnlyGold");
			}
			return false;
		}
		ISelectedData selectedData = GetSelectedData(propData);
		if (GetStackItemData(propData.IncId) != null)
		{
			if (selectedData != null && selectedData.SelectedCount > 0)
			{
				return true;
			}
			if (PhantomStackUtil.GetSelectedUnitCount(SelectedDataList) >= MaxSize)
			{
				if (isShowTip)
				{
					ScrollingTipsController.Instance.ShowTipsById("Text_EchoLimit_Text");
				}
				return false;
			}
			return true;
		}
		if (selectedData != null && selectedData.SelectedCount > 0 && selectedData.SelectedCount == propData.Count)
		{
			return false;
		}
		if (selectedData == null && PhantomStackUtil.GetSelectedUnitCount(SelectedDataList) >= MaxSize)
		{
			if (isShowTip)
			{
				ScrollingTipsController.Instance.ShowTipsById("Text_EchoLimit_Text");
			}
			return false;
		}
		if (Data.CheckIfCanAddFunction != null && !Data.CheckIfCanAddFunction(SelectedDataList, propData.IncId, propData.ItemId, 1))
		{
			return false;
		}
		return true;
	}

	private bool TryClearStackSelection(bool isShortPress, ItemGridBase itemGrid, object? data)
	{
		if (!(data is SelectablePropData selectablePropData))
		{
			return false;
		}
		if (GetStackItemData(selectablePropData.IncId) == null)
		{
			return false;
		}
		if (!isShortPress)
		{
			return true;
		}
		MoveSelectFrameTo(selectablePropData);
		SetStackSelectedCount(selectablePropData, itemGrid, 0);
		return true;
	}

	private bool TryOpenStackCountPopup(bool isShortPress, ItemGridBase itemGrid, object? data)
	{
		SelectablePropData propData = data as SelectablePropData;
		if (propData == null)
		{
			return false;
		}
		PhantomItemData stackItemData = GetStackItemData(propData.IncId);
		if (stackItemData == null)
		{
			return false;
		}
		if (!isShortPress)
		{
			return true;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.PhantomStackCountPopupView))
		{
			return true;
		}
		EventSystem.Instance.Emit(EEventName.OnSelectItemAdd, propData.ItemId, propData.IncId);
		if (!CanAddMaterial(propData, isShowTip: true))
		{
			return true;
		}
		MoveSelectFrameTo(propData);
		int num = GetSelectedData(propData)?.SelectedCount ?? 0;
		int num2 = MaxSize - (PhantomStackUtil.GetSelectedUnitCount(SelectedDataList) - num);
		int num3 = ((stackItemData.GetStackCount() < num2) ? stackItemData.GetStackCount() : num2);
		if (num3 <= 0)
		{
			return true;
		}
		UiManager.Instance.OpenView(EUiViewName.PhantomStackCountPopupView, new PhantomStackCountPopupData
		{
			IncId = propData.IncId,
			MaxCount = num3,
			MinCount = 0,
			InitCount = ((num <= 0) ? 1 : num),
			OnConfirm = (int count) =>
			{
				SetStackSelectedCount(propData, itemGrid, count);
			}
		});
		return true;
	}

	private void SetStackSelectedCount(SelectablePropData propData, ItemGridBase itemGrid, int count)
	{
		ISelectedData selectedData = GetSelectedData(propData);
		if (count <= 0)
		{
			if (selectedData != null)
			{
				RemoveSelectedDataByIncId(propData.IncId);
			}
			propData.SelectedCount = 0;
		}
		else if (selectedData == null)
		{
			propData.SelectedCount = count;
			SelectedDataList.Add(propData);
		}
		else
		{
			selectedData.SelectedCount = count;
			propData.SelectedCount = count;
		}
		UpdateChangeItemSelectList();
		EventSystem.Instance.Emit(EEventName.OnSelectItemAdd, propData.ItemId, propData.IncId);
		if (itemGrid is SelectablePropMediumItemGrid selectablePropMediumItemGrid)
		{
			selectablePropMediumItemGrid.RefreshUi(propData);
			RefreshSelectFrame(selectablePropMediumItemGrid, count > 0);
		}
	}

	private PhantomItemData? GetStackItemData(int incId)
	{
		PhantomItemData phantomItemData = InventoryModel.Instance.GetPhantomItemData(incId);
		if (phantomItemData == null || !phantomItemData.IsStack())
		{
			return null;
		}
		return phantomItemData;
	}
}
