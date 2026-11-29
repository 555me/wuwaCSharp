using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using FilterDefine;
using UnrealEngine;

public class SelectGroup : GridProxyAbstract<InventoryDefine.ISelectGroupData>
{
	private enum ECompDefine
	{
		Title,
		SelectAllToggleRootItem,
		SelectAllToggle,
		Layout,
		FilterItem
	}

	private InventoryDefine.ISelectGroupData? Data;

	private GenericLayout<SelectItem, InventoryDefine.ISelectItemData>? Layout;

	private readonly Dictionary<int, int> SelectValueMap = new Dictionary<int, int>();

	private List<InventoryDefine.ISelectItemData> ItemDataList = new List<InventoryDefine.ISelectItemData>();

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUILayoutBase));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action<EToggleState>(OnClickedAll));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUILayoutBase? layoutBase = GetLayoutBase(3);
		Func<SelectItem> gridProxyCreateFunction = InitSelectItem;
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		Layout = new GenericLayout<SelectItem, InventoryDefine.ISelectItemData>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private SelectItem InitSelectItem()
	{
		return new SelectItem
		{
			CallbackClickItem = OnClickedItem,
			CallbackGetState = GetSelectState
		};
	}

	public override void Refresh(InventoryDefine.ISelectGroupData data, bool isSelected, int gridIndex)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		InitAllData();
		int filterRuleId = Data.FilterRuleId;
		Nullable filterRuleConfig = FilterConfig.Instance.GetFilterRuleConfig(filterRuleId);
		UUIText? text = GetText(0);
		FilterRule value = filterRuleConfig.Value;
		text.ShowTextNew(value.Title);
		Nullable filterConfig = FilterConfig.Instance.GetFilterConfig(data.FilterId);
		UUIItem? item = GetItem(1);
		Filter value2 = filterConfig.Value;
		item.SetUIActive(value2.IsSupportSelectAll);
		RefreshToggleAll();
		Layout.RefreshByData(ItemDataList);
	}

	private void InitAllData()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		List<InventoryDefine.ISelectItemData> list = new List<InventoryDefine.ISelectItemData>();
		InventoryDefine.ISelectGroupData data = Data;
		Nullable filterConfig = FilterConfig.Instance.GetFilterConfig(data.FilterId);
		Nullable filterRuleConfig = FilterConfig.Instance.GetFilterRuleConfig(data.FilterRuleId);
		FilterRule value = filterRuleConfig.Value;
		int[] array = value.IdList();
		value = filterRuleConfig.Value;
		int filterType = value.FilterType;
		Func<int[], FilterItemData[]> filterDataFuncByFilterType = FilterModel.Instance.GetFilterDataFuncByFilterType((FilterDefine.EFilterType)filterType);
		int[] array2 = array;
		foreach (int num in array2)
		{
			FilterItemData filterItemData = filterDataFuncByFilterType(new int[1] { num })[0];
			InventoryDefine.SelectItemData selectItemData = new InventoryDefine.SelectItemData
			{
				FilterId = data.FilterId,
				FilterRuleId = data.FilterRuleId,
				Value = num,
				Name = filterItemData.Content,
				IconPath = filterItemData.GetIconPath()
			};
			Filter value2 = filterConfig.Value;
			selectItemData.IsShowIcon = value2.IsShowIcon;
			value = filterRuleConfig.Value;
			selectItemData.NeedChangeColor = value.NeedChangeColor;
			InventoryDefine.SelectItemData item = selectItemData;
			if (Array.IndexOf(data.ValueList, num) >= 0 && !SelectValueMap.ContainsKey(num))
			{
				SelectValueMap.Add(num, num);
			}
			list.Add(item);
		}
		ItemDataList = list;
	}

	public void RefreshToggleAll()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		int filterId = Data.FilterId;
		Filter value = FilterConfig.Instance.GetFilterConfig(filterId).Value;
		if (value.IsSupportSelectAll)
		{
			EToggleState val = (EToggleState)((SelectValueMap.Count == ItemDataList.Count) ? 1 : 0);
			GetExtendToggle(2).SetToggleState(val, false, false, false);
		}
	}

	public void RefreshGroupItem()
	{
		foreach (KeyValuePair<object, SelectItem> item in Layout.GetLayoutItemMap())
		{
			item.Value.RefreshToggleState();
		}
	}

	public void ResetSelect()
	{
		SelectValueMap.Clear();
		foreach (KeyValuePair<object, SelectItem> item in Layout.GetLayoutItemMap())
		{
			item.Value.RefreshToggleState();
		}
		RefreshToggleAll();
	}

	public bool GetSelectState(int value)
	{
		return SelectValueMap.ContainsKey(value);
	}

	public int[] GetSelectValueList()
	{
		int[] array = new int[SelectValueMap.Count];
		int num = 0;
		foreach (int value in SelectValueMap.Values)
		{
			array[num++] = value;
		}
		return array;
	}

	private void OnClickedAll(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 1)
		{
			foreach (int key in Layout.GetLayoutItemMap().Keys)
			{
				if (!SelectValueMap.ContainsKey(key))
				{
					SelectValueMap.Add(key, key);
				}
			}
		}
		else if ((int)state == 0)
		{
			ResetSelect();
		}
		RefreshGroupItem();
	}

	private void OnClickedItem(EToggleState state, int value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			if (!SelectValueMap.ContainsKey(value))
			{
				SelectValueMap.Add(value, value);
			}
		}
		else
		{
			SelectValueMap.Remove(value);
		}
		RefreshToggleAll();
	}

	public override object GetKey(InventoryDefine.ISelectGroupData data, int displayIndex)
	{
		return Data.FilterRuleId;
	}

	public int GetRuleId()
	{
		return Data.FilterRuleId;
	}
}
