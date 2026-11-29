using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CommonItemSelectView<T> : UiPanelBase where T : ItemDataBase
{
	private enum EComponent
	{
		LoopScrooller,
		LoopItem,
		FilterItem,
		EmptyItem
	}

	private SelectableComponent<T>? SelectableComponent;

	public CommonItemSelectView(UUIItem? commonItemActor = null)
	{
		if (commonItemActor != null)
		{
			CreateThenShowByActor(((UActorComponent)commonItemActor).GetOwner());
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	private void RefreshEmptyItem(List<T> itemDataBaseList)
	{
		GetItem(3).SetUIActive(itemDataBaseList == null || itemDataBaseList.Count <= 0);
	}

	public void UpdateSelectableComponent(ESelectableComponentType selectableComponentType, List<T> itemDataBaseList, List<ISelectedData> selectedDataList, SelectableComponentData data, CommonIntensifyPropExpData? expData = null)
	{
		if (SelectableComponent == null)
		{
			if (selectableComponentType == ESelectableComponentType.Normal)
			{
				SelectableComponent = new SelectableComponent<T>();
			}
			else
			{
				SelectableComponent = new VisionRecoverySelectableComponent<T>();
			}
			SelectableComponent.InitLoopScroller(GetLoopScrollViewComponent(0), GetItem(1), data);
		}
		SetMaxSize(data.MaxSelectedGridNum);
		SetOnlyGold(data.OnlyGold);
		RefreshEmptyItem(itemDataBaseList);
		SelectableComponent.UpdateComponent(itemDataBaseList, selectedDataList, expData);
	}

	public List<ISelectedData> GetCurrentSelectedData()
	{
		return SelectableComponent.GetCurrentSelectedData();
	}

	public void UpdateByDataList(List<T> itemDataBaseList)
	{
		SelectableComponent.UpdateDataList(itemDataBaseList);
		RefreshEmptyItem(itemDataBaseList);
	}

	public void RefreshPartByIndex(int index)
	{
		SelectableComponent.RefreshPartByIndex(index);
	}

	public void UpdateChangeItemSelectList()
	{
		SelectableComponent.UpdateChangeItemSelectList();
	}

	public void SetMaxSize(int maxSize)
	{
		SelectableComponent.SetMaxSize(maxSize);
	}

	public void SetOnlyGold(bool onlyGold)
	{
		SelectableComponent.SetOnlyGold(onlyGold);
	}

	protected override void OnBeforeDestroy()
	{
		SelectableComponent?.Destroy();
	}
}
