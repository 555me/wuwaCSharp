using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Dango;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoAbyssPluginEquipView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		BtnClose,
		TextTypeCount,
		BtnRecovery,
		ItemTipsItem,
		PluginScrollView,
		PluginItem,
		EmptyItem,
		FilterSortEntrance,
		PluginItemPanel,
		AttributeContent,
		AttributeItem,
		AttributeScroller,
		AttributeEmptyItem,
		BtnMask,
		TextMax
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoAbyssPluginEquipView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoAbyssPluginEquipView dangoAbyssPluginEquipView = _003C_003E4__this;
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
						goto IL_016f;
					}
					dangoAbyssPluginEquipView.ViewModel = dangoAbyssPluginEquipView.OpenParam as PluginEquipViewModel;
					dangoAbyssPluginEquipView.PluginPanel = new PluginPanel();
					dangoAbyssPluginEquipView.PluginPanel.ViewModel = dangoAbyssPluginEquipView.ViewModel;
					new List<UniTask>().Add(dangoAbyssPluginEquipView.PluginPanel.CreateThenShowByActorAsync(((UActorComponent)dangoAbyssPluginEquipView.GetItem(8)).GetOwner()));
					dangoAbyssPluginEquipView.TipsComponent = new ItemTipsComponentContentComponent();
					val2 = dangoAbyssPluginEquipView.TipsComponent.CreateByActorAsync(((UActorComponent)dangoAbyssPluginEquipView.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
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
				dangoAbyssPluginEquipView.AttributeScroll = new DynamicScrollView<DangoAbyssAttributeParentItem, DangoAbyssAttributeBaseItem, DangoAbyssDefine.EquipViewAttributeData>(dangoAbyssPluginEquipView.GetUIDynScrollViewComponent(11), dangoAbyssPluginEquipView.GetItem(10), new DangoAbyssAttributeBaseItem(), dangoAbyssPluginEquipView.OnCreateAttributeItem);
				val2 = dangoAbyssPluginEquipView.AttributeScroll.Init();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
					return;
				}
				goto IL_016f;
				IL_016f:
				val.GetResult();
				UUILoopScrollViewComponent? loopScrollViewComponent = dangoAbyssPluginEquipView.GetLoopScrollViewComponent(4);
				AActor owner = ((UActorComponent)dangoAbyssPluginEquipView.GetItem(5)).GetOwner();
				dangoAbyssPluginEquipView.ItemScroll = new LoopScrollView<DangoAbyssItemMediumItemGrid, AbyssPluginItemInfo>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), dangoAbyssPluginEquipView.CreateGridItem);
				dangoAbyssPluginEquipView.FilterSortEntrance = new FilterSortEntrance<AbyssPluginItemInfo>(dangoAbyssPluginEquipView.GetItem(7), dangoAbyssPluginEquipView.OnFilterSortRefresh);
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

	private PluginPanel? PluginPanel;

	private LoopScrollView<DangoAbyssItemMediumItemGrid, AbyssPluginItemInfo>? ItemScroll;

	private ItemTipsComponentContentComponent? TipsComponent;

	private FilterSortEntrance<AbyssPluginItemInfo>? FilterSortEntrance;

	private DynamicScrollView<DangoAbyssAttributeParentItem, DangoAbyssAttributeBaseItem, DangoAbyssDefine.EquipViewAttributeData>? AttributeScroll;

	private PluginEquipViewModel? ViewModel;

	private List<DangoAbyssDefine.EquipViewAttributeData> AttributeScrollData = new List<DangoAbyssDefine.EquipViewAttributeData>();

	private List<AbyssPluginItemInfo> DataAfterFilter = new List<AbyssPluginItemInfo>();

	private int LastSlotIndexForList = -1;

	private List<int> CurEquipListForGuide = new List<int>();

	private int GuideValidAttrIndexCache = -1;

	private int GuideInvalidAttrIndexCache = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUILoopScrollViewComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIDynScrollViewComponent)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnClickClose)),
			(2, new Action(OnClickBtnRecovery))
		};
	}

	public override bool GetBgmSwitch()
	{
		return !DangoAbyssModel.Instance.CheckIfInSmallWorldInstance();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private DangoAbyssItemMediumItemGrid CreateGridItem()
	{
		DangoAbyssItemMediumItemGrid dangoAbyssItemMediumItemGrid = new DangoAbyssItemMediumItemGrid();
		dangoAbyssItemMediumItemGrid.BindOnExtendToggleStateChanged(OnClickItem);
		dangoAbyssItemMediumItemGrid.BindOnCanExecuteChange(OnCanExecuteChange);
		return dangoAbyssItemMediumItemGrid;
	}

	protected override void OnBeforeShow()
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		ViewModel.SetPluginItem(null, notNotify: true);
		ViewModel.Bind(OnDataUpdate);
		AttributeScrollData = new List<DangoAbyssDefine.EquipViewAttributeData>();
		LastSlotIndexForList = ViewModel.GetSlotIndex();
		int dangoId = ViewModel.GetDangoId();
		Log.Instance.Info((ELogModule)199, (ELogAuthor)76, "打开装备页", new ReadOnlySpan<(string, object)>(("dangoId", (object)dangoId)));
		bool recoveryAvailable = DangoAbyssModel.Instance.GetRecoveryAvailable();
		((ULGUIBehaviour)GetButton(2)).RootUIComp.Get().SetUIActive(recoveryAvailable);
		SetButtonUiActive(13, value: false);
		RefreshAll();
		AbyssDangoRoleData dangoAbyssRoleData = DangoAbyssModel.Instance.GetDangoAbyssRoleData(dangoId);
		CurEquipListForGuide = ((dangoAbyssRoleData == null) ? new List<int>() : new List<int>(dangoAbyssRoleData.GetEquipItems()));
	}

	private void OnDataUpdate(EPluginEquipViewData key)
	{
		switch (key)
		{
		case EPluginEquipViewData.DangoId:
			OnDangoIdUpdate();
			break;
		case EPluginEquipViewData.SlotIndex:
			OnSlotIndexUpdate();
			break;
		case EPluginEquipViewData.PluginItem:
			OnPluginItemUpdate();
			break;
		}
	}

	protected override void OnBeforeDestroy()
	{
		ViewModel.SetSlotIndex(-1, notNotify: true);
		ViewModel.SetPluginItem(null, notNotify: true);
		ViewModel.UnBind(OnDataUpdate);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnAbyssRoleInfoUpdate, (Action)OnEventRoleUpdate);
		EventSystem.Instance.Add<int>(EEventName.OnItemFuncValueChange, OnEventItemFuncValueChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnAbyssRoleInfoUpdate, (Action)OnEventRoleUpdate);
		EventSystem.Instance.Remove(EEventName.OnItemFuncValueChange, (Delegate)new Action<int>(OnEventItemFuncValueChange));
	}

	private void RefreshAll()
	{
		RefreshPlugin();
		RefreshList();
		RefreshAttribute();
		RefreshTipsComponent();
	}

	private void RefreshPlugin()
	{
		PluginPanel.Refresh();
	}

	private void RefreshList()
	{
		int slotIndex = ViewModel.GetSlotIndex();
		AbyssPluginItemInfo[] pluginItemListBySlotIndex = DangoAbyssModel.Instance.GetPluginItemListBySlotIndex(slotIndex);
		int dangoId = ViewModel.GetDangoId();
		FilterSortEntrance.UpdateData(EFilterSortGroupId.DangoAbyssPluginEquip, new List<AbyssPluginItemInfo>(pluginItemListBySlotIndex), dangoId);
	}

	private void RefreshAttribute()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		int dangoId = ViewModel.GetDangoId();
		if (DangoAbyssModel.Instance.GetDangoAbyssRoleData(dangoId) == null)
		{
			GetItem(12).SetUIActive(true);
			((ULGUIBehaviour)GetUIDynScrollViewComponent(11)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		GetItem(12).SetUIActive(false);
		((ULGUIBehaviour)GetUIDynScrollViewComponent(11)).RootUIComp.Get().SetUIActive(true);
		List<DangoAbyssDefine.EquipViewAttributeData> equipViewAttributeDataById = DangoAbyssModel.Instance.GetEquipViewAttributeDataById(dangoId);
		equipViewAttributeDataById = (AttributeScrollData = DangoAbyssModel.Instance.SetEquipViewAttributeType(AttributeScrollData, equipViewAttributeDataById));
		AttributeScroll.RefreshByData(equipViewAttributeDataById.ToArray());
	}

	private void RefreshTipsComponent()
	{
		AbyssPluginItemInfo pluginItem = ViewModel.GetPluginItem();
		if (pluginItem == null)
		{
			TipsComponent.SetUiActive(visibility: false);
			return;
		}
		int configId = pluginItem.GetConfigId();
		int slotIndex = ViewModel.GetSlotIndex();
		int dangoId = ViewModel.GetDangoId();
		ItemTipsData tipsDataByPram = ItemTipsComponentUtilTool.GetTipsDataByPram(DangoAbyssModel.Instance.GetPluginItemTipsData(configId, pluginItem.GetUniqueId(), slotIndex, dangoId));
		TipsComponent.Refresh(tipsDataByPram);
		TipsComponent.SetUiActive(visibility: true);
	}

	private void RefreshAfterFilterSort(bool keepPosition)
	{
		List<AbyssPluginItemInfo> dataAfterFilter = DataAfterFilter;
		GetItem(6).SetUIActive(dataAfterFilter.Count <= 0);
		int slotIndex = ViewModel.GetSlotIndex();
		int count = dataAfterFilter.Count;
		int num = DangoAbyssModel.Instance.GetAllPluginItemList().Length;
		string slotTypeTextIdBySlotIndex = DangoAbyssModel.Instance.GetSlotTypeTextIdBySlotIndex(slotIndex);
		LguiUtil.Instance.TrySetLocalTextNew(GetText(1), slotTypeTextIdBySlotIndex, new _003C_003Ez__ReadOnlySingleElementList<object>(count));
		int pluginItemPackageCapacity = DangoAbyssModel.Instance.GetPluginItemPackageCapacity();
		LguiUtil.Instance.TrySetLocalTextNew(GetText(14), "Text_DangoPluginItemCapacity_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, pluginItemPackageCapacity }));
		ItemScroll.RefreshByData(dataAfterFilter, keepPosition);
	}

	private void SelectAfterFilter(bool keepPosition)
	{
		List<AbyssPluginItemInfo> dataAfterFilter = DataAfterFilter;
		if (GetSelectIndex() < 0)
		{
			AbyssPluginItemInfo pluginItem = ((dataAfterFilter.Count > 0) ? dataAfterFilter[0] : null);
			ViewModel.SetPluginItem(pluginItem);
		}
		ItemScroll.DeselectCurrentGridProxy();
		int selectIndex = GetSelectIndex();
		ItemScroll.SelectGridProxy(selectIndex);
		if (!keepPosition)
		{
			ScrollToSelect();
		}
	}

	private void ScrollToSelect()
	{
		int selectIndex = GetSelectIndex();
		if (selectIndex >= 0)
		{
			ItemScroll.ScrollToGridIndex(selectIndex);
		}
	}

	private void OnFilterSortRefresh(List<AbyssPluginItemInfo> list, bool _1, EFilterSortType _2)
	{
		DataAfterFilter = list;
		RefreshTipsComponent();
		RefreshAfterFilterSort(keepPosition: false);
		SelectAfterFilter(keepPosition: false);
	}

	private void OnDangoIdUpdate()
	{
		RefreshAll();
	}

	private void OnSlotIndexUpdate()
	{
		int slotIndex = ViewModel.GetSlotIndex();
		Log.Instance.Info((ELogModule)199, (ELogAuthor)76, "EquipView OnSlotIndexUpdate", new ReadOnlySpan<(string, object)>(("index", (object)slotIndex)));
		RefreshPlugin();
		int dangoId = ViewModel.GetDangoId();
		int pluginItemIncIdBySlotIndex = DangoAbyssModel.Instance.GetPluginItemIncIdBySlotIndex(dangoId, slotIndex);
		if (pluginItemIncIdBySlotIndex > 0)
		{
			AbyssPluginItemInfo pluginItemInfoById = DangoAbyssModel.Instance.GetPluginItemInfoById(pluginItemIncIdBySlotIndex);
			AbyssPluginItemInfo pluginItem = ViewModel.GetPluginItem();
			if (pluginItem != null && pluginItem.GetUniqueId() != pluginItemInfoById.GetUniqueId())
			{
				ItemScroll.DeselectCurrentGridProxy();
			}
			ViewModel.SetPluginItem(pluginItemInfoById, notNotify: true);
		}
		if (DangoAbyssModel.Instance.GetIfSlotTypeChange(LastSlotIndexForList, slotIndex))
		{
			RefreshList();
		}
		else
		{
			RefreshAfterFilterSort(pluginItemIncIdBySlotIndex <= 0);
			SelectAfterFilter(pluginItemIncIdBySlotIndex <= 0);
		}
		LastSlotIndexForList = slotIndex;
		RefreshTipsComponent();
	}

	private void OnPluginItemUpdate()
	{
		ItemScroll.DeselectCurrentGridProxy();
		int selectIndex = GetSelectIndex();
		ItemScroll.SelectGridProxy(selectIndex);
		ItemScroll.RefreshAllGridProxies();
		RefreshTipsComponent();
	}

	private void OnEventRoleUpdate()
	{
		List<int> oldEquipList = CurEquipListForGuide;
		RefreshPlugin();
		ItemScroll.RefreshAllGridProxies();
		RefreshAttribute();
		RefreshTipsComponent();
		int dangoId = ViewModel.GetDangoId();
		AbyssDangoRoleData dangoAbyssRoleData = DangoAbyssModel.Instance.GetDangoAbyssRoleData(dangoId);
		CurEquipListForGuide = ((dangoAbyssRoleData == null) ? new List<int>() : new List<int>(dangoAbyssRoleData.GetEquipItems()));
		if (CurEquipListForGuide.Exists((int item) => !oldEquipList.Contains(item)) || oldEquipList.Exists((int item) => !CurEquipListForGuide.Contains(item)))
		{
			GuideController.Instance.TryFinishRunningGuides();
			GuideValidAttrIndexCache = GetValidAttrChangeIndex();
			GuideInvalidAttrIndexCache = GetInvalidAttrIndex();
			EventSystem.Instance.Emit(EEventName.OnAbyssPluginEquipAttrRefresh, GuideInvalidAttrIndexCache > -1, GuideValidAttrIndexCache > -1);
		}
	}

	private void OnEventItemFuncValueChange(int uniqueId)
	{
		int indexById = GetIndexById(uniqueId, -1);
		if (indexById >= 0)
		{
			ItemScroll.RefreshGridProxy(indexById);
		}
	}

	private void OnClickClose()
	{
		ViewModel.UnBind(OnDataUpdate);
		CloseMe();
	}

	private void OnClickBtnRecovery()
	{
		if (DangoAbyssModel.Instance.GetRecoveryAvailable())
		{
			UiManager.Instance.OpenView(EUiViewName.DangoAbyssPluginRecoveryView, ViewModel);
		}
	}

	private DangoAbyssAttributeParentItem OnCreateAttributeItem(DangoAbyssDefine.EquipViewAttributeData data, UUIItem uiItem, int index)
	{
		return new DangoAbyssAttributeParentItem();
	}

	private int GetSelectIndex()
	{
		AbyssPluginItemInfo pluginItem = ViewModel.GetPluginItem();
		if (pluginItem == null)
		{
			return -1;
		}
		return GetIndexById(pluginItem.GetUniqueId(), pluginItem.GetConfigId());
	}

	private int GetIndexById(int incId, int itemId)
	{
		if (incId > 0 || itemId > 0)
		{
			for (int i = 0; i < DataAfterFilter.Count; i++)
			{
				AbyssPluginItemInfo abyssPluginItemInfo = DataAfterFilter[i];
				if (incId > 0)
				{
					if (abyssPluginItemInfo.GetUniqueId() == incId)
					{
						return i;
					}
				}
				else if (abyssPluginItemInfo.GetConfigId() == itemId)
				{
					return i;
				}
			}
		}
		return -1;
	}

	private void OnClickItem(MediumItemGridExtendCallback gridData)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		AbyssPluginItemInfo abyssPluginItemInfo = (AbyssPluginItemInfo)gridData.Data;
		AbyssPluginItemInfo? pluginItem = ViewModel.GetPluginItem();
		if (abyssPluginItemInfo.GetUniqueId() != pluginItem?.GetUniqueId() && (int)gridData.State == 1)
		{
			AbyssPluginItemInfo pluginItemInfoById = DangoAbyssModel.Instance.GetPluginItemInfoById(abyssPluginItemInfo.GetUniqueId());
			ViewModel.SetPluginItem(pluginItemInfoById);
		}
	}

	protected bool OnCanExecuteChange(object data, bool isForceSelected, EToggleState state)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		AbyssPluginItemInfo abyssPluginItemInfo = (AbyssPluginItemInfo)data;
		AbyssPluginItemInfo? pluginItem = ViewModel.GetPluginItem();
		bool num = abyssPluginItemInfo.GetUniqueId() == pluginItem?.GetUniqueId();
		bool flag = (int)state == 1;
		if (num)
		{
			return !flag;
		}
		return true;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		switch (configParams[0])
		{
		case "PluginSelect":
		{
			if (configParams.Length < 2)
			{
				return null;
			}
			if (!int.TryParse(configParams[1], out var result))
			{
				return null;
			}
			UUIItem val2 = ItemScroll?.GetGridByDisplayIndex(result);
			if (val2 == null)
			{
				return null;
			}
			return new UUIItem[2] { val2, val2 };
		}
		case "InvalidAttr":
		{
			int guideInvalidAttrIndexCache = GuideInvalidAttrIndexCache;
			UUIItem val = AttributeScroll?.GetGridByDisplayIndex(guideInvalidAttrIndexCache);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		case "ValidAttr":
		{
			int guideValidAttrIndexCache = GuideValidAttrIndexCache;
			UUIItem val3 = AttributeScroll?.GetGridByDisplayIndex(guideValidAttrIndexCache);
			if (val3 == null)
			{
				return null;
			}
			return new UUIItem[2] { val3, val3 };
		}
		case "DangoPlugin":
			return TipsComponent?.GetGuideUiItemAndUiItemForShowEx(configParams);
		default:
			return null;
		}
	}

	private int GetInvalidAttrIndex()
	{
		return AttributeScrollData.FindIndex((DangoAbyssDefine.EquipViewAttributeData data) => !data.IsValid && data.Tag != null);
	}

	private int GetValidAttrChangeIndex()
	{
		return AttributeScrollData.FindIndex((DangoAbyssDefine.EquipViewAttributeData data) => data.IsChange && data.IsValid);
	}
}
