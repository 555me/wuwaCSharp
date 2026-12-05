using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using FilterDefine;
using UnrealEngine;

public class FilterEntrance<T> : UiPanelBase
{
	private class ECompDefine
	{
		public const int Button = 0;

		public const int FilterTipsItem = 1;

		public const int FilterTips = 2;

		public const int ClearButton = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshToggleButtonActive_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FilterEntrance<T> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FilterEntrance<T> filterEntrance = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b8;
				}
				if (filterEntrance.IsPhantomFilter())
				{
					if (filterEntrance.ToggleItem == null)
					{
						((ULGUIBehaviour)filterEntrance.GetButton(0)).RootUIComp.Get().SetRaycastTarget(false);
						filterEntrance.ToggleItem = new FilterToggleItem();
						UniTask val2 = filterEntrance.ToggleItem.CreateByResourceIdAsync("UiItem_TogFilter", filterEntrance.RootItem);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshToggleButtonActive_003Ed__36>(ref val, ref this);
							return;
						}
						goto IL_00b8;
					}
					goto IL_00f1;
				}
				((ULGUIBehaviour)filterEntrance.GetButton(0)).RootUIComp.Get().SetRaycastTarget(true);
				filterEntrance.ToggleItem?.SetUiActive(visibility: false);
				UUIItem val3 = ((ULGUIBehaviour)filterEntrance.GetButton(0)).RootUIComp.Get();
				if (val3 != null)
				{
					val3.SetUIActive(true);
				}
				goto end_IL_000e;
				IL_00b8:
				val.GetResult();
				UUIItem? rootItem = filterEntrance.ToggleItem.GetRootItem();
				if (rootItem != null)
				{
					rootItem.SetAnchorOffset(FVector2D.ZeroVector);
				}
				filterEntrance.ToggleItem.SetFunction(filterEntrance.OnToggleStateChange);
				goto IL_00f1;
				IL_00f1:
				filterEntrance.ToggleItem.SetUiActive(visibility: true);
				UUIItem val4 = ((ULGUIBehaviour)filterEntrance.GetButton(0)).RootUIComp.Get();
				if (val4 != null)
				{
					val4.SetUIActive(false);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private readonly Dictionary<int, int> UniqueIdMap = new Dictionary<int, int>();

	private int SortUniqueId = -1;

	private FilterResultData? ResultData;

	private List<T> DataList = new List<T>();

	private List<object> ExtraParams = new List<object>();

	private EFilterSortGroupId? GroupId;

	private int ConfigId;

	private EFilterSortConfigId? SaveConfigId;

	private string SaveConfigExtraParam = "";

	public Action? OnBtnClearClickCallback;

	private FilterToggleItem? ToggleItem;

	protected TUpdateDataListFunction<T> UpdateDataListFunction;

	public FilterEntrance(UUIItem uiItem, TUpdateDataListFunction<T> updateDataListFunction)
	{
		UpdateDataListFunction = updateDataListFunction;
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OpenFilterView));
		num++;
		span2[num] = (3, new Action(OnBtnClearClick));
		BtnBindInfo = list2;
	}

	private void OpenFilterView()
	{
		FilterViewData viewData = new FilterViewData(ResultData.UniqueId, ConfirmFunction);
		FilterSortController.Instance.OpenFilterView(viewData);
	}

	private List<IPhantomFilterData> GetFilteredDataList()
	{
		Dictionary<FilterDefine.EFilterType, Dictionary<int, string>> selectRuleData = ResultData.GetSelectRuleData();
		return FilterModel.Instance.GetFilterList(DataList, ConfigId, selectRuleData).ConvertAll((T item) => (IPhantomFilterData)(object)item);
	}

	private void OnFilterViewClose()
	{
		ToggleItem?.SetToggleState((EToggleState)0);
	}

	private void ConfirmFunction()
	{
		SaveStorage();
		RefreshName();
		UpdateDataList(isOutSideChange: false);
	}

	private void OnBtnClearClick()
	{
		OnBtnClearClickCallback?.Invoke();
		ClearData();
	}

	private void ClearData()
	{
		FilterModel.Instance.ClearData(ResultData.UniqueId);
		GetItem(1).SetUIActive(false);
		SaveStorage();
		UpdateDataList(isOutSideChange: false);
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if (IsPhantomFilter() && (int)state == 1)
		{
			PhantomFilterViewData<IPhantomFilterData> viewData = new PhantomFilterViewData<IPhantomFilterData>(ResultData.UniqueId, GroupId.GetValueOrDefault(), ConfirmFunction, GetFilteredDataList, OnFilterViewClose);
			FilterSortController.Instance.OpenPhantomFilterView(viewData);
		}
	}

	public bool TryClearData()
	{
		if (ConfigId <= 0)
		{
			return false;
		}
		if (StringUtils.IsBlank(ResultData.ShowAllFilterContent()))
		{
			return false;
		}
		ClearData();
		return true;
	}

	protected override void OnStart()
	{
		GetItem(1).SetUIActive(false);
		AddEventListener();
	}

	protected override void OnBeforeDestroy()
	{
		foreach (int value in UniqueIdMap.Values)
		{
			FilterModel.Instance.DeleteFilterResultData(value);
		}
		UniqueIdMap.Clear();
		RemoveEventListener();
		ToggleItem?.Destroy();
		ToggleItem = null;
	}

	public void AddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnFilterDataUpdate, OnFilterDataUpdate);
	}

	public void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnFilterDataUpdate, (Delegate)new Action<int>(OnFilterDataUpdate));
	}

	private void OnFilterDataUpdate(int configId)
	{
		if (ConfigId == configId)
		{
			UpdateDataList(isOutSideChange: true);
			RefreshName();
		}
	}

	private void RefreshName()
	{
		string text = ResultData.ShowAllFilterContent();
		UUIItem item = GetItem(1);
		if (StringUtils.IsBlank(text))
		{
			item.SetUIActive(false);
			return;
		}
		item.SetUIActive(true);
		GetText(2).SetText(text, true);
	}

	private void UpdateDataList(bool isOutSideChange)
	{
		Dictionary<FilterDefine.EFilterType, Dictionary<int, string>> selectRuleData = ResultData.GetSelectRuleData();
		List<T> filterList = FilterModel.Instance.GetFilterList(DataList, ConfigId, selectRuleData);
		SortResultData sortResultData = SortModel.Instance.GetSortResultData(SortUniqueId);
		if (sortResultData != null)
		{
			int sortId = SortConfig.Instance.GetSortId(GroupId.Value);
			SortModel.Instance.SortDataList(filterList, sortId, sortResultData, ExtraParams.ToArray());
		}
		UpdateDataListFunction?.Invoke(filterList, isOutSideChange, EFilterSortType.Filter);
	}

	public Dictionary<FilterDefine.EFilterType, Dictionary<int, string>> GetSelectRuleDataMap()
	{
		return ResultData.GetSelectRuleData();
	}

	private void InitConfigId(EFilterSortGroupId groupId, EFilterSortConfigId? saveConfigId = null, string? saveConfigExtraParam = null)
	{
		GroupId = groupId;
		ConfigId = FilterConfig.Instance.GetFilterId(groupId);
		SaveConfigId = saveConfigId;
		SaveConfigExtraParam = saveConfigExtraParam ?? "";
	}

	private void SaveStorage()
	{
		if (SaveConfigId.HasValue && GroupId != EFilterSortGroupId.None)
		{
			FilterStorageData data = ResultData.ConvertToStorageData();
			FilterModel.Instance.SetFilterConfigData(SaveConfigId.Value, (int)GroupId.Value, data, SaveConfigExtraParam);
		}
	}

	private void InitResultData(FilterStorageData? storageData = null)
	{
		int uniqueIdByGroupId = GetUniqueIdByGroupId(GroupId.Value);
		ResultData = FilterModel.Instance.GetFilterResultData(uniqueIdByGroupId);
		if (ResultData != null)
		{
			return;
		}
		ResultData = new FilterResultData();
		ResultData.SetConfigId(ConfigId);
		Dictionary<FilterDefine.EFilterType, Dictionary<int, string>> dictionary = new Dictionary<FilterDefine.EFilterType, Dictionary<int, string>>();
		if (storageData != null)
		{
			foreach (KeyValuePair<FilterDefine.EFilterType, List<int>> item in storageData.SelectRuleMap)
			{
				FilterDefine.EFilterType key = item.Key;
				List<int> value = item.Value;
				Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
				FilterItemData[] array = FilterModel.Instance.GetFilterDataFuncByFilterType(key)(value.ToArray());
				foreach (FilterItemData filterItemData in array)
				{
					dictionary2.Add(filterItemData.FilterId, filterItemData.Content);
				}
				dictionary.Add(key, dictionary2);
			}
		}
		ResultData.SetRuleData(dictionary);
		FilterModel.Instance.SetFilterResultData(ResultData);
		UniqueIdMap.Add((int)GroupId.Value, ResultData.UniqueId);
	}

	private void HandleFilterActive()
	{
		SetActive(ConfigId > 0);
	}

	private bool IsPhantomFilter()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (ConfigId == 0)
		{
			return false;
		}
		Filter value = FilterConfig.Instance.GetFilterConfig(ConfigId).Value;
		return value.PrefabType == 1;
	}

	[AsyncStateMachine(typeof(FilterEntrance<>._003CRefreshToggleButtonActive_003Ed__36))]
	private UniTask RefreshToggleButtonActive()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshToggleButtonActive_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshToggleButtonActive_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdateData(EFilterSortGroupId groupId, List<T> dataList, params object[] parameters)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		InitConfigId(groupId);
		HandleFilterActive();
		if (ConfigId > 0)
		{
			DataList = dataList;
			ExtraParams = new List<object>(parameters);
			InitResultData();
			RefreshName();
			if (SortConfig.Instance.GetSortId(GroupId.Value) == 0)
			{
				UpdateDataList(isOutSideChange: true);
			}
			UniTaskExtensions.Forget(RefreshToggleButtonActive());
		}
	}

	public void UpdateDataWithConfig(EFilterSortGroupId groupId, EFilterSortConfigId saveConfigId, List<T> dataList, string saveConfigExtraParam = "", params object[] parameters)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		FilterSortConfig sortFilterConfig = SortConfig.Instance.GetSortFilterConfig(saveConfigId);
		if (sortFilterConfig.SaveMode == 1 || sortFilterConfig.SaveMode == 3)
		{
			UpdateData(groupId, dataList, parameters);
			return;
		}
		SaveStorage();
		InitConfigId(groupId, saveConfigId, saveConfigExtraParam);
		HandleFilterActive();
		if (ConfigId > 0)
		{
			DataList = dataList;
			ExtraParams = new List<object>(parameters);
			FilterStorageData filterConfigData = FilterModel.Instance.GetFilterConfigData(saveConfigId, (int)GroupId.Value, saveConfigExtraParam);
			InitResultData(filterConfigData);
			RefreshName();
			if (SortConfig.Instance.GetSortId(GroupId.Value) == 0)
			{
				UpdateDataList(isOutSideChange: true);
			}
			UniTaskExtensions.Forget(RefreshToggleButtonActive());
		}
	}

	public bool SelectSingleById(int id)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		ResultData?.ClearSelectRuleData();
		Filter value = FilterConfig.Instance.GetFilterConfig(ConfigId).Value;
		int[] array = value.RuleList();
		foreach (int num in array)
		{
			FilterRule value2 = FilterConfig.Instance.GetFilterRuleConfig(num).Value;
			FilterDefine.EFilterType filterType = (FilterDefine.EFilterType)value2.FilterType;
			List<FilterItemData>? filterItemDataList = FilterModel.Instance.GetFilterItemDataList(num, ConfigId);
			FilterItemData filterItemData = null;
			foreach (FilterItemData item in filterItemDataList)
			{
				if (item.FilterId == id)
				{
					filterItemData = item;
					break;
				}
			}
			if (filterItemData != null)
			{
				ResultData.AddSingleRuleData(filterType, id, filterItemData.Content ?? "");
				ConfirmFunction();
				return true;
			}
		}
		return false;
	}

	public int GetUniqueIdByGroupId(EFilterSortGroupId groupId)
	{
		if (UniqueIdMap.TryGetValue((int)groupId, out var value))
		{
			return value;
		}
		return -1;
	}

	public void SetSortUniqueId(int uniqueId)
	{
		SortUniqueId = uniqueId;
	}

	public UUIItem? GetFilterToggleItem()
	{
		return ToggleItem?.GetFilterToggleItem();
	}
}
