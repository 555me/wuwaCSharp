using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using FilterDefine;
using UnrealEngine;

public class PhantomFilterPopupView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EPhantomFilterComp
	{
		public const int Caption = 0;

		public const int StateLayout = 1;

		public const int QualityLayout = 2;

		public const int TogQualityItem = 3;

		public const int SuitFilter = 4;

		public const int BtnAddMainPro = 5;

		public const int PanelMainPropertiesLayout = 6;

		public const int PanelPropertyItem = 7;

		public const int TxtFilterCount = 8;

		public const int BtnReset = 9;

		public const int BtnConfirmBaseDiscard = 10;

		public const int BtnConfirmBaseLock = 11;

		public const int BtnClose = 12;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteBatchDeprecate_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isDeprecate;

		public List<int> uniqueIdList;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					PhantomBatchOper operate = (PhantomBatchOper)(isDeprecate ? 1 : 2);
					val = InventoryController.Instance.PhantomFuncValueBatchRequest(uniqueIdList.ToArray(), operate).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteBatchDeprecate_003Ed__53>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult())
				{
					string textId = (isDeprecate ? "PhantomProject_Warning07" : "PhantomProject_Warning08");
					ScrollingTipsController.Instance.ShowTipsByTextId(textId);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteBatchLock_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isLock;

		public List<int> uniqueIdList;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					PhantomBatchOper operate = (PhantomBatchOper)((!isLock) ? 2 : 0);
					val = InventoryController.Instance.PhantomFuncValueBatchRequest(uniqueIdList.ToArray(), operate).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteBatchLock_003Ed__54>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult())
				{
					string textId = (isLock ? "PhantomProject_Warning05" : "PhantomProject_Warning06");
					ScrollingTipsController.Instance.ShowTipsByTextId(textId);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitSuitFilter_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomFilterPopupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomFilterPopupView phantomFilterPopupView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					phantomFilterPopupView.CommonDropDown = new CommonDropDown<int, int>(phantomFilterPopupView.GetItem(4), phantomFilterPopupView.CreateDropDownItem, phantomFilterPopupView.CreateTitleItem);
					UniTask val = phantomFilterPopupView.CommonDropDown.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSuitFilter_003Ed__41>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomFilterPopupView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomFilterPopupView phantomFilterPopupView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					phantomFilterPopupView.ViewData = phantomFilterPopupView.OpenParam as PhantomFilterViewData<IPhantomFilterData>;
					phantomFilterPopupView.CaptionItem = new PopupCaptionItem(phantomFilterPopupView.GetItem(0));
					phantomFilterPopupView.CaptionItem.SetHelpBtnActive(state: false);
					phantomFilterPopupView.CaptionItem.SetCloseCallBack(phantomFilterPopupView.OnClickClose);
					list.Add(phantomFilterPopupView.InitSuitFilter());
					phantomFilterPopupView.BtnDiscardItem = new ButtonItem();
					list.Add(phantomFilterPopupView.BtnDiscardItem.CreateThenShowByActorAsync(((UActorComponent)phantomFilterPopupView.GetItem(10)).GetOwner()));
					phantomFilterPopupView.BtnLockItem = new ButtonItem();
					list.Add(phantomFilterPopupView.BtnLockItem.CreateThenShowByActorAsync(((UActorComponent)phantomFilterPopupView.GetItem(11)).GetOwner()));
					phantomFilterPopupView.BtnDiscardItem?.SetFunction(phantomFilterPopupView.OnClickBtnDiscard);
					phantomFilterPopupView.BtnLockItem?.SetFunction(phantomFilterPopupView.OnClickBtnLock);
					phantomFilterPopupView.InitQualityLayout();
					phantomFilterPopupView.InitStateLayout();
					phantomFilterPopupView.InitMainPropertiesLayout();
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val2, ref this);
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

	private PhantomFilterViewData<IPhantomFilterData>? ViewData;

	private GenericLayout<QualityToggleGridProxy, FilterItemData>? QualityLayout;

	private GenericLayout<StateToggleGridProxy, FilterItemData>? StateLayout;

	private GenericLayout<MainPropertyItem, FilterItemData>? MainPropertiesLayout;

	private CommonDropDown<int, int>? CommonDropDown;

	private readonly List<int> FetterSuitFilterArray = new List<int>();

	private readonly Dictionary<int, int> FetterSortIdMap = new Dictionary<int, int>();

	private readonly Dictionary<int, int> FetterCountMap = new Dictionary<int, int>();

	private int CurrentSelectSuitIndex;

	private ButtonItem? BtnDiscardItem;

	private ButtonItem? BtnLockItem;

	public PopupCaptionItem? CaptionItem;

	private bool InitState;

	private bool LastHasFilter;

	private FilterDefine.EFilterType MainAttributeFilterType = FilterDefine.EFilterType.VisionDestroyAttribute;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickAddMainProperty));
		num++;
		span2[num] = (9, new Action(OnClickBtnReset));
		num++;
		span2[num] = (12, new Action(OnClickClose));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnPlaySequenceEvent);
		InitDropDown();
		LoadFilterData();
		Dictionary<int, string> dictionary = FilterModel.Instance.GetFilterResultData(ViewData.UniqueId)?.GetSelectRuleDataById(FilterDefine.EFilterType.PhantomManageFirstMainProp);
		if (dictionary != null && dictionary.Count > 0)
		{
			MainAttributeFilterType = FilterDefine.EFilterType.PhantomManageFirstMainProp;
		}
		LoadMainPropertiesData();
		UpdateQuickButtonState();
		UpdateFilterCount();
		InitState = true;
	}

	protected override void OnBeforeDestroy()
	{
		CommonDropDown?.Destroy();
		CommonDropDown = null;
	}

	protected override void OnBeforeShow()
	{
		UpdateFilterAnimation();
	}

	private void OnClickClose()
	{
		ViewData.OnFilterViewClose?.Invoke();
		UiManager.Instance.CloseView(ViewInfo.Name);
	}

	private void OnFilterConfirm()
	{
		ViewData.ConfirmFunction?.Invoke();
		UpdateQuickButtonState();
		if (!UpdateFilterAnimation())
		{
			UpdateFilterCount();
		}
	}

	private void OnPlaySequenceEvent(string sequenceName, string eventName)
	{
		if (!(eventName != "Sequence_Change_Number"))
		{
			UpdateFilterCount();
		}
	}

	private void UpdateFilterCount()
	{
		List<IPhantomFilterData> filteredPhantomList = GetFilteredPhantomList();
		UUIText text = GetText(8);
		if (text != null)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "PhantomFilterCount", new _003C_003Ez__ReadOnlySingleElementList<object>(filteredPhantomList.Count));
		}
	}

	private bool CheckHasFilter()
	{
		FilterResultData filterResultData = FilterModel.Instance.GetFilterResultData(ViewData.UniqueId);
		if (filterResultData == null)
		{
			return false;
		}
		foreach (Dictionary<int, string> value in filterResultData.GetSelectRuleData().Values)
		{
			if (value.Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	private bool UpdateFilterAnimation()
	{
		bool flag = CheckHasFilter();
		if (flag != LastHasFilter)
		{
			LastHasFilter = flag;
			if (!flag)
			{
				UiViewSequence?.PlaySequence("filtrate_Out");
				return true;
			}
			UiViewSequence?.PlaySequence("filtrate_In");
		}
		return false;
	}

	private void OnClickBtnReset()
	{
		FilterResultData filterResultData = FilterModel.Instance.GetFilterResultData(ViewData.UniqueId);
		if (filterResultData != null)
		{
			filterResultData.ClearSelectRuleData();
			LoadFilterData();
			LoadMainPropertiesData();
			if (CurrentSelectSuitIndex != 0)
			{
				CurrentSelectSuitIndex = 0;
				CommonDropDown?.SetSelectedIndex(0);
			}
			else
			{
				ViewData.ConfirmFunction?.Invoke();
			}
			UpdateQuickButtonState();
			UpdateFilterAnimation();
		}
	}

	private void InitQualityLayout()
	{
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(2);
		if (horizontalLayout != null)
		{
			QualityLayout = new GenericLayout<QualityToggleGridProxy, FilterItemData>((UUILayoutBase)(object)horizontalLayout, CreateQualityToggle);
		}
	}

	private void InitStateLayout()
	{
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(1);
		if (horizontalLayout != null)
		{
			StateLayout = new GenericLayout<StateToggleGridProxy, FilterItemData>((UUILayoutBase)(object)horizontalLayout, CreateStateToggle);
		}
	}

	private void InitMainPropertiesLayout()
	{
		UUIVerticalLayout verticalLayout = GetVerticalLayout(6);
		if (verticalLayout != null)
		{
			MainPropertiesLayout = new GenericLayout<MainPropertyItem, FilterItemData>((UUILayoutBase)(object)verticalLayout, CreateMainPropertyItem);
		}
	}

	private QualityToggleGridProxy CreateQualityToggle()
	{
		QualityToggleGridProxy qualityToggleGridProxy = new QualityToggleGridProxy();
		qualityToggleGridProxy.SetToggleFunction(OnQualityToggleChanged);
		return qualityToggleGridProxy;
	}

	private StateToggleGridProxy CreateStateToggle()
	{
		StateToggleGridProxy stateToggleGridProxy = new StateToggleGridProxy();
		stateToggleGridProxy.SetToggleFunction(OnStateToggleChanged);
		return stateToggleGridProxy;
	}

	private MainPropertyItem CreateMainPropertyItem()
	{
		MainPropertyItem mainPropertyItem = new MainPropertyItem();
		mainPropertyItem.SetDeleteCallback(OnDeleteMainProperty);
		return mainPropertyItem;
	}

	private void OnQualityToggleChanged(bool isChecked, int filterId, string content)
	{
		FilterResultData? filterResultData = FilterModel.Instance.GetFilterResultData(ViewData.UniqueId);
		Dictionary<int, string> dictionary = filterResultData.GetSelectRuleDataById(FilterDefine.EFilterType.VisionDestroyQuality) ?? new Dictionary<int, string>();
		if (isChecked)
		{
			dictionary[filterId] = content;
		}
		else
		{
			dictionary.Remove(filterId);
		}
		filterResultData.SetSelectRuleData(FilterDefine.EFilterType.VisionDestroyQuality, dictionary);
		OnFilterConfirm();
	}

	private void OnStateToggleChanged(bool isChecked, int filterId, string content)
	{
		FilterResultData? filterResultData = FilterModel.Instance.GetFilterResultData(ViewData.UniqueId);
		Dictionary<int, string> dictionary = filterResultData?.GetSelectRuleDataById(FilterDefine.EFilterType.PhantomDeprecate) ?? new Dictionary<int, string>();
		dictionary.Clear();
		if (isChecked)
		{
			dictionary[filterId] = content;
		}
		filterResultData.SetSelectRuleData(FilterDefine.EFilterType.PhantomDeprecate, dictionary);
		if (StateLayout != null)
		{
			foreach (StateToggleGridProxy layoutItem in StateLayout.GetLayoutItemList())
			{
				FilterItemData? data = layoutItem.Data;
				if ((data != null && data.FilterId == filterId) & isChecked)
				{
					layoutItem.SetSelectedState(isSelected: true);
				}
				else
				{
					layoutItem.SetSelectedState(isSelected: false);
				}
			}
		}
		OnFilterConfirm();
	}

	private void OnClickAddMainProperty()
	{
		int defaultSelectCostTab = 4;
		switch (ViewData.GroupId)
		{
		case EFilterSortGroupId.VisionRefineMainCost3C:
			defaultSelectCostTab = 3;
			break;
		case EFilterSortGroupId.VisionRefineMainCost1C:
			defaultSelectCostTab = 1;
			break;
		}
		int num = FetterSuitFilterArray[CurrentSelectSuitIndex];
		MainPropertyFilterViewData param = new MainPropertyFilterViewData
		{
			UniqueId = ViewData.UniqueId,
			DefaultSelectCostTab = defaultSelectCostTab,
			ConfirmFunction = () =>
			{
				LoadMainPropertiesData();
				OnFilterConfirm();
			},
			CurrentFetterId = ((num == 0) ? ((int?)null) : new int?(num))
		};
		UiManager.Instance.OpenView(EUiViewName.PhantomMainPropertyPopupView, param);
	}

	private void OnDeleteMainProperty(int filterId)
	{
		FilterResultData? filterResultData = FilterModel.Instance.GetFilterResultData(ViewData.UniqueId);
		Dictionary<int, string> dictionary = filterResultData?.GetSelectRuleDataById(MainAttributeFilterType) ?? new Dictionary<int, string>();
		dictionary.Remove(filterId);
		filterResultData.SetSelectRuleData(MainAttributeFilterType, dictionary);
		LoadMainPropertiesData();
		OnFilterConfirm();
	}

	private void LoadFilterData()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		FilterResultData resultData = FilterModel.Instance.GetFilterResultData(ViewData.UniqueId);
		if (resultData == null)
		{
			return;
		}
		Nullable filterConfig = FilterConfig.Instance.GetFilterConfig(resultData.ConfigId);
		if (!filterConfig.HasValue)
		{
			return;
		}
		Filter value = filterConfig.Value;
		int[] array = value.RuleList();
		int? num = null;
		int[] array2 = array;
		FilterRule value2;
		foreach (int num2 in array2)
		{
			value2 = FilterConfig.Instance.GetFilterRuleConfig(num2).Value;
			if (value2.FilterType == 24)
			{
				num = num2;
				break;
			}
		}
		if (num.HasValue)
		{
			List<FilterItemData> filterItemDataList = FilterModel.Instance.GetFilterItemDataList(num.Value, resultData.ConfigId);
			if (filterItemDataList != null && filterItemDataList.Count > 0)
			{
				QualityLayout?.RefreshByData(filterItemDataList, () =>
				{
					Dictionary<int, string> selectRuleDataById = resultData.GetSelectRuleDataById(FilterDefine.EFilterType.VisionDestroyQuality);
					List<QualityToggleGridProxy> list = QualityLayout?.GetLayoutItemList();
					if (list != null)
					{
						foreach (QualityToggleGridProxy item in list)
						{
							if (selectRuleDataById != null && selectRuleDataById.ContainsKey(item.Data?.FilterId ?? 0))
							{
								item.SetSelectedState(isSelected: true);
							}
							else
							{
								item.SetSelectedState(isSelected: false);
							}
						}
					}
				});
			}
		}
		int? num3 = null;
		array2 = array;
		foreach (int num4 in array2)
		{
			value2 = FilterConfig.Instance.GetFilterRuleConfig(num4).Value;
			if (value2.FilterType == 28)
			{
				num3 = num4;
				break;
			}
		}
		if (!num3.HasValue)
		{
			return;
		}
		List<FilterItemData> filterItemDataList2 = FilterModel.Instance.GetFilterItemDataList(num3.Value, resultData.ConfigId);
		if (filterItemDataList2 == null || filterItemDataList2.Count <= 0)
		{
			return;
		}
		StateLayout?.RefreshByData(filterItemDataList2, () =>
		{
			Dictionary<int, string> selectRuleDataById = resultData.GetSelectRuleDataById(FilterDefine.EFilterType.PhantomDeprecate);
			List<StateToggleGridProxy> list = StateLayout?.GetLayoutItemList();
			if (list != null)
			{
				foreach (StateToggleGridProxy item2 in list)
				{
					if (selectRuleDataById != null && selectRuleDataById.ContainsKey(item2.Data?.FilterId ?? 0))
					{
						item2.SetSelectedState(isSelected: true);
					}
					else
					{
						item2.SetSelectedState(isSelected: false);
					}
				}
			}
		});
	}

	private void LoadMainPropertiesData()
	{
		FilterResultData filterResultData = FilterModel.Instance.GetFilterResultData(ViewData.UniqueId);
		if (filterResultData == null)
		{
			return;
		}
		Dictionary<int, string> selectRuleDataById = filterResultData.GetSelectRuleDataById(MainAttributeFilterType);
		List<FilterItemData> list = new List<FilterItemData>();
		if (selectRuleDataById != null)
		{
			foreach (KeyValuePair<int, string> item in selectRuleDataById)
			{
				list.Add(new FilterItemData(item.Key, item.Value));
			}
		}
		MainPropertiesLayout?.RefreshByData(list);
	}

	[AsyncStateMachine(typeof(_003CInitSuitFilter_003Ed__41))]
	private UniTask InitSuitFilter()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSuitFilter_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSuitFilter_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitDropDown()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhantomFetterGroup>? fetterGroupArray = PhantomBattleConfig.Instance.GetFetterGroupArray();
		FetterSortIdMap.Clear();
		FetterSuitFilterArray.Clear();
		foreach (PhantomFetterGroup item2 in fetterGroupArray)
		{
			PhantomFetterGroup current = item2;
			FetterSuitFilterArray.Add(current.Id);
			FetterSortIdMap[current.Id] = current.SortId;
		}
		FetterSuitFilterArray.Sort((int a, int b) => FetterSortIdMap[b] - FetterSortIdMap[a]);
		FetterSuitFilterArray.Insert(0, 0);
		Dictionary<int, string> dictionary = FilterModel.Instance.GetFilterResultData(ViewData.UniqueId)?.GetSelectRuleDataById(FilterDefine.EFilterType.VisionDestroyFetterGroup);
		if (dictionary != null && dictionary.Count > 0)
		{
			int item = 0;
			using (Dictionary<int, string>.Enumerator enumerator2 = dictionary.GetEnumerator())
			{
				if (enumerator2.MoveNext())
				{
					item = enumerator2.Current.Key;
				}
			}
			int num = FetterSuitFilterArray.IndexOf(item);
			if (num != -1)
			{
				CurrentSelectSuitIndex = num;
			}
		}
		else
		{
			CurrentSelectSuitIndex = 0;
		}
		CommonDropDown.SetOnSelectCall(OnDropDownSelectCall);
		CommonDropDown.SetShowType(ECommonDropDownShowType.Down);
		PhantomBattleModel.Instance.FillVisionSortUseCountMap(FetterCountMap);
		CommonDropDown.InitScroll(FetterSuitFilterArray, GetDropDownTextId, CurrentSelectSuitIndex);
	}

	private void OnDropDownSelectCall(int index, int data)
	{
		CurrentSelectSuitIndex = index;
		if (InitState)
		{
			UpdateSuitFilter();
			OnFilterConfirm();
		}
	}

	private int GetDropDownTextId(int data)
	{
		return data;
	}

	private VisionEquipmentDropDownItem CreateDropDownItem(UUIItem uiItem, int data)
	{
		return new VisionEquipmentDropDownItem(uiItem, FetterCountMap);
	}

	private VisionEquipmentDropDownTitleItem CreateTitleItem(UUIItem uiItem)
	{
		return new VisionEquipmentDropDownTitleItem(uiItem);
	}

	private void UpdateSuitFilter()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		int num = FetterSuitFilterArray[CurrentSelectSuitIndex];
		FilterResultData? filterResultData = FilterModel.Instance.GetFilterResultData(ViewData.UniqueId);
		Dictionary<int, string> dictionary = filterResultData?.GetSelectRuleDataById(FilterDefine.EFilterType.VisionDestroyFetterGroup) ?? new Dictionary<int, string>();
		dictionary.Clear();
		if (num > 0)
		{
			PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(num);
			string multiTextByKey = TextConfig.Instance.GetMultiTextByKey(fetterGroupById.FetterGroupName, "");
			dictionary[num] = multiTextByKey;
		}
		filterResultData.SetSelectRuleData(FilterDefine.EFilterType.VisionDestroyFetterGroup, dictionary);
	}

	private InventoryDefine.EItemDataFunctionValue? CheckSelectStateSame()
	{
		List<IPhantomFilterData> filteredPhantomList = GetFilteredPhantomList();
		if (filteredPhantomList.Count == 0)
		{
			return null;
		}
		InventoryDefine.EItemDataFunctionValue? eItemDataFunctionValue = null;
		foreach (IPhantomFilterData item in filteredPhantomList)
		{
			PhantomItemData phantomItemData = InventoryModel.Instance.GetPhantomItemData(item.GetUniqueId());
			if (phantomItemData != null)
			{
				InventoryDefine.EItemDataFunctionValue functionValueType = phantomItemData.GetFunctionValueType();
				if (!eItemDataFunctionValue.HasValue)
				{
					eItemDataFunctionValue = functionValueType;
				}
				else if (functionValueType != eItemDataFunctionValue)
				{
					return null;
				}
			}
		}
		return eItemDataFunctionValue;
	}

	private void UpdateQuickButtonState()
	{
		InventoryDefine.EItemDataFunctionValue? eItemDataFunctionValue = CheckSelectStateSame();
		if (eItemDataFunctionValue == InventoryDefine.EItemDataFunctionValue.Deprecate)
		{
			BtnDiscardItem?.SetShowText("PhantomFilterQuickCancelDiscard");
		}
		else
		{
			BtnDiscardItem?.SetShowText("PhantomFilterQuickDiscard");
		}
		if (eItemDataFunctionValue == InventoryDefine.EItemDataFunctionValue.Lock)
		{
			BtnLockItem?.SetShowText("PhantomFilterQuickCancelLock");
		}
		else
		{
			BtnLockItem?.SetShowText("PhantomFilterQuickLock");
		}
	}

	private List<IPhantomFilterData> GetFilteredPhantomList()
	{
		if (ViewData?.GetFilteredDataListFunc == null)
		{
			return new List<IPhantomFilterData>();
		}
		return ViewData.GetFilteredDataListFunc();
	}

	private void OnClickBtnDiscard(int state)
	{
		bool isCancel = CheckSelectStateSame() == InventoryDefine.EItemDataFunctionValue.Deprecate;
		List<IPhantomFilterData> filteredPhantomList = GetFilteredPhantomList();
		if (filteredPhantomList.Count == 0)
		{
			return;
		}
		List<int> uniqueIdList = new List<int>();
		foreach (IPhantomFilterData item in filteredPhantomList)
		{
			uniqueIdList.Add(item.GetUniqueId());
		}
		PhantomConfirmPopupViewData param = new PhantomConfirmPopupViewData
		{
			Title = (isCancel ? "PhantomFilterCancelDiscardConfirmTitle" : "PhantomFilterDiscardConfirmTitle"),
			SubTitle = (isCancel ? "PhantomFilterCancelDiscardDisplayTips" : "PhantomFilterDiscardDisplayTips"),
			PhantomUniqueIdList = uniqueIdList,
			OnLeft = () =>
			{
			},
			OnMiddle = () =>
			{
				//IL_0015: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.ContinueWith(ExecuteBatchDeprecate(uniqueIdList, !isCancel), (Action)OnFilterConfirm);
			},
			LeftTxtKey = "PhantomFilterButtonText_Cancel",
			MiddleTxtKey = "PhantomFilterButtonText_Confirm"
		};
		UiManager.Instance.OpenView(EUiViewName.PhantomBatchConfirmPopupView, param);
	}

	private void OnClickBtnLock(int state)
	{
		bool isCancel = CheckSelectStateSame() == InventoryDefine.EItemDataFunctionValue.Lock;
		List<IPhantomFilterData> filteredPhantomList = GetFilteredPhantomList();
		if (filteredPhantomList.Count == 0)
		{
			return;
		}
		List<int> uniqueIdList = new List<int>();
		foreach (IPhantomFilterData item in filteredPhantomList)
		{
			uniqueIdList.Add(item.GetUniqueId());
		}
		PhantomConfirmPopupViewData param = new PhantomConfirmPopupViewData
		{
			Title = (isCancel ? "PhantomFilterCancelLockConfirmTitle" : "PhantomFilterLockConfirmTitle"),
			SubTitle = (isCancel ? "PhantomFilterCancelLockDisplayTips" : "PhantomFilterLockDisplayTips"),
			PhantomUniqueIdList = uniqueIdList,
			OnLeft = () =>
			{
			},
			OnMiddle = () =>
			{
				//IL_0015: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.ContinueWith(ExecuteBatchLock(uniqueIdList, !isCancel), (Action)OnFilterConfirm);
			},
			LeftTxtKey = "PhantomFilterButtonText_Cancel",
			MiddleTxtKey = "PhantomFilterButtonText_Confirm"
		};
		UiManager.Instance.OpenView(EUiViewName.PhantomBatchConfirmPopupView, param);
	}

	[AsyncStateMachine(typeof(_003CExecuteBatchDeprecate_003Ed__53))]
	private UniTask ExecuteBatchDeprecate(List<int> uniqueIdList, bool isDeprecate)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteBatchDeprecate_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.uniqueIdList = uniqueIdList;
		obj.isDeprecate = isDeprecate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteBatchDeprecate_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteBatchLock_003Ed__54))]
	private UniTask ExecuteBatchLock(List<int> uniqueIdList, bool isLock)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteBatchLock_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.uniqueIdList = uniqueIdList;
		obj.isLock = isLock;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteBatchLock_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
