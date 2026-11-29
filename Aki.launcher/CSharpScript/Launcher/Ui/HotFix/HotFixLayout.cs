using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix;

public class HotFixLayout<TItem, TData> where TItem : class, IHotFixLayoutItem where TData : IHotFixLayoutData
{
	private UUILayoutBase? Layout;

	private AUIBaseActor? TemplateGridActor;

	private readonly List<UUIItem> GridItemList = new List<UUIItem>();

	private readonly List<TItem> ItemList = new List<TItem>();

	private List<TData> DataList = new List<TData>();

	private readonly Func<TItem>? ItemCreateFunction;

	public HotFixLayout(UUILayoutBase layout, Func<TItem> itemCreateFunction, AUIBaseActor? gridActor = null)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Layout = layout;
		((AUIBaseActor)((UActorComponent)Layout).GetOwner()).OnPreDestroyed.Add((Action<AActor>)OnDestroy);
		if (gridActor == null)
		{
			UUIItem attachUIChild = ((ULGUIBehaviour)layout).RootUIComp.Get().GetAttachUIChild(0);
			AActor obj = ((attachUIChild != null) ? ((UActorComponent)attachUIChild).GetOwner() : null);
			TemplateGridActor = (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null);
		}
		else
		{
			TemplateGridActor = gridActor;
		}
		if (TemplateGridActor != null)
		{
			ItemCreateFunction = itemCreateFunction;
			TemplateGridActor.GetUIItem().SetUIActive(false);
		}
	}

	private void OnDestroy(AActor? _)
	{
		Layout = null;
		TemplateGridActor = null;
	}

	public void LoadGrid(int length)
	{
		for (int i = GridItemList.Count; i < length; i++)
		{
			UUIItem item = CreateGrid();
			GridItemList.Add(item);
		}
	}

	public UUIItem? GetRootUiItem()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		UUILayoutBase? layout = Layout;
		Nullable val = ((layout != null) ? new Nullable(((ULGUIBehaviour)layout).RootUIComp) : ((Nullable)null));
		if (!val.HasValue)
		{
			return null;
		}
		return TWeakObjectPtr<UUIItem>.op_Implicit(val.GetValueOrDefault());
	}

	public IReadOnlyList<TData> GetDataList()
	{
		return DataList;
	}

	private UUIItem? CreateGrid()
	{
		return HotFixLguiUtils.CopyItem(TemplateGridActor.GetUIItem(), (USceneComponent?)(object)GetRootUiItem());
	}

	public UUIItem? GetGridItemByIndex(int index)
	{
		if (index < 0 || index >= GridItemList.Count)
		{
			return null;
		}
		return GridItemList[index];
	}

	public IHotFixLayoutItem? GetLayoutItemByIndex(int index)
	{
		if (index < 0 || index >= ItemList.Count)
		{
			return null;
		}
		return ItemList[index];
	}

	public IReadOnlyList<IHotFixLayoutItem> GetLayoutItemList()
	{
		return ItemList;
	}

	public void RefreshByData(IReadOnlyList<TData> dataList)
	{
		DataList = new List<TData>(dataList);
		HideChildren();
		LoadGrid(dataList.Count);
		for (int i = 0; i < dataList.Count; i++)
		{
			TData val = dataList[i];
			val.Index = i;
			TItem val3;
			if (i >= ItemList.Count)
			{
				UUIItem val2 = GridItemList[i];
				val3 = ItemCreateFunction();
				val3.SetRootActor(((UActorComponent)val2).GetOwner());
				ItemList.Add(val3);
			}
			else
			{
				val3 = ItemList[i];
			}
			val3.Refresh(val);
			val3.SetActive(active: true);
		}
	}

	public void HideChildren()
	{
		for (int i = 0; i < ItemList.Count; i++)
		{
			ItemList[i].SetActive(active: false);
		}
	}

	public void ClearChildren()
	{
		for (int i = 0; i < ItemList.Count; i++)
		{
			ItemList[i].Destroy();
		}
		ItemList.Clear();
		for (int j = 0; j < GridItemList.Count; j++)
		{
			AActor owner = ((UActorComponent)GridItemList[j]).GetOwner();
			if (owner != null && ((UnrealObject)owner).IsValid())
			{
				owner.K2_DestroyActor();
			}
		}
		GridItemList.Clear();
	}
}
