using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Compose.View;

public class ComposeCarryOnMultiTemplatePanel
{
	public Action<MediumItemGridExtendCallback>? OnItemClick;

	private MultiTemplateScrollView? ScrollView;

	private List<IMultiTemplateGridData> DataList = new List<IMultiTemplateGridData>();

	private int SelectedGridIndex = -1;

	public ComposeCarryOnMultiTemplatePanel(UUIMultiTemplateScrollViewComponent scrollViewComponent)
	{
		ScrollView = new MultiTemplateScrollView(scrollViewComponent);
	}

	public void RefreshByData(List<IBaseItemData> itemList, bool scrollToTop = true)
	{
		SelectedGridIndex = -1;
		DataList = BuildSingleGroupDataList(itemList);
		DoRefresh(scrollToTop);
	}

	public void RefreshByExchangeData(List<IExchangeData> exchangeList, bool scrollToTop = true, bool useExternalSort = false)
	{
		SelectedGridIndex = -1;
		DataList = BuildExchangeDataList(exchangeList, useExternalSort);
		DoRefresh(scrollToTop);
	}

	private void DoRefresh(bool scrollToTop)
	{
		MultiTemplateScrollViewRefreshContext multiTemplateScrollViewRefreshContext = new MultiTemplateScrollViewRefreshContext(DataList);
		if (scrollToTop)
		{
			multiTemplateScrollViewRefreshContext.ScrollToGridIndex = 0;
		}
		multiTemplateScrollViewRefreshContext.PlayGridAnim = true;
		ScrollView?.RefreshByData(multiTemplateScrollViewRefreshContext);
	}

	private List<IMultiTemplateGridData> BuildSingleGroupDataList(List<IBaseItemData> itemList)
	{
		List<IMultiTemplateGridData> list = new List<IMultiTemplateGridData>();
		foreach (IBaseItemData item in itemList)
		{
			ComposeItemGridTemplateData composeItemGridTemplateData = new ComposeItemGridTemplateData();
			composeItemGridTemplateData.Data = new ComposeItemGridData
			{
				ItemData = item,
				OnToggleStateChanged = OnItemToggleStateChanged,
				IsSelectedProvider = IsGridSelected
			};
			list.Add(composeItemGridTemplateData);
		}
		return list;
	}

	private List<IMultiTemplateGridData> BuildExchangeDataList(List<IExchangeData> exchangeList, bool useExternalSort = false)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		List<IMultiTemplateGridData> list = new List<IMultiTemplateGridData>();
		Dictionary<int, List<IExchangeData>> dictionary = new Dictionary<int, List<IExchangeData>>();
		foreach (IExchangeData exchange in exchangeList)
		{
			if (!exchange.IsSingleDirection || exchange.ConfigId == exchange.ExchangeTarget)
			{
				if (!dictionary.TryGetValue(exchange.ExchangeTypeId, out var value))
				{
					value = new List<IExchangeData>();
					dictionary[exchange.ExchangeTypeId] = value;
				}
				value.Add(exchange);
			}
		}
		IReadOnlyList<ExchangeType> exchangeTypeList = ComposeConfig.Instance.GetExchangeTypeList();
		if (exchangeTypeList == null)
		{
			return list;
		}
		List<(string, List<IBaseItemData>)> list2 = new List<(string, List<IBaseItemData>)>();
		foreach (ExchangeType item2 in exchangeTypeList)
		{
			ExchangeType current2 = item2;
			if (dictionary.TryGetValue(current2.Id, out var value2))
			{
				List<IBaseItemData> list3 = value2.ConvertAll((Converter<IExchangeData, IBaseItemData>)((IExchangeData data) => data));
				List<IBaseItemData> item = (useExternalSort ? list3 : SortItemList(list3));
				list2.Add((current2.Desc ?? "", item));
			}
		}
		NoLinq.SortStable<(string, List<IBaseItemData>)>(list2, (Comparison<(string, List<IBaseItemData>)>)(((string title, List<IBaseItemData> items) left, (string title, List<IBaseItemData> items) right) => left.items.Count.CompareTo(right.items.Count)));
		foreach (var item3 in list2)
		{
			if (item3.Item2.Count <= 0)
			{
				continue;
			}
			ComposeGroupTitleData composeGroupTitleData = new ComposeGroupTitleData();
			composeGroupTitleData.Data = new ComposeGroupTitleData_Data
			{
				TitleTextId = item3.Item1,
				TitleParam = item3.Item2.Count.ToString(),
				IsEmpty = false
			};
			list.Add(composeGroupTitleData);
			foreach (IBaseItemData item4 in item3.Item2)
			{
				ComposeItemGridTemplateData composeItemGridTemplateData = new ComposeItemGridTemplateData();
				composeItemGridTemplateData.Data = new ComposeItemGridData
				{
					ItemData = item4,
					OnToggleStateChanged = OnItemToggleStateChanged,
					IsSelectedProvider = IsGridSelected
				};
				list.Add(composeItemGridTemplateData);
			}
		}
		return list;
	}

	private bool IsGridSelected(int gridIndex)
	{
		if (gridIndex >= 0)
		{
			return gridIndex == SelectedGridIndex;
		}
		return false;
	}

	private List<IBaseItemData> SortItemList(List<IBaseItemData> itemList)
	{
		itemList.Sort((IBaseItemData a, IBaseItemData b) =>
		{
			bool flag = CanComposeOrOwned(a);
			bool flag2 = CanComposeOrOwned(b);
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			if (a.Quality != b.Quality)
			{
				return a.Quality - b.Quality;
			}
			int sortId = GetSortId(a);
			int sortId2 = GetSortId(b);
			return (sortId != sortId2) ? (sortId2 - sortId) : 0;
		});
		return itemList;
	}

	private bool CanComposeOrOwned(IBaseItemData data)
	{
		if (data.IsUnlock <= 0)
		{
			return false;
		}
		return data.MainType switch
		{
			EComposeListType.Exchange => ComposeController.Instance.CheckCanExchange(data.ConfigId), 
			EComposeListType.Collect => ComposeController.Instance.CheckCanCollect(data.ConfigId), 
			_ => false, 
		};
	}

	private int GetSortId(IBaseItemData data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (data.MainType == EComposeListType.Exchange)
		{
			return data.ConfigId;
		}
		Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(data.ConfigId);
		if (!synthesisFormulaById.HasValue)
		{
			return 0;
		}
		SynthesisFormula valueOrDefault = synthesisFormulaById.GetValueOrDefault();
		return valueOrDefault.SortId;
	}

	private void OnItemToggleStateChanged(MediumItemGridExtendCallback callbackParameter)
	{
		OnItemClick?.Invoke(callbackParameter);
	}

	public void SelectGridProxy(int gridIndex, bool fireEvent = false)
	{
		if (gridIndex >= 0 && gridIndex < DataList.Count && DataList[gridIndex].GetTemplateIndex() == 1)
		{
			DeselectCurrentGridProxy();
			SelectedGridIndex = gridIndex;
			(ScrollView?.GetProxyByGridIndex(gridIndex) as ComposeItemGridProxy)?.SetSelected(selected: true);
		}
	}

	public void DeselectCurrentGridProxy(bool fireEvent = false)
	{
		if (SelectedGridIndex >= 0)
		{
			_ = SelectedGridIndex;
			(ScrollView?.GetProxyByGridIndex(SelectedGridIndex) as ComposeItemGridProxy)?.SetSelected(selected: false);
			SelectedGridIndex = -1;
		}
	}

	public void RefreshGridProxy(int gridIndex)
	{
		if (gridIndex >= 0 && gridIndex < DataList.Count)
		{
			ScrollView?.RefreshProxyByData(gridIndex, DataList[gridIndex]);
		}
	}

	public void ScrollToGridIndex(int gridIndex)
	{
		if (gridIndex >= 0 && gridIndex < DataList.Count)
		{
			MultiTemplateScrollViewRefreshContext multiTemplateScrollViewRefreshContext = new MultiTemplateScrollViewRefreshContext(DataList);
			multiTemplateScrollViewRefreshContext.ScrollToGridIndex = gridIndex;
			ScrollView?.RefreshByData(multiTemplateScrollViewRefreshContext);
		}
	}

	public int GetScrollAnchorGridIndex(int itemGridIndex)
	{
		if (itemGridIndex <= 0 || itemGridIndex >= DataList.Count)
		{
			return itemGridIndex;
		}
		if (DataList[itemGridIndex - 1].GetTemplateIndex() == 0)
		{
			return itemGridIndex - 1;
		}
		return itemGridIndex;
	}

	public int GetFirstItemConfigId()
	{
		for (int i = 0; i < DataList.Count; i++)
		{
			if (DataList[i].GetTemplateIndex() == 1)
			{
				return (((ComposeItemGridTemplateData)DataList[i]).Data?.ItemData?.ConfigId).GetValueOrDefault();
			}
		}
		return 0;
	}

	public int GetGridIndexByConfigId(int configId)
	{
		for (int i = 0; i < DataList.Count; i++)
		{
			if (DataList[i].GetTemplateIndex() == 1)
			{
				ComposeItemGridData data = ((ComposeItemGridTemplateData)DataList[i]).Data;
				if (data != null && data.ItemData?.ConfigId == configId)
				{
					return i;
				}
			}
		}
		return -1;
	}

	public int GetGridIndexByItemIndex(int itemIndex)
	{
		int num = 0;
		for (int i = 0; i < DataList.Count; i++)
		{
			if (DataList[i].GetTemplateIndex() == 1)
			{
				if (num == itemIndex)
				{
					return i;
				}
				num++;
			}
		}
		return -1;
	}

	public IBaseItemData? GetSelectedItemData()
	{
		if (SelectedGridIndex < 0 || SelectedGridIndex >= DataList.Count)
		{
			return null;
		}
		if (DataList[SelectedGridIndex].GetTemplateIndex() != 1)
		{
			return null;
		}
		return ((ComposeItemGridTemplateData)DataList[SelectedGridIndex]).Data?.ItemData;
	}

	public ComposeItemGridProxy? GetGridProxy(int gridIndex)
	{
		return ScrollView?.GetProxyByGridIndex(gridIndex) as ComposeItemGridProxy;
	}

	public bool IsGridDisplaying(int gridIndex)
	{
		return ScrollView?.IsGridDisplaying(gridIndex) ?? false;
	}

	public int GetSelectedGridIndex()
	{
		return SelectedGridIndex;
	}

	public int GetDataCount()
	{
		return DataList.Count;
	}

	public List<IBaseItemData> GetAllItemDataList()
	{
		List<IBaseItemData> list = new List<IBaseItemData>();
		foreach (IMultiTemplateGridData data in DataList)
		{
			if (data.GetTemplateIndex() == 1)
			{
				ComposeItemGridTemplateData composeItemGridTemplateData = (ComposeItemGridTemplateData)data;
				if (composeItemGridTemplateData.Data?.ItemData != null)
				{
					list.Add(composeItemGridTemplateData.Data.ItemData);
				}
			}
		}
		return list;
	}
}
