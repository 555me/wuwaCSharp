using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using UnrealEngine;

public class HandBookCommonTypeItem : GridProxyAbstract<HandBookCommonItemData[]>
{
	protected HandBookCommonItemData[] HandBookCommonItemDataList;

	protected List<HandBookCommonItem> HandBookCommonItemList;

	private GenericLayoutNew<HandBookCommonItem>? GridLayout;

	private THandBookToggleFunction? OnToggleCallback;

	private int GirdIndex;

	public void Initialize(UUIItem? uiItem = null)
	{
		if (uiItem != null)
		{
			CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIGridLayout))
		};
	}

	public void InitGridLayout()
	{
		if (GridLayout != null)
		{
			GridLayout.ClearChildren();
			GridLayout = null;
		}
		HandBookCommonItemList = new List<HandBookCommonItem>();
		GridLayout = new GenericLayoutNew<HandBookCommonItem>((UUILayoutBase)(object)GetGridLayout(1), InitHandBookCommonItem);
		GridLayout.RebuildLayoutByDataNew(HandBookCommonItemDataList);
	}

	public void InitTitle()
	{
		if (HandBookCommonItemDataList.Length != 0)
		{
			GetText(0).SetText(HandBookCommonItemDataList[0].Title, true);
		}
	}

	private ILayoutItem<HandBookCommonItem> InitHandBookCommonItem(object handBookCommonItemData, UUIItem uiItem, int index)
	{
		HandBookCommonItem handBookCommonItem = new HandBookCommonItem();
		handBookCommonItem.Initialize(((UActorComponent)uiItem).GetOwner());
		handBookCommonItem.Refresh((HandBookCommonItemData)handBookCommonItemData, isSelected: false, 0);
		handBookCommonItem.BindOnExtendToggleStateChanged(OnToggleClick);
		HandBookCommonItemList.Add(handBookCommonItem);
		return new LayoutItem<HandBookCommonItem>
		{
			Key = index,
			Value = handBookCommonItem
		};
	}

	public HandBookCommonItem? SetToggleChecked()
	{
		if (HandBookCommonItemList.Count > 0)
		{
			HandBookCommonItem handBookCommonItem = HandBookCommonItemList[0];
			handBookCommonItem.SetSelected(bSelected: true);
			handBookCommonItem.OnSelected(fireEvent: true);
			return handBookCommonItem;
		}
		return null;
	}

	public void ResetAllToggleState()
	{
		int count = HandBookCommonItemList.Count;
		for (int i = 0; i < count; i++)
		{
			HandBookCommonItemList[i].SetSelected(bSelected: false);
		}
	}

	protected void OnToggleClick(MediumItemGridExtendCallback callbackParameter)
	{
		HandBookCommonItemData handBookCommonItemData = callbackParameter.Data as HandBookCommonItemData;
		if (OnToggleCallback != null)
		{
			ItemGridBase mediumItemGrid = callbackParameter.MediumItemGrid;
			OnToggleCallback(handBookCommonItemData, mediumItemGrid);
		}
	}

	public override void Refresh(HandBookCommonItemData[] dataList, bool isSelected, int gridIndex)
	{
		GirdIndex = gridIndex;
		HandBookCommonItemDataList = dataList;
		InitGridLayout();
		InitTitle();
	}

	public int GetGirdIndex()
	{
		return GirdIndex;
	}

	public List<HandBookCommonItem> GetHandBookCommonItemList()
	{
		return HandBookCommonItemList;
	}

	public void BindToggleCallback(THandBookToggleFunction toggleFunction)
	{
		OnToggleCallback = toggleFunction;
	}

	protected override void OnBeforeDestroy()
	{
		if (GridLayout != null)
		{
			GridLayout.ClearChildren();
			GridLayout = null;
		}
	}
}
