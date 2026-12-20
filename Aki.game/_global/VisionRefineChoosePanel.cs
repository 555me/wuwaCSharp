using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.FilterSort.Sort.SortEntrance;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionRefineChoosePanel : UiPanelBase
{
	private enum EComponent
	{
		RootTips,
		BtnMask,
		ItemTips,
		BtnClose,
		ItemScrollView,
		ItemBase,
		EmptyItem,
		FilterItem,
		SortItem,
		CostTabRootItem,
		CostTabLayout,
		CostTabLayoutItem,
		CurrencyCaptionItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRefineChoosePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRefineChoosePanel visionRefineChoosePanel = _003C_003E4__this;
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
						goto IL_0150;
					}
					visionRefineChoosePanel.TipsComponent = new ItemTipsComponentContentComponent();
					val2 = visionRefineChoosePanel.TipsComponent.CreateByActorAsync(((UActorComponent)visionRefineChoosePanel.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val, ref this);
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
				UUILoopScrollViewComponent? loopScrollViewComponent = visionRefineChoosePanel.GetLoopScrollViewComponent(4);
				AActor owner = ((UActorComponent)visionRefineChoosePanel.GetItem(5)).GetOwner();
				visionRefineChoosePanel.ItemScroll = new LoopScrollView<VisionRefineMediumItemGrid, PhantomItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), visionRefineChoosePanel.InitItem);
				visionRefineChoosePanel.CostTabLayout = new GenericLayout<VisionRefineTabCostItem, VisionRefineTabCostItemData>((UUILayoutBase)(object)visionRefineChoosePanel.GetHorizontalLayout(10), visionRefineChoosePanel.InitCostTabItem);
				val2 = visionRefineChoosePanel.CostTabLayout.RefreshByDataAsync(visionRefineChoosePanel.BuildCostTabData());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val, ref this);
					return;
				}
				goto IL_0150;
				IL_0150:
				val.GetResult();
				visionRefineChoosePanel.CaptionItem = new PopupCaptionItem(visionRefineChoosePanel.GetItem(12));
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

	private List<PhantomItemData> AllData = new List<PhantomItemData>();

	private List<PhantomItemData> MetaAllDataCache = new List<PhantomItemData>();

	private PhantomItemData? SelectedDataInternal;

	private int FocusedIncId;

	public UiBehaviorLevelSequence? UiViewSequence;

	private ItemTipsComponentContentComponent? TipsComponent;

	private int CurrentTipsIncId;

	private LoopScrollView<VisionRefineMediumItemGrid, PhantomItemData>? ItemScroll;

	private FilterEntrance<PhantomItemData>? FilterEntrance;

	private SortEntrance<PhantomItemData>? SortEntrance;

	private readonly Dictionary<EVisionRefineCostType, List<ISelectedData>> MultiSelectedData = new Dictionary<EVisionRefineCostType, List<ISelectedData>>
	{
		{
			EVisionRefineCostType.Cost1,
			new List<ISelectedData>()
		},
		{
			EVisionRefineCostType.Cost3,
			new List<ISelectedData>()
		},
		{
			EVisionRefineCostType.Cost4,
			new List<ISelectedData>()
		}
	};

	private EVisionRefineRefineType CurrentRefineTypeInternal;

	private GenericLayout<VisionRefineTabCostItem, VisionRefineTabCostItemData>? CostTabLayout;

	private EVisionRefineCostType CurrentCostTypeInternal;

	private PopupCaptionItem? CaptionItem;

	public Action? OnClickCloseCallBack;

	public Action<PhantomItemData?>? OnChangeCallBack;

	public Action<List<ISelectedData>?>? OnChangeMultiCallback;

	public Action? OnCostTabChangeCallback;

	public Func<int?>? OnGetMainPropItemIdCallback;

	private PhantomItemData? SelectedData
	{
		get
		{
			if (CurrentRefineType == EVisionRefineRefineType.Main)
			{
				Log.Instance.Error((ELogModule)161, (ELogAuthor)65, "主音洗练时不应该使用单选逻辑", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			return SelectedDataInternal;
		}
	}

	public EFilterSortGroupId FilterSortGroupId
	{
		get
		{
			if (CurrentRefineType == EVisionRefineRefineType.Main)
			{
				return CurrentCostType switch
				{
					EVisionRefineCostType.Cost4 => EFilterSortGroupId.VisionRefineMainCost4C, 
					EVisionRefineCostType.Cost3 => EFilterSortGroupId.VisionRefineMainCost3C, 
					EVisionRefineCostType.Cost1 => EFilterSortGroupId.VisionRefineMainCost1C, 
					_ => EFilterSortGroupId.VisionRefine, 
				};
			}
			if (CurrentRefineType == EVisionRefineRefineType.Sub)
			{
				return EFilterSortGroupId.VisionRefineSub;
			}
			return EFilterSortGroupId.VisionRefine;
		}
	}

	public List<ISelectedData>? CurrentSelectedList
	{
		get
		{
			if (CurrentRefineType != EVisionRefineRefineType.Main)
			{
				Log.Instance.Error((ELogModule)161, (ELogAuthor)65, "辅音洗练时不应该使用多选逻辑", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			if (!CurrentCostType.HasValue)
			{
				Log.Instance.Error((ELogModule)161, (ELogAuthor)65, "主音洗练时尚未选择cost，检查调用时机", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			if (MultiSelectedData.TryGetValue(CurrentCostType.Value, out List<ISelectedData> value))
			{
				return value;
			}
			return null;
		}
	}

	public EVisionRefineRefineType CurrentRefineType
	{
		get
		{
			return CurrentRefineTypeInternal;
		}
		set
		{
			CurrentRefineTypeInternal = value;
			UUIItem? item = GetItem(9);
			if (item != null)
			{
				item.SetUIActive(CurrentRefineTypeInternal == EVisionRefineRefineType.Main);
			}
		}
	}

	public EVisionRefineCostType? CurrentCostType
	{
		get
		{
			if (CurrentRefineType == EVisionRefineRefineType.Sub)
			{
				Log.Instance.Error((ELogModule)161, (ELogAuthor)65, "辅音洗练时不应该使用Cost逻辑", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			return CurrentCostTypeInternal;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUILoopScrollViewComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIHorizontalLayout)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnClickMask)),
			(3, new Action(OnClickClose))
		};
	}

	protected override void OnBeforeCreateImplement()
	{
		UiViewSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiViewSequence);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__34))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		FilterEntrance = new FilterEntrance<PhantomItemData>(GetItem(7), OnFilterSortRefresh);
		SortEntrance = new SortEntrance<PhantomItemData>(GetItem(8), OnFilterSortRefresh);
	}

	private VisionRefineMediumItemGrid InitItem()
	{
		VisionRefineMediumItemGrid visionRefineMediumItemGrid = new VisionRefineMediumItemGrid();
		visionRefineMediumItemGrid.SetUseFixedAsync(bUseFixedAsync: true);
		visionRefineMediumItemGrid.BindOnExtendToggleStateChanged(OnItemToggleStateChanged);
		visionRefineMediumItemGrid.BindOnExtendToggleClicked(OnItemClicked);
		visionRefineMediumItemGrid.BindOnCanExecuteChange(OnItemCanExecuteChange);
		visionRefineMediumItemGrid.BindReduceButtonCallback(OnItemReduceButtonClicked);
		visionRefineMediumItemGrid.CheckSelectByView = CheckItemSelect;
		visionRefineMediumItemGrid.CheckFocusByView = CheckItemFocus;
		visionRefineMediumItemGrid.CheckWarningByView = CheckItemWarning;
		visionRefineMediumItemGrid.GetRefineType = () => CurrentRefineType;
		visionRefineMediumItemGrid.GetSelectedCountByView = GetSelectedUnitCountByData;
		return visionRefineMediumItemGrid;
	}

	private void OnItemClicked(MediumItemGridExtendCallback callbackData)
	{
		if (CurrentRefineType != EVisionRefineRefineType.Main || !(callbackData.Data is PhantomItemData phantomItemData))
		{
			return;
		}
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(phantomItemData.GetUniqueId());
		if (phantomBattleData != null && phantomBattleData.GetVisionIfCanRefine(CurrentRefineType))
		{
			MoveFocusTo(phantomItemData);
			if (phantomItemData.IsStack())
			{
				TryOpenStackCountPopup(phantomItemData);
			}
		}
	}

	private VisionRefineTabCostItem InitCostTabItem()
	{
		return new VisionRefineTabCostItem();
	}

	public void ClearSelection()
	{
		RefreshChangeSelect(null);
		if (OnChangeCallBack != null)
		{
			OnChangeCallBack(SelectedData);
		}
	}

	public void ClearCurrentCostMultiChoose()
	{
		if (!CurrentCostType.HasValue || !MultiSelectedData.TryGetValue(CurrentCostType.Value, out List<ISelectedData> value))
		{
			return;
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			int incId = value[num].IncId;
			value.RemoveAt(num);
			PhantomItemData phantomItemData = InventoryModel.Instance.GetPhantomItemData(incId);
			if (phantomItemData != null)
			{
				RefreshGridByData(phantomItemData);
			}
		}
	}

	public void RemoveInvalidSelections()
	{
		ShowTipsComponent(null);
		if (SelectedDataInternal != null)
		{
			int uniqueId = SelectedDataInternal.GetUniqueId();
			if (PhantomBattleModel.Instance.GetPhantomDataBase(uniqueId) == null)
			{
				SelectedDataInternal = null;
			}
		}
		foreach (KeyValuePair<EVisionRefineCostType, List<ISelectedData>> multiSelectedDatum in MultiSelectedData)
		{
			List<ISelectedData> value = multiSelectedDatum.Value;
			for (int num = value.Count - 1; num >= 0; num--)
			{
				ISelectedData selectedData = value[num];
				PhantomDataBase? phantomDataBase = PhantomBattleModel.Instance.GetPhantomDataBase(selectedData.IncId);
				PhantomItemData phantomItemData = InventoryModel.Instance.GetPhantomItemData(selectedData.IncId);
				if (phantomDataBase == null || phantomItemData == null)
				{
					value.RemoveAt(num);
				}
				else
				{
					int stackCount = phantomItemData.GetStackCount();
					if (selectedData.SelectedCount > stackCount)
					{
						selectedData.SelectedCount = stackCount;
					}
				}
			}
		}
	}

	public void RedirectSelectionOnStackMerge(int mergedIncId, int representativeIncId)
	{
		PhantomItemData phantomItemData = InventoryModel.Instance.GetPhantomItemData(representativeIncId);
		if (phantomItemData == null)
		{
			return;
		}
		if (SelectedDataInternal != null && SelectedDataInternal.GetUniqueId() == mergedIncId)
		{
			SelectedDataInternal = phantomItemData;
		}
		if (FocusedIncId == mergedIncId)
		{
			FocusedIncId = representativeIncId;
		}
		int stackCount = phantomItemData.GetStackCount();
		foreach (KeyValuePair<EVisionRefineCostType, List<ISelectedData>> multiSelectedDatum in MultiSelectedData)
		{
			List<ISelectedData> value = multiSelectedDatum.Value;
			for (int num = value.Count - 1; num >= 0; num--)
			{
				ISelectedData selectedData = value[num];
				if (selectedData.IncId == mergedIncId)
				{
					ISelectedData selectedData2 = null;
					foreach (ISelectedData item in value)
					{
						if (item.IncId == representativeIncId)
						{
							selectedData2 = item;
							break;
						}
					}
					if (selectedData2 != null)
					{
						int num2 = selectedData2.SelectedCount + selectedData.SelectedCount;
						selectedData2.SelectedCount = ((num2 > stackCount) ? stackCount : num2);
						selectedData2.Count = stackCount;
						value.RemoveAt(num);
					}
					else
					{
						selectedData.IncId = representativeIncId;
						selectedData.Count = stackCount;
					}
				}
			}
		}
	}

	public PhantomItemData? GetSelection()
	{
		return SelectedData;
	}

	public void SetSelection(PhantomItemData? data)
	{
		SelectedDataInternal = data;
	}

	private bool CostFilter(PhantomItemData value)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem value2 = value.GetConfig().As<PhantomItem>().Value;
		int rarity = value2.Rarity;
		PhantomRarity value3 = PhantomBattleConfig.Instance.GetPhantomRareConfig(rarity).Value;
		return value3.Cost switch
		{
			1 => CurrentCostType == EVisionRefineCostType.Cost1, 
			3 => CurrentCostType == EVisionRefineCostType.Cost3, 
			4 => CurrentCostType == EVisionRefineCostType.Cost4, 
			_ => false, 
		};
	}

	public void SetSelectionDummy(PhantomItemData data)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		PhantomItem value = data.GetConfig().As<PhantomItem>().Value;
		int rarity = value.Rarity;
		PhantomRarity value2 = PhantomBattleConfig.Instance.GetPhantomRareConfig(rarity).Value;
		switch (value2.Cost)
		{
		case 1:
			CurrentCostTypeInternal = EVisionRefineCostType.Cost1;
			break;
		case 3:
			CurrentCostTypeInternal = EVisionRefineCostType.Cost3;
			break;
		case 4:
			CurrentCostTypeInternal = EVisionRefineCostType.Cost4;
			break;
		}
		MultiSelectedData.TryGetValue(CurrentCostTypeInternal, out List<ISelectedData> value3);
		if (value3 != null && value3.Count == 0)
		{
			value3.Add(BuildSelectedEntry(data, 1));
		}
	}

	public void RefreshList(List<PhantomItemData> data)
	{
		MetaAllDataCache = data;
		List<PhantomItemData> dataList = data;
		if (CurrentRefineType == EVisionRefineRefineType.Main)
		{
			List<PhantomItemData> list = new List<PhantomItemData>();
			foreach (PhantomItemData datum in data)
			{
				if (CostFilter(datum))
				{
					list.Add(datum);
				}
			}
			dataList = list;
		}
		SortEntrance.SetSortToggleState(isAscending: false);
		FilterEntrance.UpdateData(FilterSortGroupId, dataList);
		int uniqueIdByGroupId = FilterEntrance.GetUniqueIdByGroupId(FilterSortGroupId);
		SortEntrance.SetFilterUniqueId(uniqueIdByGroupId);
		SortEntrance.UpdateData(FilterSortGroupId, dataList);
		int uniqueIdByGroupId2 = SortEntrance.GetUniqueIdByGroupId(FilterSortGroupId);
		FilterEntrance.SetSortUniqueId(uniqueIdByGroupId2);
	}

	public void ShowTipsComponent(PhantomItemData? itemData)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (itemData == null || CurrentRefineType == EVisionRefineRefineType.Sub)
		{
			CurrentTipsIncId = 0;
			GetItem(2).SetUIActive(false);
			UUIButtonComponent? button = GetButton(1);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
			}
			return;
		}
		ItemTipsData tipsDataById = ItemTipsComponentUtilTool.GetTipsDataById(itemData.GetConfigId(), itemData.GetUniqueId());
		if (tipsDataById != null)
		{
			if (tipsDataById is TipsVisionData tipsVisionData)
			{
				tipsVisionData.SelectedCount = GetSelectedEntry(itemData.GetUniqueId())?.SelectedCount ?? 0;
			}
			TipsComponent.Refresh(tipsDataById);
		}
		CurrentTipsIncId = itemData.GetUniqueId();
		GetItem(2).SetUIActive(true);
		UUIButtonComponent? button2 = GetButton(1);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(true);
		}
	}

	private void RefreshTipsByIncId(int incId)
	{
		if (CurrentTipsIncId == incId)
		{
			ShowTipsComponent(InventoryModel.Instance.GetPhantomItemData(incId));
		}
	}

	public void RefreshCurrency(int[]? itemIdList)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (itemIdList == null)
		{
			CaptionItem?.SetUiActive(visibility: false);
			return;
		}
		CaptionItem?.SetUiActive(visibility: true);
		PopupCaptionItem? captionItem = CaptionItem;
		if (captionItem != null)
		{
			UniTaskExtensions.Forget(captionItem.SetCurrencyItemList(itemIdList));
		}
	}

	protected void OnClickMask()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		GetItem(2).SetUIActive(false);
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
	}

	protected void OnClickClose()
	{
		if (OnClickCloseCallBack != null)
		{
			OnClickCloseCallBack();
		}
		else
		{
			SetActive(visibility: false);
		}
	}

	private void OnItemToggleStateChanged(MediumItemGridExtendCallback callbackData)
	{
		PhantomItemData itemData = callbackData.Data as PhantomItemData;
		RefreshSelectionByItemData(itemData);
	}

	public void RefreshSelectionByItemData(PhantomItemData itemData)
	{
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(itemData.GetUniqueId());
		if (phantomBattleData == null || !phantomBattleData.GetVisionIfCanRefine(CurrentRefineType))
		{
			return;
		}
		MoveFocusTo(itemData);
		if (CurrentRefineType == EVisionRefineRefineType.Main)
		{
			if (CurrentSelectedList != null)
			{
				ISelectedData selectedEntry = GetSelectedEntry(itemData.GetUniqueId());
				if (selectedEntry != null)
				{
					CurrentSelectedList.Remove(selectedEntry);
					RefreshGridByData(itemData);
					ShowTipsComponent(itemData);
					NotifyMultiSelectionChange();
				}
				else
				{
					RefreshChangeMultiSelect(itemData);
					ShowTipsComponent(itemData);
					NotifyMultiSelectionChange();
				}
			}
		}
		else if (SelectedData == itemData)
		{
			ClearSelection();
		}
		else
		{
			RefreshChangeSelect(itemData);
			ShowTipsComponent(itemData);
			if (OnChangeCallBack != null)
			{
				OnChangeCallBack(SelectedData);
			}
		}
	}

	public void OnItemFuncValueChange(int uniqueId)
	{
		if (InventoryModel.Instance.GetAttributeItemData(uniqueId) == null)
		{
			return;
		}
		for (int i = 0; i < AllData.Count; i++)
		{
			if (AllData[i].GetUniqueId() == uniqueId)
			{
				ItemScroll.RefreshGridProxy(i);
				break;
			}
		}
	}

	private bool OnItemCanExecuteChange(object data, bool isForceSelected, EToggleState state)
	{
		PhantomItemData phantomItemData = data as PhantomItemData;
		int uniqueId = phantomItemData.GetUniqueId();
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId);
		if (phantomBattleData == null)
		{
			return false;
		}
		if (!phantomBattleData.GetVisionIfCanRefine(CurrentRefineType))
		{
			switch (CurrentRefineType)
			{
			case EVisionRefineRefineType.Main:
				ScrollingTipsController.Instance.ShowTipsByTextId("VisionRefineChooseCheck");
				break;
			case EVisionRefineRefineType.Sub:
				ScrollingTipsController.Instance.ShowTipsByTextId("Text_VisionRefineSub_InvalidTips_Text");
				break;
			}
			ShowTipsComponent(phantomItemData);
			return false;
		}
		if (CurrentRefineType == EVisionRefineRefineType.Main && CurrentSelectedList != null)
		{
			if (phantomItemData.IsStack())
			{
				return false;
			}
			if (GetSelectedEntry(uniqueId) != null)
			{
				return false;
			}
			if (GetSelectedUnitCount() >= 10)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Text_VisionRefineChooseListFull_Text");
				ShowTipsComponent(phantomItemData);
				return false;
			}
		}
		return true;
	}

	private void OnItemReduceButtonClicked(MediumItemGridButtonCallback args)
	{
		if (args.Data is PhantomItemData phantomItemData)
		{
			if (phantomItemData.IsStack())
			{
				MoveFocusTo(phantomItemData);
				SetStackSelectedCount(phantomItemData.GetUniqueId(), 0);
				ShowTipsComponent(null);
			}
			else
			{
				RefreshSelectionByItemData(phantomItemData);
				ShowTipsComponent(null);
			}
		}
	}

	private void OnFilterSortRefresh(List<PhantomItemData> list, bool _1, EFilterSortType _2)
	{
		List<PhantomItemData> list2 = new List<PhantomItemData>();
		foreach (PhantomItemData item2 in list)
		{
			if (item2 != null)
			{
				PhantomItemData item = item2;
				list2.Add(item);
			}
		}
		AllData = list2;
		ItemScroll.RefreshByData(AllData);
		GetItem(6).SetUIActive(list.Count <= 0);
		FocusedIncId = 0;
		ShowTipsComponent(null);
	}

	private bool CheckItemSelect(PhantomItemData? data)
	{
		if (CurrentRefineType == EVisionRefineRefineType.Main)
		{
			if (data == null || CurrentSelectedList == null)
			{
				return false;
			}
			return GetSelectedEntry(data.GetUniqueId()) != null;
		}
		if (data == null || SelectedData == null)
		{
			return false;
		}
		int uniqueId = data.GetUniqueId();
		int uniqueId2 = SelectedData.GetUniqueId();
		return uniqueId == uniqueId2;
	}

	private bool CheckItemFocus(PhantomItemData? data)
	{
		if (data == null)
		{
			return false;
		}
		if (CurrentRefineType == EVisionRefineRefineType.Main)
		{
			if (FocusedIncId > 0)
			{
				return data.GetUniqueId() == FocusedIncId;
			}
			return false;
		}
		return CheckItemSelect(data);
	}

	private void MoveFocusTo(PhantomItemData? data)
	{
		if (CurrentRefineType != EVisionRefineRefineType.Main)
		{
			return;
		}
		int num = data?.GetUniqueId() ?? 0;
		if (FocusedIncId != num)
		{
			int focusedIncId = FocusedIncId;
			FocusedIncId = num;
			if (focusedIncId > 0)
			{
				RefreshGridByData(InventoryModel.Instance.GetPhantomItemData(focusedIncId));
			}
			RefreshGridByData(data);
			ShowTipsComponent(data);
		}
	}

	private bool CheckItemWarning(PhantomItemData? data)
	{
		int? num = data?.GetUniqueId();
		if (!num.HasValue)
		{
			return false;
		}
		if (OnGetMainPropItemIdCallback == null)
		{
			return false;
		}
		PhantomDataBase phantomDataBase = PhantomBattleModel.Instance.GetPhantomDataBase(num.Value);
		if (phantomDataBase == null)
		{
			return false;
		}
		int? num2 = OnGetMainPropItemIdCallback();
		if (!num2.HasValue)
		{
			return false;
		}
		return num2.Value == phantomDataBase.GetPhantomFirstMainProp().PhantomPropId;
	}

	private void RefreshChangeSelect(PhantomItemData? newData)
	{
		PhantomItemData selectedData = SelectedData;
		SelectedDataInternal = null;
		RefreshGridByData(selectedData);
		SelectedDataInternal = newData;
		RefreshGridByData(newData);
	}

	private void RefreshChangeMultiSelect(PhantomItemData newData)
	{
		if (CurrentSelectedList != null && GetSelectedUnitCount() < 10)
		{
			CurrentSelectedList.Add(BuildSelectedEntry(newData, 1));
			RefreshGridByData(newData);
		}
	}

	private bool TryOpenStackCountPopup(PhantomItemData itemData)
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.PhantomStackCountPopupView))
		{
			return true;
		}
		int incId = itemData.GetUniqueId();
		int num = GetSelectedEntry(incId)?.SelectedCount ?? 0;
		int num2 = 10 - (GetSelectedUnitCount() - num);
		int stackCount = itemData.GetStackCount();
		int num3 = ((stackCount < num2) ? stackCount : num2);
		if (num3 <= 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_VisionRefineChooseListFull_Text");
			return true;
		}
		ShowTipsComponent(itemData);
		UiManager.Instance.OpenView(EUiViewName.PhantomStackCountPopupView, new PhantomStackCountPopupData
		{
			IncId = incId,
			MaxCount = num3,
			MinCount = 0,
			InitCount = ((num <= 0) ? 1 : num),
			OnConfirm = (int count) =>
			{
				SetStackSelectedCount(incId, count);
			}
		});
		return true;
	}

	private void SetStackSelectedCount(int incId, int count)
	{
		if (CurrentSelectedList == null)
		{
			return;
		}
		PhantomItemData phantomItemData = InventoryModel.Instance.GetPhantomItemData(incId);
		ISelectedData selectedEntry = GetSelectedEntry(incId);
		if (count <= 0)
		{
			if (selectedEntry != null)
			{
				CurrentSelectedList.Remove(selectedEntry);
			}
		}
		else if (selectedEntry == null)
		{
			if (phantomItemData == null)
			{
				return;
			}
			CurrentSelectedList.Add(BuildSelectedEntry(phantomItemData, count));
		}
		else
		{
			selectedEntry.SelectedCount = count;
		}
		if (phantomItemData != null)
		{
			RefreshGridByData(phantomItemData);
		}
		NotifyMultiSelectionChange();
		RefreshTipsByIncId(incId);
	}

	public void ReduceSelectionByIncId(int incId)
	{
		if (CurrentSelectedList == null)
		{
			return;
		}
		ISelectedData selectedEntry = GetSelectedEntry(incId);
		if (selectedEntry != null)
		{
			if (selectedEntry.SelectedCount > 1)
			{
				selectedEntry.SelectedCount--;
			}
			else
			{
				CurrentSelectedList.Remove(selectedEntry);
			}
			PhantomItemData phantomItemData = InventoryModel.Instance.GetPhantomItemData(incId);
			if (phantomItemData != null)
			{
				RefreshGridByData(phantomItemData);
			}
			NotifyMultiSelectionChange();
			RefreshTipsByIncId(incId);
		}
	}

	private ISelectedData BuildSelectedEntry(PhantomItemData itemData, int selectedCount)
	{
		return new SelectedData
		{
			ItemId = itemData.GetConfigId(),
			IncId = itemData.GetUniqueId(),
			Count = itemData.GetStackCount(),
			SelectedCount = selectedCount
		};
	}

	public ISelectedData? GetSelectedEntry(int incId)
	{
		if (CurrentSelectedList == null)
		{
			return null;
		}
		foreach (ISelectedData currentSelected in CurrentSelectedList)
		{
			if (currentSelected.IncId == incId)
			{
				return currentSelected;
			}
		}
		return null;
	}

	public int GetSelectedUnitCount()
	{
		return PhantomStackUtil.GetSelectedUnitCount(CurrentSelectedList);
	}

	private int GetSelectedUnitCountByData(PhantomItemData? data)
	{
		if (data == null || CurrentRefineType != EVisionRefineRefineType.Main)
		{
			return 0;
		}
		return GetSelectedEntry(data.GetUniqueId())?.SelectedCount ?? 0;
	}

	private void NotifyMultiSelectionChange()
	{
		if (OnChangeMultiCallback != null && CurrentCostType.HasValue && MultiSelectedData.TryGetValue(CurrentCostType.Value, out List<ISelectedData> value))
		{
			OnChangeMultiCallback(value);
		}
	}

	private void OnEventClickItem(int configId, int incId)
	{
		PhantomItemData phantomItemData = InventoryModel.Instance.GetPhantomItemData(incId);
		ShowTipsComponent(phantomItemData);
	}

	private void RefreshGridByData(PhantomItemData? itemData)
	{
		if (itemData == null)
		{
			return;
		}
		int gridIndex = -1;
		for (int i = 0; i < AllData.Count; i++)
		{
			if (AllData[i].GetUniqueId() == itemData.GetUniqueId())
			{
				gridIndex = i;
				break;
			}
		}
		if (ItemScroll.IsGridDisplaying(gridIndex))
		{
			ItemScroll.UnsafeGetGridProxy(gridIndex)?.RefreshByView(itemData);
		}
	}

	private List<VisionRefineTabCostItemData> BuildCostTabData()
	{
		List<VisionRefineTabCostItemData> list = new List<VisionRefineTabCostItemData>();
		if (CalabashDefine.visionRefineCostMap == null)
		{
			return list;
		}
		foreach (KeyValuePair<EVisionRefineCostType, string> item in CalabashDefine.visionRefineCostMap)
		{
			EVisionRefineCostType e = item.Key;
			string value = item.Value;
			VisionRefineTabCostItemData visionRefineTabCostItemData = new VisionRefineTabCostItemData();
			visionRefineTabCostItemData.IsChosen = e == CurrentCostType;
			visionRefineTabCostItemData.CostType = e;
			visionRefineTabCostItemData.TabTextId = value;
			visionRefineTabCostItemData.OnClick = () =>
			{
				CurrentCostTypeInternal = e;
				OnClickRefreshCostTab(e);
				RefreshList(MetaAllDataCache);
				if (OnCostTabChangeCallback != null)
				{
					OnCostTabChangeCallback();
				}
			};
			list.Add(visionRefineTabCostItemData);
		}
		return list;
	}

	private void OnClickRefreshCostTab(EVisionRefineCostType current)
	{
		if (CostTabLayout == null)
		{
			return;
		}
		foreach (VisionRefineTabCostItem layoutItem in CostTabLayout.GetLayoutItemList())
		{
			if (layoutItem.CheckChosen(current))
			{
				layoutItem.OnSelected(fireEvent: false);
			}
			else
			{
				layoutItem.OnDeselected(fireEvent: false);
			}
		}
	}

	protected override void OnAfterShow()
	{
		OnAddEventListener();
	}

	protected override void OnBeforeHide()
	{
		OnRemoveEventListener();
	}

	protected void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, int>(EEventName.OnSelectItemAdd, OnEventClickItem);
	}

	protected void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnSelectItemAdd, (Delegate)new Action<int, int>(OnEventClickItem));
	}

	public UUIItem GetFilterToggleItem()
	{
		return FilterEntrance.GetFilterToggleItem();
	}
}
