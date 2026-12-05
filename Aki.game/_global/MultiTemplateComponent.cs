using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MultiTemplateComponent : IGridPreserver
{
	private readonly UUIItem? RootItem;

	private List<IMultiTemplateGridData> DataList = new List<IMultiTemplateGridData>();

	private readonly Dictionary<int, UUIItem> TemplateItems = new Dictionary<int, UUIItem>();

	private readonly Dictionary<int, List<UUIItem>> PoolItems = new Dictionary<int, List<UUIItem>>();

	private readonly Dictionary<UUIItem, ISyncGridProxy> ProxyItems = new Dictionary<UUIItem, ISyncGridProxy>();

	private readonly List<UUIItem> DisplayItems = new List<UUIItem>();

	private readonly GridAppearAnimationBase? GridsController;

	private readonly UUIInturnAnimController? AnimControllerComponent;

	public MultiTemplateComponent(UUIItem rootItem, Dictionary<int, UUIItem> templateItems)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		RootItem = rootItem;
		TemplateItems = templateItems;
		foreach (KeyValuePair<int, UUIItem> templateItem in templateItems)
		{
			PoolItems[templateItem.Key] = new List<UUIItem>();
			templateItem.Value.SetUIActive(false);
		}
		AActor owner = ((UActorComponent)rootItem).GetOwner();
		if (owner != null)
		{
			UActorComponent componentByClass = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
			AnimControllerComponent = (UUIInturnAnimController?)(object)((componentByClass is UUIInturnAnimController) ? componentByClass : null);
		}
		GridsController = new InTurnGridAppearAnimation(this);
		GridsController.RegisterAnimController();
	}

	public void RefreshByData(List<IMultiTemplateGridData> dataList, bool playGridAnim = false)
	{
		if (CheckDataListValid(dataList))
		{
			RecycleAllItems();
			DataList = new List<IMultiTemplateGridData>(dataList);
			AllocateDisplayItems();
			RefreshDirectly();
			if (playGridAnim && GridsController != null)
			{
				GridsController.PlayGridAnim(GetDisplayGridNum());
			}
		}
	}

	public bool AddItem(IMultiTemplateGridData data)
	{
		UUIItem val = AcquireItem(data);
		if (val == null)
		{
			return false;
		}
		ISyncGridProxy syncGridProxy = EnsureProxy(val, data);
		val.SetUIActive(true);
		int count = DataList.Count;
		DataList.Add(data);
		DisplayItems.Add(val);
		val.SetHierarchyIndex(count);
		syncGridProxy.GridIndex = count;
		syncGridProxy.Refresh(data.Data);
		return true;
	}

	public bool RemoveLastItem()
	{
		if (DisplayItems.Count == 0)
		{
			Log.Instance.Error((ELogModule)300, (ELogAuthor)44, "[MultiTemplateComponent] [RemoveLastItem] Display items is empty", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		int displayIndex = DisplayItems.Count - 1;
		RecycleItemByIndex(displayIndex);
		DataList.RemoveAt(DataList.Count - 1);
		DisplayItems.RemoveAt(DisplayItems.Count - 1);
		return true;
	}

	public void RefreshDirectly()
	{
		if (DisplayItems.Count != DataList.Count)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("displayItemsLength", DisplayItems.Count);
			buffer[1] = ("dataListLength", DataList.Count);
			instance.Error((ELogModule)300, (ELogAuthor)44, "[MultiTemplateComponent] [RefreshDirectly] Display items length is not equal to data list length", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		for (int i = 0; i < DataList.Count; i++)
		{
			IMultiTemplateGridData multiTemplateGridData = DataList[i];
			UUIItem val = DisplayItems[i];
			if (!ProxyItems.TryGetValue(val, out ISyncGridProxy value))
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("index", i);
				buffer2[1] = ("item", val);
				instance2.Error((ELogModule)300, (ELogAuthor)44, "[MultiTemplateComponent] [RefreshDirectly] Proxy not found for display item", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else
			{
				value.Refresh(multiTemplateGridData.Data);
			}
		}
	}

	private void AllocateDisplayItems()
	{
		for (int i = 0; i < DataList.Count; i++)
		{
			IMultiTemplateGridData data = DataList[i];
			UUIItem val = AcquireItem(data);
			if (val != null)
			{
				ISyncGridProxy syncGridProxy = EnsureProxy(val, data);
				val.SetUIActive(true);
				val.SetHierarchyIndex(i);
				syncGridProxy.GridIndex = i;
				DisplayItems.Add(val);
			}
		}
	}

	private UUIItem? AcquireItem(IMultiTemplateGridData data)
	{
		int templateIndex = data.GetTemplateIndex();
		UUIItem val = PopItemFromPool(templateIndex);
		if (val != null)
		{
			return val;
		}
		UUIItem val2 = CreateItemByTemplateIndex(templateIndex);
		if (val2 == null)
		{
			Log.Instance.Error((ELogModule)300, (ELogAuthor)44, "[MultiTemplateComponent] [AcquireItem] Failed to create item by template index", new ReadOnlySpan<(string, object)>(("templateIndex", (object)templateIndex)));
			return null;
		}
		return val2;
	}

	private ISyncGridProxy EnsureProxy(UUIItem item, IMultiTemplateGridData data)
	{
		if (!ProxyItems.TryGetValue(item, out ISyncGridProxy value))
		{
			value = data.CreateProxy();
			ProxyItems[item] = value;
			value.CreateByActor(((UActorComponent)item).GetOwner());
		}
		return value;
	}

	private UUIItem? PopItemFromPool(int templateIndex)
	{
		if (!PoolItems.TryGetValue(templateIndex, out List<UUIItem> value))
		{
			return null;
		}
		if (value.Count == 0)
		{
			return null;
		}
		UUIItem result = value[value.Count - 1];
		value.RemoveAt(value.Count - 1);
		return result;
	}

	private UUIItem? CreateItemByTemplateIndex(int templateIndex)
	{
		if (!TemplateItems.TryGetValue(templateIndex, out UUIItem value))
		{
			return null;
		}
		return LguiUtil.Instance.CopyItem(value, (USceneComponent?)(object)RootItem);
	}

	private void RecycleAllItems()
	{
		if (DisplayItems.Count != 0)
		{
			for (int i = 0; i < DisplayItems.Count; i++)
			{
				RecycleItemByIndex(i);
			}
			DisplayItems.Clear();
		}
	}

	private void RecycleItemByIndex(int displayIndex)
	{
		if (displayIndex < 0 || displayIndex >= DisplayItems.Count)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("displayIndex", displayIndex);
			buffer[1] = ("displayItemsLength", DisplayItems.Count);
			instance.Error((ELogModule)300, (ELogAuthor)44, "[MultiTemplateComponent] [RecycleItemByIndex] Display index out of range", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		UUIItem val = DisplayItems[displayIndex];
		if (val == null)
		{
			Log.Instance.Error((ELogModule)300, (ELogAuthor)44, "[MultiTemplateComponent] [RecycleItemByIndex] Item not found in display items", new ReadOnlySpan<(string, object)>(("displayIndex", (object)displayIndex)));
			return;
		}
		if (!ProxyItems.TryGetValue(val, out ISyncGridProxy value))
		{
			Log.Instance.Error((ELogModule)300, (ELogAuthor)44, "[MultiTemplateComponent] [RecycleItemByIndex] Proxy not found in proxy items", new ReadOnlySpan<(string, object)>(("displayIndex", (object)displayIndex)));
			return;
		}
		int templateIndex = DataList[displayIndex].GetTemplateIndex();
		if (!PoolItems.TryGetValue(templateIndex, out List<UUIItem> value2))
		{
			Log.Instance.Error((ELogModule)300, (ELogAuthor)44, "[MultiTemplateComponent] [RecycleItemByIndex] Template index not found in pool items", new ReadOnlySpan<(string, object)>(("templateIndex", (object)templateIndex)));
			return;
		}
		val.SetUIActive(false);
		value2.Add(val);
		value.Clear();
	}

	public bool CheckDataListValid(List<IMultiTemplateGridData> dataList)
	{
		for (int i = 0; i < dataList.Count; i++)
		{
			int templateIndex = dataList[i].GetTemplateIndex();
			if (!TemplateItems.ContainsKey(templateIndex))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("dataIndex", i);
				buffer[1] = ("templateIndex", templateIndex);
				instance.Error((ELogModule)300, (ELogAuthor)44, "[MultiTemplateComponent] [CheckDataListValid] Template index not found in template items", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
		}
		return true;
	}

	public List<UUIItem> GetDisplayItems()
	{
		return DisplayItems;
	}

	public UUIItem? GetItemByDisplayIndex(int displayIndex)
	{
		if (displayIndex < 0 || displayIndex >= DisplayItems.Count)
		{
			return null;
		}
		return DisplayItems[displayIndex];
	}

	public ISyncGridProxy? GetProxyByDisplayIndex(int displayIndex)
	{
		UUIItem val = DisplayItems[displayIndex];
		if (val == null)
		{
			return null;
		}
		if (ProxyItems.TryGetValue(val, out ISyncGridProxy value))
		{
			return value;
		}
		return null;
	}

	public int GetTemplateIndexByDisplayIndex(int displayIndex)
	{
		if (displayIndex < 0 || displayIndex >= DataList.Count)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("displayIndex", displayIndex);
			buffer[1] = ("dataListLength", DataList.Count);
			instance.Error((ELogModule)300, (ELogAuthor)44, "[MultiTemplateComponent] [GetTemplateIndexByDisplayIndex] Display index out of range", (ReadOnlySpan<(string, object)>)buffer);
			return -1;
		}
		return DataList[displayIndex].GetTemplateIndex();
	}

	public int GetDisplayGridNum()
	{
		return DisplayItems.Count;
	}

	public int GetPreservedGridNum()
	{
		return DisplayItems.Count;
	}

	public int GetDisplayGridStartIndex()
	{
		return 0;
	}

	public int GetDisplayGridEndIndex()
	{
		return GetDisplayGridNum() - 1;
	}

	public UUIItem? GetGrid(int gridIndex)
	{
		if (gridIndex < 0 || gridIndex >= DisplayItems.Count)
		{
			return null;
		}
		return DisplayItems[gridIndex];
	}

	public UUIItem? GetGridByDisplayIndex(int displayIndex)
	{
		if (displayIndex < 0 || displayIndex >= DisplayItems.Count)
		{
			return null;
		}
		return DisplayItems[displayIndex];
	}

	public float GetGridAnimationInterval()
	{
		return 0f;
	}

	public float GetGridAnimationStartTime()
	{
		return 0f;
	}

	public void NotifyAnimationStart()
	{
	}

	public void NotifyAnimationEnd()
	{
	}

	public UUIInturnAnimController? GetUiAnimController()
	{
		return AnimControllerComponent;
	}
}
