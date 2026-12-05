using CSharpScript.Game.Module.Common.MediumItemGrid;

public class DangoAbyssSelectableComponent<T> : SelectableComponent<T> where T : ItemDataBase
{
	private readonly bool StateForEquip = true;

	public DangoAbyssSelectableComponent(bool stateForEquip)
	{
		StateForEquip = stateForEquip;
	}

	protected override DangoAbyssItemPropMediumItemGrid InitItem()
	{
		DangoAbyssItemPropMediumItemGrid dangoAbyssItemPropMediumItemGrid = new DangoAbyssItemPropMediumItemGrid();
		dangoAbyssItemPropMediumItemGrid.StateForEquip = StateForEquip;
		dangoAbyssItemPropMediumItemGrid.BindReduceLongPress((bool _1, MediumItemGrid _2, object _3) =>
		{
			ReduceFunction(_1, _2, _3);
		});
		dangoAbyssItemPropMediumItemGrid.BindLongPress(LongPressButtonItem.ELongPressConfigId.LongPressOne, (bool _1, ItemGridBase _2, object? _3) =>
		{
			AddFunction(_1, _2, _3);
		}, CanItemLongPress);
		dangoAbyssItemPropMediumItemGrid.BindOnCanExecuteChange(OnCanExecuteChange);
		return dangoAbyssItemPropMediumItemGrid;
	}

	protected override bool CanAddMaterial(SelectablePropData propData, bool isShowTip = false)
	{
		AbyssPluginItemInfo pluginItemInfoById = DangoAbyssModel.Instance.GetPluginItemInfoById(propData.IncId);
		if (pluginItemInfoById.GetIsLock() && !StateForEquip)
		{
			if (isShowTip)
			{
				ScrollingTipsController.Instance.ShowTipsById("WeaponLockTipsText");
			}
			return false;
		}
		if (!pluginItemInfoById.GetCanRecovery() && !StateForEquip)
		{
			if (isShowTip)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("EquipLockTipsText");
			}
			return false;
		}
		ISelectedData selectedData = GetSelectedData(propData);
		if (selectedData != null)
		{
			_ = selectedData.SelectedCount;
			if (selectedData.SelectedCount == propData.Count)
			{
				return false;
			}
		}
		if (selectedData == null && SelectedDataList.Count >= MaxSize && !Data.IsSingleSelected)
		{
			if (isShowTip)
			{
				ScrollingTipsController.Instance.ShowTipsById("WeaponFullMaterialText");
			}
			return false;
		}
		if (Data.CheckIfCanAddFunction != null && !Data.CheckIfCanAddFunction(SelectedDataList, propData.IncId, propData.ItemId, 1))
		{
			return false;
		}
		return true;
	}

	public void RemoveAndRefresh(int uniqueId)
	{
		int loopScrollViewIndex = GetLoopScrollViewIndex(uniqueId, -1);
		AbyssPluginItemInfo pluginItemInfoById = DangoAbyssModel.Instance.GetPluginItemInfoById(uniqueId);
		if (loopScrollViewIndex >= 0 && pluginItemInfoById != null)
		{
			if (pluginItemInfoById.GetIsLock())
			{
				RemoveSelectedDataByIncId(uniqueId);
			}
			RefreshAllByDisplay();
			UpdateChangeItemSelectList();
		}
	}
}
