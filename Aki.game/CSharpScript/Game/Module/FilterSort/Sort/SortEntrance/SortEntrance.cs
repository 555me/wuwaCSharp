using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using FilterDefine;
using UnrealEngine;

namespace CSharpScript.Game.Module.FilterSort.Sort.SortEntrance;

public class SortEntrance<T> : UiPanelBase
{
	private enum ECompDefine
	{
		Toggle,
		Name,
		SortToggle,
		SortScroll,
		SortItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowMaskButton_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SortEntrance<T> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SortEntrance<T> sortEntrance = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (sortEntrance.MaskButton != null)
					{
						goto IL_00a2;
					}
					sortEntrance.MaskButton = new DynamicMaskButton();
					sortEntrance.MaskButton.SetButtonFunction(sortEntrance.HideScroll);
					UniTask val = sortEntrance.MaskButton.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowMaskButton_003Ed__38>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				goto IL_00a2;
				IL_00a2:
				if (sortEntrance.IsDestroyOrDestroying || sortEntrance.WaitToDestroy)
				{
					sortEntrance.MaskButton?.Destroy();
					sortEntrance.MaskButton = null;
				}
				else
				{
					sortEntrance.MaskButton.SetAttachChildItem(sortEntrance.RootItem);
					sortEntrance.MaskButton.SetActive(visibility: true);
				}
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

	private int FilterUniqueId = -1;

	private SortResultData? ResultData;

	private bool IsResultDataDirty;

	private EFilterSortGroupId GroupId = EFilterSortGroupId.Role;

	private int ConfigId;

	private EFilterSortConfigId? SaveConfigId;

	private string SaveConfigExtraParam = "";

	private ESortDataType DataType = ESortDataType.Role;

	private List<T> DataList = new List<T>();

	private List<object> ExtraParams = new List<object>();

	private GenericScrollViewNew<SortItem, ISortData>? Scroll;

	private bool IsMultipleSelect;

	private DynamicMaskButton? MaskButton;

	protected TUpdateDataListFunction<T> UpdateDataListFunction;

	public SortEntrance(UUIItem uiItem, TUpdateDataListFunction<T> updateDataListFunction)
	{
		UpdateDataListFunction = updateDataListFunction;
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(HandleSortShow));
		num++;
		span2[num] = (2, new Action<EToggleState>(SortData));
		BtnBindInfo = list2;
	}

	private void HandleSortShow(EToggleState toggleState)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (IsMultipleSelect)
		{
			GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
			SortViewData viewData = new SortViewData(ResultData.UniqueId, ConfirmFunction);
			FilterSortController.Instance.OpenSortView(viewData);
		}
		else
		{
			bool bIsUIActive = ((ULGUIBehaviour)GetScrollViewWithScrollbar(3)).RootUIComp.Get().bIsUIActive;
			ChangeScrollActive(!bIsUIActive);
		}
	}

	private void ConfirmFunction()
	{
		SetButtonName();
		UpdateDataList(isOutSideChange: false);
	}

	private void SortData(EToggleState state)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		ResultData.SetIsAscending((int)state == 1);
		UpdateDataList(isOutSideChange: false);
	}

	private void HideScroll()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, true, false, false);
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		Func<SortItem> gridProxyCreateFunction = InitSortItem;
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		Scroll = new GenericScrollViewNew<SortItem, ISortData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		GetExtendToggle(0).SetToggleStateForce((EToggleState)0, false, false, false);
	}

	private SortItem InitSortItem()
	{
		SortItem sortItem = new SortItem();
		sortItem.SetToggleFunction(SortItemToggleEvent);
		sortItem.SetCanExecuteChange(CanExecuteChange);
		return sortItem;
	}

	private void SortItemToggleEvent(int ruleId, string name)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		ResetLastSelect();
		new KeyValuePair<int, string>(ruleId, name);
		ResultData.SetSelectBaseSort(new SortViewBaseSort(ruleId, name));
		SetButtonName();
		UpdateDataList(isOutSideChange: false);
		GetExtendToggle(0).SetToggleState((EToggleState)0, true, false, false);
	}

	private bool CanExecuteChange(int ruleId)
	{
		SortViewBaseSort? selectBaseSort = ResultData.GetSelectBaseSort();
		if (selectBaseSort == null)
		{
			return true;
		}
		return selectBaseSort.RuleId != ruleId;
	}

	protected override void OnBeforeDestroy()
	{
		MaskButton?.Destroy();
		SaveStorage();
		foreach (int value in UniqueIdMap.Values)
		{
			SortModel.Instance.DeleteSortResultData(value);
		}
		UniqueIdMap.Clear();
	}

	private void SaveStorage()
	{
		if (SaveConfigId.HasValue && GroupId != EFilterSortGroupId.None)
		{
			SortStorageData data = ResultData.ConvertToStorageData();
			SortModel.Instance.SetSortConfigData(SaveConfigId.Value, (int)GroupId, data, SaveConfigExtraParam);
		}
	}

	private void InitConfigId(EFilterSortGroupId groupId, EFilterSortConfigId? saveConfigId = null, string? saveConfigExtraParam = null)
	{
		GroupId = groupId;
		ConfigId = SortConfig.Instance.GetSortId(groupId);
		SaveConfigId = saveConfigId;
		SaveConfigExtraParam = saveConfigExtraParam ?? "";
	}

	private void InitIsMultipleSelect()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable sortConfig = SortConfig.Instance.GetSortConfig(ConfigId);
		Sort value = sortConfig.Value;
		IsMultipleSelect = value.AttributeSortListLength > 0;
	}

	private void InitDataType()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable sortConfig = SortConfig.Instance.GetSortConfig(ConfigId);
		Sort value = sortConfig.Value;
		DataType = (ESortDataType)value.DataId;
	}

	private void InitResultData(SortStorageData? storageData = null)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Invalid comparison between Unknown and I4
		int uniqueIdByGroupId = GetUniqueIdByGroupId(GroupId);
		ResultData = SortModel.Instance.GetSortResultData(uniqueIdByGroupId);
		if (ResultData != null && !IsResultDataDirty)
		{
			return;
		}
		if (ResultData == null)
		{
			Nullable sortConfig = SortConfig.Instance.GetSortConfig(ConfigId);
			int? num = storageData?.SelectBaseSort;
			int num2;
			if (!num.HasValue)
			{
				Sort value = sortConfig.Value;
				num2 = value.GetBaseSortListArray()[0];
			}
			else
			{
				num2 = num.GetValueOrDefault();
			}
			int ruleId = num2;
			string sortRuleName = SortConfig.Instance.GetSortRuleName(ruleId, DataType);
			ResultData = new SortResultData();
			ResultData.SetConfigId(ConfigId);
			ResultData.SetSelectBaseSort(new SortViewBaseSort(ruleId, sortRuleName));
			UUIExtendToggle extendToggle = GetExtendToggle(2);
			if (storageData != null)
			{
				_ = storageData.IsAscending;
				ResultData.SetIsAscending(storageData.IsAscending);
			}
			else
			{
				ResultData.SetIsAscending((int)extendToggle.GetToggleState() == 1);
			}
			if (storageData?.SelectAttributeSort != null && storageData.SelectAttributeSort.Count > 0)
			{
				Dictionary<int, string> dictionary = new Dictionary<int, string>();
				foreach (int item in storageData.SelectAttributeSort)
				{
					string sortRuleName2 = SortConfig.Instance.GetSortRuleName(item, DataType);
					dictionary.Add(item, sortRuleName2);
				}
				ResultData.SetSelectAttributeSort(dictionary);
			}
			SortModel.Instance.SetSortResultData(ResultData);
			UniqueIdMap.Add((int)GroupId, ResultData.UniqueId);
		}
		if (IsResultDataDirty)
		{
			SortViewBaseSort selectBaseSort = ResultData.GetSelectBaseSort();
			if (selectBaseSort != null)
			{
				string sortRuleName3 = SortConfig.Instance.GetSortRuleName(selectBaseSort.RuleId, DataType);
				selectBaseSort.RuleName = sortRuleName3;
			}
			IsResultDataDirty = false;
		}
	}

	private void ChangeScrollActive(bool value)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Scroll.SetActive(value);
		if (value)
		{
			UniTaskExtensions.Forget(ShowMaskButton());
		}
		else
		{
			HideMaskButton();
		}
	}

	private void InitSort()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		ChangeScrollActive(value: false);
		if (!IsMultipleSelect)
		{
			Nullable sortConfig = SortConfig.Instance.GetSortConfig(ConfigId);
			List<ISortData> list = new List<ISortData>();
			int ruleId = ResultData.GetSelectBaseSort().RuleId;
			Sort value = sortConfig.Value;
			int[] baseSortListArray = value.GetBaseSortListArray();
			foreach (int ruleId2 in baseSortListArray)
			{
				list.Add(new SortData
				{
					RuleId = ruleId2,
					DataType = DataType,
					SelectedRule = ruleId
				});
			}
			Scroll.RefreshByData(list);
		}
	}

	private void InitSortToggle()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		EToggleState val = (EToggleState)(ResultData.GetIsAscending() ? 1 : 0);
		extendToggle.SetToggleState(val, false, false, false);
	}

	private void ResetLastSelect()
	{
		SortViewBaseSort selectBaseSort = ResultData.GetSelectBaseSort();
		Scroll.GetScrollItemByKey(selectBaseSort.RuleId).SetToggleStateForce(bSelected: false);
	}

	private void SetButtonName()
	{
		string text = ResultData.ShowAllSortContent();
		GetText(1).SetText(text, true);
	}

	private void UpdateDataList(bool isOutSideChange)
	{
		List<T> dataList = DataList;
		FilterResultData filterResultData = FilterModel.Instance.GetFilterResultData(FilterUniqueId);
		if (filterResultData != null)
		{
			int filterId = FilterConfig.Instance.GetFilterId(GroupId);
			Dictionary<FilterDefine.EFilterType, Dictionary<int, string>> selectRuleData = filterResultData.GetSelectRuleData();
			dataList = FilterModel.Instance.GetFilterList(dataList, filterId, selectRuleData);
		}
		SortModel.Instance.SortDataList(dataList, ConfigId, ResultData, ExtraParams.ToArray());
		UpdateDataListFunction?.Invoke(dataList, isOutSideChange, EFilterSortType.Sort);
	}

	[AsyncStateMachine(typeof(SortEntrance<>._003CShowMaskButton_003Ed__38))]
	private UniTask ShowMaskButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowMaskButton_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowMaskButton_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HideMaskButton()
	{
		if (MaskButton != null)
		{
			MaskButton.ResetItemParent();
			MaskButton.SetActive(visibility: false);
		}
	}

	private void HandleSortActive()
	{
		SetActive(ConfigId > 0);
	}

	public void UpdateData(EFilterSortGroupId groupId, List<T> dataList, params object[] parameters)
	{
		InitConfigId(groupId);
		HandleSortActive();
		if (ConfigId > 0)
		{
			DataList = dataList;
			ExtraParams = new List<object>(parameters);
			InitIsMultipleSelect();
			InitDataType();
			InitResultData();
			InitSort();
			InitSortToggle();
			SetButtonName();
			UpdateDataList(isOutSideChange: true);
		}
	}

	public void UpdateDataWithConfig(EFilterSortGroupId groupId, EFilterSortConfigId saveConfigId, List<T> dataList, string saveConfigExtraParam = "", params object[] parameters)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		FilterSortConfig sortFilterConfig = SortConfig.Instance.GetSortFilterConfig(saveConfigId);
		if (sortFilterConfig.SaveMode == 2 || sortFilterConfig.SaveMode == 3)
		{
			UpdateData(groupId, dataList, parameters);
			return;
		}
		SaveStorage();
		InitConfigId(groupId, saveConfigId, saveConfigExtraParam);
		HandleSortActive();
		if (ConfigId > 0)
		{
			DataList = dataList;
			ExtraParams = new List<object>(parameters);
			InitIsMultipleSelect();
			InitDataType();
			SortStorageData sortConfigData = SortModel.Instance.GetSortConfigData(saveConfigId, (int)GroupId, saveConfigExtraParam);
			InitResultData(sortConfigData);
			InitSort();
			InitSortToggle();
			SetButtonName();
			UpdateDataList(isOutSideChange: true);
		}
	}

	public void SetResultDataDirty()
	{
		IsResultDataDirty = true;
	}

	public void SetSortToggleState(bool isAscending)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(isAscending ? 1 : 0);
		GetExtendToggle(2).SetToggleStateForce(val, ResultData != null, false, false);
	}

	public int GetUniqueIdByGroupId(EFilterSortGroupId groupId)
	{
		if (UniqueIdMap.TryGetValue((int)groupId, out var value))
		{
			return value;
		}
		return -1;
	}

	public void DeleteUniqueIdByGroupId(EFilterSortGroupId groupId)
	{
		if (UniqueIdMap.TryGetValue((int)groupId, out var value))
		{
			SortModel.Instance.DeleteSortResultData(value);
			UniqueIdMap.Remove((int)groupId);
		}
	}

	public void SetFilterUniqueId(int uniqueId)
	{
		FilterUniqueId = uniqueId;
	}
}
