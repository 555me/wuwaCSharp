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

public class PhantomMainPropertyPopupView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EFilterPropertyPopupComponents
	{
		public const int PanelTabTogLayout = 0;

		public const int TogTopTabItemFilter = 1;

		public const int UiItemFilterGridS2 = 2;

		public const int TogSelectAll = 3;

		public const int PropertyLayout = 4;

		public const int TogItemProperty = 5;

		public const int BtnReset = 6;

		public const int BtnConfirm = 7;

		public const int PanelElementIcon = 8;

		public const int TxtAll = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCostTabLayoutAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomMainPropertyPopupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomMainPropertyPopupView phantomMainPropertyPopupView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a7;
				}
				UUIHorizontalLayout horizontalLayout = phantomMainPropertyPopupView.GetHorizontalLayout(0);
				if (horizontalLayout != null)
				{
					phantomMainPropertyPopupView.CostTabLayout = new GenericLayout<CostTabToggleGridProxy, int>((UUILayoutBase)(object)horizontalLayout, phantomMainPropertyPopupView.CreateCostTabToggle);
					UniTask val2 = phantomMainPropertyPopupView.CostTabLayout.RefreshByDataAsync(phantomMainPropertyPopupView.CostList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCostTabLayoutAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_00a7;
				}
				goto end_IL_000e;
				IL_00a7:
				val.GetResult();
				phantomMainPropertyPopupView.CostTabLayout.SelectGridProxy(0);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomMainPropertyPopupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomMainPropertyPopupView phantomMainPropertyPopupView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00ff;
					}
					phantomMainPropertyPopupView.ViewData = phantomMainPropertyPopupView.OpenParam as IMainPropertyFilterViewData;
					val2 = phantomMainPropertyPopupView.InitCostTabLayoutAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				phantomMainPropertyPopupView.InitPropertyLayout();
				phantomMainPropertyPopupView.ElementItem = new PhantomManagerConfigNewElementItem();
				val2 = phantomMainPropertyPopupView.ElementItem.CreateThenShowByActorAsync(((UActorComponent)phantomMainPropertyPopupView.GetItem(8)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_00ff;
				IL_00ff:
				val.GetResult();
				phantomMainPropertyPopupView.InitFetterConfigShow();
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

	private PhantomManagerConfigNewElementItem? ElementItem;

	private IMainPropertyFilterViewData? ViewData;

	private GenericLayout<CostTabToggleGridProxy, int>? CostTabLayout;

	private GenericScrollViewNew<PropertyToggleGridProxy, FilterItemData>? PropertyLayout;

	private int CurrentCost = 4;

	private readonly Dictionary<int, Dictionary<int, string>> CostSelectionMap = new Dictionary<int, Dictionary<int, string>>();

	private readonly List<int> CostList = new List<int> { 4, 3, 1 };

	private readonly Dictionary<int, List<FilterItemData>> CostPropertyDataMap = new Dictionary<int, List<FilterItemData>>();

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action<EToggleState>(OnToggleSelectAll));
		num++;
		span2[num] = (6, new Action(OnClickReset));
		num++;
		span2[num] = (7, new Action(OnClickConfirm));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		LoadAllCostPropertiesData();
		LoadSavedSelections();
		int cost = ViewData?.DefaultSelectCostTab ?? 4;
		SwitchToCost(cost);
	}

	private void InitFetterConfigShow()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ViewData?.CurrentFetterId.HasValue ?? false;
		ElementItem?.SetUiActive(flag);
		if (flag)
		{
			PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(ViewData.CurrentFetterId.Value);
			ElementItem?.Refresh(fetterGroupById.FetterElementPath);
			LguiUtil.Instance.SetLocalTextNew(GetText(9), "PhantomFilterSonataTips_1");
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(9), "PhantomFilterSonataTips_2");
		}
	}

	[AsyncStateMachine(typeof(_003CInitCostTabLayoutAsync_003Ed__14))]
	private UniTask InitCostTabLayoutAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCostTabLayoutAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCostTabLayoutAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitPropertyLayout()
	{
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(4);
		if (scrollViewWithScrollbar != null)
		{
			PropertyLayout = new GenericScrollViewNew<PropertyToggleGridProxy, FilterItemData>(scrollViewWithScrollbar, CreatePropertyToggle);
		}
	}

	private CostTabToggleGridProxy CreateCostTabToggle()
	{
		CostTabToggleGridProxy costTabToggleGridProxy = new CostTabToggleGridProxy();
		costTabToggleGridProxy.SetToggleFunction(OnCostTabChanged);
		return costTabToggleGridProxy;
	}

	private PropertyToggleGridProxy CreatePropertyToggle()
	{
		PropertyToggleGridProxy propertyToggleGridProxy = new PropertyToggleGridProxy();
		propertyToggleGridProxy.SetToggleFunction(OnPropertyToggleChanged);
		return propertyToggleGridProxy;
	}

	private void OnCostTabChanged(int cost)
	{
		SwitchToCost(cost);
	}

	private void SwitchToCost(int cost)
	{
		CurrentCost = cost;
		UpdateTabHighlight();
		LoadPropertiesForCurrentCost();
		UpdateSelectAllToggle();
		UpdateTabMarks();
	}

	private void UpdateTabHighlight()
	{
		List<CostTabToggleGridProxy> list = CostTabLayout?.GetLayoutItemList();
		if (list == null)
		{
			return;
		}
		foreach (CostTabToggleGridProxy item in list)
		{
			item.SetSelectedState(item.Cost == CurrentCost);
		}
	}

	private void LoadSavedSelections()
	{
		FilterResultData filterResultData = FilterModel.Instance.GetFilterResultData(ViewData.UniqueId);
		if (filterResultData == null)
		{
			return;
		}
		Dictionary<int, string> selectRuleDataById = filterResultData.GetSelectRuleDataById(FilterDefine.EFilterType.VisionDestroyAttribute);
		if (selectRuleDataById == null)
		{
			return;
		}
		CostSelectionMap.Clear();
		foreach (KeyValuePair<int, string> item in selectRuleDataById)
		{
			int key = item.Key;
			string value = item.Value;
			foreach (int item2 in FilterConfig.Instance.GetCostByMainMainProp(key))
			{
				if (!CostSelectionMap.ContainsKey(item2))
				{
					CostSelectionMap[item2] = new Dictionary<int, string>();
				}
				CostSelectionMap[item2][key] = value;
			}
		}
		UpdateTabMarks();
	}

	private void UpdateTabMarks()
	{
		List<CostTabToggleGridProxy> list = CostTabLayout?.GetLayoutItemList();
		if (list == null)
		{
			return;
		}
		foreach (CostTabToggleGridProxy item in list)
		{
			bool markVisible = CostSelectionMap.ContainsKey(item.Cost) && CostSelectionMap[item.Cost].Count > 0;
			item.SetMarkVisible(markVisible);
		}
	}

	private void LoadAllCostPropertiesData()
	{
		foreach (int cost in CostList)
		{
			if (CostPropertyDataMap.ContainsKey(cost))
			{
				continue;
			}
			IReadOnlyList<int> mainPropIdsByCost = FilterConfig.Instance.GetMainPropIdsByCost(cost);
			List<FilterItemData> list = new List<FilterItemData>();
			foreach (int item in mainPropIdsByCost)
			{
				string sortRuleName = SortConfig.Instance.GetSortRuleName(item, ESortDataType.Phantom);
				int sortRuleAttributeId = SortConfig.Instance.GetSortRuleAttributeId(item, ESortDataType.Phantom);
				string propertyIndexIcon = PropertyIndexConfig.Instance.GetPropertyIndexIcon(sortRuleAttributeId);
				list.Add(new FilterItemData(item, sortRuleName, propertyIndexIcon));
			}
			CostPropertyDataMap[cost] = list;
		}
	}

	private void LoadPropertiesForCurrentCost()
	{
		if (CostPropertyDataMap.TryGetValue(CurrentCost, out List<FilterItemData> value))
		{
			PropertyLayout?.RefreshByData(value, RestoreCurrentCostSelection);
		}
	}

	private void RestoreCurrentCostSelection()
	{
		CostSelectionMap.TryGetValue(CurrentCost, out Dictionary<int, string> value);
		List<PropertyToggleGridProxy> list = PropertyLayout?.GetScrollItemList();
		if (list == null)
		{
			return;
		}
		foreach (PropertyToggleGridProxy item in list)
		{
			bool selectedState = value?.ContainsKey(item.Data?.FilterId ?? 0) ?? false;
			item.SetSelectedState(selectedState);
		}
	}

	private void OnPropertyToggleChanged(bool isChecked, int filterId, string content)
	{
		SetCostSelection(filterId, isChecked, content);
		UpdateSelectAllToggle();
		UpdateTabMarks();
	}

	private void OnToggleSelectAll(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		bool flag = (int)state == 1;
		List<PropertyToggleGridProxy> list = PropertyLayout?.GetScrollItemList();
		if (list == null)
		{
			return;
		}
		foreach (PropertyToggleGridProxy item in list)
		{
			SetCostSelection(item.Data.FilterId, flag, item.Data.Content ?? "");
			item.SetSelectedState(flag);
		}
		UpdateTabMarks();
	}

	private void UpdateSelectAllToggle()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		CostSelectionMap.TryGetValue(CurrentCost, out Dictionary<int, string> value);
		bool flag = true;
		if (CostPropertyDataMap.TryGetValue(CurrentCost, out List<FilterItemData> value2))
		{
			foreach (FilterItemData item in value2)
			{
				if (value == null || !value.ContainsKey(item.FilterId))
				{
					flag = false;
					break;
				}
			}
		}
		UUIExtendToggle extendToggle = GetExtendToggle(3);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(flag ? 1 : 0), false, false, false);
		}
	}

	private void OnClickReset()
	{
		CostSelectionMap.Clear();
		List<PropertyToggleGridProxy> list = PropertyLayout?.GetScrollItemList();
		if (list != null)
		{
			foreach (PropertyToggleGridProxy item in list)
			{
				item.SetSelectedState(isSelected: false);
			}
		}
		UpdateSelectAllToggle();
		UpdateTabMarks();
	}

	private void OnClickConfirm()
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		foreach (Dictionary<int, string> value in CostSelectionMap.Values)
		{
			foreach (KeyValuePair<int, string> item in value)
			{
				dictionary[item.Key] = item.Value;
			}
		}
		FilterModel.Instance.GetFilterResultData(ViewData.UniqueId)?.SetSelectRuleData(FilterDefine.EFilterType.VisionDestroyAttribute, dictionary);
		ViewData?.ConfirmFunction?.Invoke();
		UiManager.Instance.CloseView(ViewInfo.Name);
	}

	private void SetCostSelection(int filterId, bool isSelected, string content)
	{
		foreach (int item in FilterConfig.Instance.GetCostByMainMainProp(filterId))
		{
			if (!CostSelectionMap.TryGetValue(item, out Dictionary<int, string> value))
			{
				value = new Dictionary<int, string>();
				CostSelectionMap[item] = value;
			}
			if (isSelected)
			{
				value[filterId] = content;
			}
			else
			{
				value.Remove(filterId);
			}
		}
	}
}
