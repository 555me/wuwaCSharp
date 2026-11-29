using System;
using System.Collections.Generic;
using Aki.Game.Module.MechaSystem.View;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MechaPartPaintFilter : UiPanelBase
{
	private enum EComponent
	{
		FilterToggle,
		SelectText,
		SortToggle,
		OptionScrollView,
		OptionItem
	}

	private GenericScrollViewNew<MechaPartPaintFilterItem, MechaPartPaintFilterItemData>? OptionScrollView;

	private readonly List<MechaPartPaintFilterItemData> OptionDataList = new List<MechaPartPaintFilterItemData>();

	private readonly HashSet<int> SelectedTypeIds = new HashSet<int>();

	private Action<List<EMechaPartType>>? SelectionChangeCallback;

	private Action? UnsupportedCallback;

	private int SingleSelectTypeId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIExtendToggle)),
			(3, typeof(UUIScrollViewWithScrollbarComponent)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		Func<MechaPartPaintFilterItem> gridProxyCreateFunction = CreateOptionItem;
		UUIItem? item = GetItem(4);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		OptionScrollView = new GenericScrollViewNew<MechaPartPaintFilterItem, MechaPartPaintFilterItemData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnFilterToggleStateChange);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FMulticastScriptDelegate)extendToggle.OnStateChange).Clear();
		}
		OptionScrollView = null;
		OptionDataList.Clear();
		SelectedTypeIds.Clear();
		SingleSelectTypeId = 0;
		SelectionChangeCallback = null;
		UnsupportedCallback = null;
	}

	public void SetSelectionChangeCallback(Action<List<EMechaPartType>> callback)
	{
		SelectionChangeCallback = callback;
	}

	public void SetUnsupportedCallback(Action callback)
	{
		UnsupportedCallback = callback;
	}

	public void RefreshByData(MechaPartRootViewModel viewModel, int singleSelectPartTypeId)
	{
		OptionDataList.Clear();
		OptionDataList.Add(new MechaPartPaintFilterItemData
		{
			PartTypeId = 0,
			Selectable = HasSelectablePartType(viewModel)
		});
		for (int i = 1; i <= 5; i++)
		{
			if (MechaSystemConfig.Instance.GetPartTypeConfig(i).HasValue)
			{
				OptionDataList.Add(new MechaPartPaintFilterItemData
				{
					PartTypeId = i,
					Selectable = viewModel.CanPaintPartType((EMechaPartType)i)
				});
			}
		}
		SetSingleSelectType(singleSelectPartTypeId);
		SetOptionListExpanded(isExpanded: false);
	}

	public void SetSingleSelectType(int partTypeId)
	{
		SelectedTypeIds.Clear();
		SingleSelectTypeId = 0;
		if (IsSelectableOption(partTypeId))
		{
			SingleSelectTypeId = partTypeId;
			SelectedTypeIds.Add(partTypeId);
		}
		RefreshOptionList();
	}

	private bool IsSelectableOption(int partTypeId)
	{
		for (int i = 0; i < OptionDataList.Count; i++)
		{
			if (OptionDataList[i].PartTypeId == partTypeId)
			{
				return OptionDataList[i].Selectable;
			}
		}
		return false;
	}

	public void SetOptionListExpanded(bool isExpanded)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isExpanded ? 1 : 0), false, false, false);
		}
		RefreshOptionVisible(isExpanded);
	}

	private static bool HasSelectablePartType(MechaPartRootViewModel viewModel)
	{
		for (int i = 1; i <= 5; i++)
		{
			if (viewModel.CanPaintPartType((EMechaPartType)i))
			{
				return true;
			}
		}
		return false;
	}

	private void OnFilterToggleStateChange(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		RefreshOptionVisible((int)state == 1);
	}

	private void RefreshOptionVisible(bool isVisible)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		if (scrollViewWithScrollbar != null)
		{
			UUIItem val = ((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(isVisible);
			}
		}
	}

	private void OnOptionToggle(int partTypeId, bool isChecked)
	{
		if (partTypeId == 0)
		{
			SelectedTypeIds.Clear();
			if (isChecked)
			{
				for (int i = 0; i < OptionDataList.Count; i++)
				{
					MechaPartPaintFilterItemData mechaPartPaintFilterItemData = OptionDataList[i];
					if (mechaPartPaintFilterItemData.PartTypeId != 0 && mechaPartPaintFilterItemData.Selectable)
					{
						SelectedTypeIds.Add(mechaPartPaintFilterItemData.PartTypeId);
					}
				}
			}
			else if (SingleSelectTypeId != 0)
			{
				SelectedTypeIds.Add(SingleSelectTypeId);
			}
		}
		else if (isChecked)
		{
			SelectedTypeIds.Add(partTypeId);
		}
		else
		{
			if (SelectedTypeIds.Count <= 1)
			{
				RefreshOptionList();
				return;
			}
			SelectedTypeIds.Remove(partTypeId);
		}
		if (SelectedTypeIds.Count == 1)
		{
			foreach (int selectedTypeId in SelectedTypeIds)
			{
				SingleSelectTypeId = selectedTypeId;
			}
		}
		RefreshOptionList();
		List<EMechaPartType> list = new List<EMechaPartType>(SelectedTypeIds.Count);
		foreach (int selectedTypeId2 in SelectedTypeIds)
		{
			list.Add((EMechaPartType)selectedTypeId2);
		}
		SelectionChangeCallback?.Invoke(list);
	}

	private void RefreshOptionList()
	{
		MechaPartPaintFilterItemData selectAllOption = GetSelectAllOption();
		bool flag = SelectedTypeIds.Count > 1;
		bool flag2 = false;
		bool flag3 = true;
		for (int i = 0; i < OptionDataList.Count; i++)
		{
			MechaPartPaintFilterItemData mechaPartPaintFilterItemData = OptionDataList[i];
			if (mechaPartPaintFilterItemData.PartTypeId != 0)
			{
				mechaPartPaintFilterItemData.IsSelected = SelectedTypeIds.Contains(mechaPartPaintFilterItemData.PartTypeId);
				mechaPartPaintFilterItemData.CanDeselect = !mechaPartPaintFilterItemData.IsSelected | flag;
				if (mechaPartPaintFilterItemData.Selectable)
				{
					flag2 = true;
					flag3 &= mechaPartPaintFilterItemData.IsSelected;
				}
			}
		}
		if (selectAllOption != null)
		{
			selectAllOption.IsSelected = flag2 & flag3;
			selectAllOption.CanDeselect = true;
		}
		OptionScrollView?.RefreshByData(OptionDataList);
	}

	private MechaPartPaintFilterItemData? GetSelectAllOption()
	{
		for (int i = 0; i < OptionDataList.Count; i++)
		{
			if (OptionDataList[i].PartTypeId == 0)
			{
				return OptionDataList[i];
			}
		}
		return null;
	}

	private MechaPartPaintFilterItem CreateOptionItem()
	{
		MechaPartPaintFilterItem mechaPartPaintFilterItem = new MechaPartPaintFilterItem();
		mechaPartPaintFilterItem.SetToggleCallback(OnOptionToggle);
		mechaPartPaintFilterItem.SetUnsupportedCallback(OnOptionUnsupported);
		return mechaPartPaintFilterItem;
	}

	private void OnOptionUnsupported()
	{
		UnsupportedCallback?.Invoke();
	}
}
