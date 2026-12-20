using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Common.NumberSelect;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.MusicalInstrument;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

[GeneratePropertyAccessMethod(false, true, null)]
public class InventoryView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAllItemMainTypeButton_003Ed__99 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InventoryView _003C_003E4__this;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InventoryView inventoryView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(inventoryView.ProxyCreateTabItem, inventoryView.OnTypeButtonClicked, inventoryView.GetCommonData);
					inventoryView.TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(inventoryView.GetItem(1), data, inventoryView.OnClickedCloseButton);
					List<CommonTabItemData> tabItemData = inventoryView.GetTabItemData(inventoryView.ItemTypeList);
					UniTask val = inventoryView.TabComponent.RefreshTabItemAsync(tabItemData);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAllItemMainTypeButton_003Ed__99>(ref val2, ref this);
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
				inventoryView.TabComponent.SelectToggleByIndex(index, bIgnored: true);
				inventoryView.TabComponent.GetTabItemByIndex(1);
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
	private struct _003COnBeforeStartAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InventoryView _003C_003E4__this;

		private UUIItem _003CcurrencyItem2_003E5__2;

		private UUIItem _003CtipsItem_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_027c: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InventoryView inventoryView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				InventoryModel instance;
				int selectedTypeIndex;
				UUIItem item2;
				UUIExtendToggle? extendToggle;
				switch (num)
				{
				default:
				{
					UUIItem item = inventoryView.GetItem(9);
					_003CcurrencyItem2_003E5__2 = inventoryView.GetItem(10);
					inventoryView.CommonCurrencyItem1 = new CommonCurrencyItem();
					inventoryView.CommonCurrencyItem2 = new CommonCurrencyItem();
					_003CtipsItem_003E5__3 = inventoryView.GetItem(11);
					inventoryView.ItemTipsComponent = new ItemTipsWithButtonComponent();
					val2 = inventoryView.CommonCurrencyItem1.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_00d2;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d2;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0146;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ba;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0146:
					val.GetResult();
					val2 = inventoryView.ItemTipsComponent.CreateByActorAsync(((UActorComponent)_003CtipsItem_003E5__3).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_01ba;
					IL_00d2:
					val.GetResult();
					val2 = inventoryView.CommonCurrencyItem2.CreateByActorAsync(((UActorComponent)_003CcurrencyItem2_003E5__2).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_0146;
					IL_01ba:
					val.GetResult();
					inventoryView.InitItemTypeList();
					inventoryView.SelectTypeIndexByOpenParam();
					instance = InventoryModel.Instance;
					selectedTypeIndex = instance.GetSelectedTypeIndex();
					inventoryView.SelectedItemViewData = instance.GetSelectedItemData();
					inventoryView.SelectedItemIndex = 0;
					inventoryView.LevelSequencePlayer = new LevelSequencePlayer(inventoryView.RootItem);
					item2 = inventoryView.GetItem(19);
					inventoryView.NumberSelect = new NumberSelectComponent(item2);
					inventoryView.NumberSelect.SetMinValue(1);
					inventoryView.NumberSelect.SetUiActive(visibility: false);
					extendToggle = inventoryView.GetExtendToggle(18);
					if (extendToggle != null)
					{
						((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(false);
					}
					inventoryView.InitButtonRelationMap();
					val2 = inventoryView.CreateAllItemMainTypeButton(selectedTypeIndex);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__34>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				inventoryView.InitializePayShopCurrencyItem();
				inventoryView.InitializeItemScrollView();
				inventoryView.InitializeFilterSortComponent();
				inventoryView.RefreshTimeDilation();
				inventoryView.TabMarkPositions = new int[inventoryView.ItemTypeList.Count];
				inventoryView.TabMarkUniqueIds = new int[inventoryView.ItemTypeList.Count];
				UUIItem? item3 = inventoryView.GetItem(8);
				float width = item3.GetWidth();
				float height = item3.GetHeight();
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("宽度", width);
				buffer[1] = ("高度", height);
				instance2.Info((ELogModule)53, (ELogAuthor)38, "背包物品滚动框ViewPort尺寸：", (ReadOnlySpan<(string, object)>)buffer);
				inventoryView.RefreshCurrencyShow();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcurrencyItem2_003E5__2 = null;
				_003CtipsItem_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcurrencyItem2_003E5__2 = null;
			_003CtipsItem_003E5__3 = null;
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

	private ItemViewData? SelectedItemViewData;

	private int SelectedItemIndex;

	private readonly List<AccessPathButton> AccessPathButtonList = new List<AccessPathButton>();

	private LoopScrollView<InventoryMediumItemGrid, ItemViewData>? ItemScrollView;

	private FilterSortEntrance<ItemViewData>? FilterSortEntrance;

	private TimerHandle? RefreshCdTimerId;

	private readonly Dictionary<int, BuffItemData> CurrentCdItemMap = new Dictionary<int, BuffItemData>();

	private CommonCurrencyItem? CommonCurrencyItem1;

	private CommonCurrencyItem? CommonCurrencyItem2;

	private List<ItemViewData> ItemViewDataList = new List<ItemViewData>();

	private readonly Dictionary<int, HashSet<ItemViewData>> ItemViewDataMap = new Dictionary<int, HashSet<ItemViewData>>();

	private TabComponentWithCaptionItem<CommonTabItem>? TabComponent;

	private List<ItemMainType>? ItemTypeList;

	private LevelSequencePlayer? LevelSequencePlayer;

	private ItemTipsWithButtonComponent? ItemTipsComponent;

	protected Dictionary<ItemViewDefine.ETipsButtonType, IButtonInfo>? TipsButtonRelationMap;

	protected Dictionary<ItemViewDefine.ETipsButtonType, int>? TipsButtonIndexMap;

	private int[]? TabMarkPositions;

	private int[]? TabMarkUniqueIds;

	private ItemViewDefine.EItemOperationMode ViewMode;

	private NumberSelectComponent? NumberSelect;

	private bool IsReloadData;

	private bool IsReSelectType;

	private bool IsMaxCapacityViewShow;

	private bool IsMaxCapacityFlag;

	protected List<Dictionary<int, int>> InvalidItemTempList = new List<Dictionary<int, int>>();

	protected bool IsInvalidItemViewShow;

	private readonly List<ItemExpiredAutoConvertTipsViewDefine> CacheExpireShowDataList = new List<ItemExpiredAutoConvertTipsViewDefine>();

	protected bool IsExpireConvertItemViewShow;

	private ItemViewDefine.EDestroyViewMode DestroyViewMode;

	private readonly HashSet<ItemViewData> SelectItemSet = new HashSet<ItemViewData>();

	private bool IsRealPlayerInventory()
	{
		if (RecallQuestModel.Instance.IsInRecallInstance())
		{
			return false;
		}
		return true;
	}

	private bool ShouldHandlePlayerInventoryServerNotices()
	{
		return IsRealPlayerInventory();
	}

	public InventoryView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 24;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (21, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (22, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (23, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 7;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (13, new Action(OnClickedDestroyEnterButton));
		num++;
		span2[num] = (14, new Action(OnClickedDestroyExitButton));
		num++;
		span2[num] = (20, new Action(OnClickedDestroyExecuteButton));
		num++;
		span2[num] = (18, new Action<EToggleState>(OnClickedAllSelect));
		num++;
		span2[num] = (21, new Action(OnClickedManage));
		num++;
		span2[num] = (22, new Action(OnClickedRecovery));
		num++;
		span2[num] = (23, new Action(OnClickedPhantomPlan));
		BtnBindInfo = list2;
	}

	private void InitButtonRelationMap()
	{
		TipsButtonIndexMap = new Dictionary<ItemViewDefine.ETipsButtonType, int>();
		TipsButtonRelationMap = new Dictionary<ItemViewDefine.ETipsButtonType, IButtonInfo>();
		TipsButtonRelationMap.Add(ItemViewDefine.ETipsButtonType.Use, new ButtonInfo
		{
			Function = OnClickedUseItemButton,
			Text = "HotKeyText_UseItemTips_Name",
			Index = 0
		});
		TipsButtonRelationMap.Add(ItemViewDefine.ETipsButtonType.RouletteEquip, new ButtonInfo
		{
			Function = OnClickedSpecialItemFuncUseButton,
			Text = "Text_ButtonTextConfirm_Text",
			Index = 0
		});
		TipsButtonRelationMap.Add(ItemViewDefine.ETipsButtonType.WeaponCultivate, new ButtonInfo
		{
			Function = OnClickedWeaponCultivateButton,
			Text = "Text_BagFosterButton_Text",
			Index = 0
		});
		TipsButtonRelationMap.Add(ItemViewDefine.ETipsButtonType.VisionCultivate, new ButtonInfo
		{
			Function = OnClickedVisionCultivateButton,
			Text = "Text_BagFosterButton_Text",
			Index = 0
		});
		TipsButtonRelationMap.Add(ItemViewDefine.ETipsButtonType.FragmentMemory, new ButtonInfo
		{
			Function = OnClickFragmentMemoryButton,
			Text = "Text_FragmentMemoryButton_Text",
			Index = 0
		});
		TipsButtonRelationMap.Add(ItemViewDefine.ETipsButtonType.EquipBuffItem, new ButtonInfo
		{
			Function = OnClickedUseItemButton,
			Text = "Mask_Wear_01",
			Index = 0
		});
		TipsButtonRelationMap.Add(ItemViewDefine.ETipsButtonType.QuestReview, new ButtonInfo
		{
			Function = OnClickedQuestReviewButton,
			Text = "Item_70140005_UseTip",
			Index = 0
		});
		TipsButtonRelationMap.Add(ItemViewDefine.ETipsButtonType.ChineseZither, new ButtonInfo
		{
			Function = OnClickedChineseZitherButton,
			Text = "HotKeyText_UseItemTips_Name",
			Index = 0
		});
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

	private void RefreshCurrencyShow()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (CommonCurrencyItem1 != null && CommonCurrencyItem2 != null && InventoryModel.Instance.SupportInventoryViewShowCurrency())
		{
			UniTaskExtensions.Forget<bool>(CommonCurrencyItem1.ShowAsync());
			UniTaskExtensions.Forget<bool>(CommonCurrencyItem2.ShowAsync());
		}
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Emit(EEventName.OnVisionRefineSubNeedAck);
	}

	protected override void OnAfterPlayStartSequence()
	{
		int selectedIndex = TabComponent.GetSelectedIndex();
		TabComponent.ScrollToToggleByIndex(selectedIndex);
	}

	protected override void OnBeforeShow()
	{
		int selectedTypeIndex = InventoryModel.Instance.GetSelectedTypeIndex();
		TabComponent.SelectToggleByIndex(selectedTypeIndex, bIgnored: true);
		SelectedItemTypeHandle(selectedTypeIndex);
	}

	protected override void OnAfterShow()
	{
		RefreshAllItemList();
		RequestInvalidItemInfo();
	}

	protected override void OnBeforeDestroy()
	{
		foreach (AccessPathButton accessPathButton in AccessPathButtonList)
		{
			accessPathButton.Destroy();
		}
		RemoveItemCdTimer();
		ClearAllItemViewData();
		AccessPathButtonList.Clear();
		SelectedItemIndex = 0;
		SelectedItemViewData = null;
		ItemScrollView = null;
		FilterSortEntrance.Destroy();
		CommonCurrencyItem1.Destroy();
		CommonCurrencyItem1 = null;
		CommonCurrencyItem2.Destroy();
		CommonCurrencyItem2 = null;
		ItemTipsComponent.Destroy();
		ItemTipsComponent = null;
		TabMarkPositions = null;
		TabMarkUniqueIds = null;
		if (TabComponent != null)
		{
			TabComponent.Destroy();
			TabComponent = null;
		}
		InventoryModel instance = InventoryModel.Instance;
		instance.SaveNewCommonItemConfigIdList();
		instance.SaveNewAttributeItemUniqueIdList();
		instance.SaveRedDotCommonItemConfigIdList();
		instance.SaveRedDotAttributeItemUniqueIdList();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlyList<WeaponItem>, bool, bool>(EEventName.OnAddWeaponItemList, OnAddWeaponItemList);
		EventSystem.Instance.Add<IReadOnlyList<PhantomItem>, bool>(EEventName.OnAddPhantomItemList, OnAddPhantomItemList);
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.OnRemoveWeaponItem, OnRemoveWeaponItem);
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.OnRemovePhantomItem, OnRemovePhantomItem);
		EventSystem.Instance.Add(EEventName.OnPhantomItemUpdate, (Action)OnPhantomItemUpdate);
		EventSystem.Instance.Add<int>(EEventName.OnItemFuncValueChange, OnItemFuncValueChange);
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.OnItemFuncValueBatchChange, OnItemFuncValueBatchChange);
		EventSystem.Instance.Add<int, long, int>(EEventName.OnUseBuffItem, OnUseBuffItem);
		EventSystem.Instance.Add<int, bool>(EEventName.OnEquipBuffItemUpdate, OnEquipBuffItemUpdate);
		EventSystem.Instance.Add<int, int>(EEventName.OnItemUse, OnItemUse);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Add(EEventName.TriggerUiTimeDilation, (Action)OnChangedTimeScale);
		EventSystem.Instance.Add<int?>(EEventName.OnSpecialItemUpdate, OnSpecialItemUpdate);
		EventSystem.Instance.Add<Dictionary<int, int>>(EEventName.NotifyInvalidItem, OnNotifyInvalidItem);
		EventSystem.Instance.Add<IReadOnlyList<TItem>, IReadOnlyList<TItem>>(EEventName.NotifyExpireConvertItem, OnNotifyExpireConvertItem);
		EventSystem.Instance.Add(EEventName.RoleDevTargetRoleIdChange, (Action)OnRoleDevelopInventoryRefresh);
		EventSystem.Instance.Add(EEventName.RoleDevelopNeedItemsChanged, (Action)OnRoleDevelopInventoryRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnAddWeaponItemList, (Delegate)new Action<IReadOnlyList<WeaponItem>, bool, bool>(OnAddWeaponItemList));
		EventSystem.Instance.Remove(EEventName.OnAddPhantomItemList, (Delegate)new Action<IReadOnlyList<PhantomItem>, bool>(OnAddPhantomItemList));
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountAnyChange, (Delegate)new Action<int, int>(OnCommonItemCountAnyChange));
		EventSystem.Instance.Remove(EEventName.OnRemoveWeaponItem, (Delegate)new Action<IReadOnlyList<int>>(OnRemoveWeaponItem));
		EventSystem.Instance.Remove(EEventName.OnRemovePhantomItem, (Delegate)new Action<IReadOnlyList<int>>(OnRemovePhantomItem));
		EventSystem.Instance.Remove(EEventName.OnPhantomItemUpdate, (Action)OnPhantomItemUpdate);
		EventSystem.Instance.Remove(EEventName.OnItemFuncValueChange, (Delegate)new Action<int>(OnItemFuncValueChange));
		EventSystem.Instance.Remove(EEventName.OnItemFuncValueBatchChange, (Delegate)new Action<IReadOnlyList<int>>(OnItemFuncValueBatchChange));
		EventSystem.Instance.Remove(EEventName.OnUseBuffItem, (Delegate)new Action<int, long, int>(OnUseBuffItem));
		EventSystem.Instance.Remove(EEventName.OnEquipBuffItemUpdate, (Delegate)new Action<int, bool>(OnEquipBuffItemUpdate));
		EventSystem.Instance.Remove(EEventName.OnItemUse, (Delegate)new Action<int, int>(OnItemUse));
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
		EventSystem.Instance.Remove(EEventName.TriggerUiTimeDilation, (Action)OnChangedTimeScale);
		EventSystem.Instance.Remove(EEventName.OnSpecialItemUpdate, (Delegate)new Action<int?>(OnSpecialItemUpdate));
		EventSystem.Instance.Remove(EEventName.NotifyInvalidItem, (Delegate)new Action<Dictionary<int, int>>(OnNotifyInvalidItem));
		EventSystem.Instance.Remove(EEventName.NotifyExpireConvertItem, (Delegate)new Action<IReadOnlyList<TItem>, IReadOnlyList<TItem>>(OnNotifyExpireConvertItem));
		EventSystem.Instance.Remove(EEventName.RoleDevTargetRoleIdChange, (Action)OnRoleDevelopInventoryRefresh);
		EventSystem.Instance.Remove(EEventName.RoleDevelopNeedItemsChanged, (Action)OnRoleDevelopInventoryRefresh);
	}

	private void TryActivateRefreshItemCdTimer()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		CurrentCdItemMap.Clear();
		BuffItemModel.Instance.GetInCdBuffItemMap(CurrentCdItemMap);
		if (CurrentCdItemMap.Count <= 0)
		{
			RemoveItemCdTimer();
			return;
		}
		RefreshItemCdTime();
		if (!TimerSystem.GameplayTimeInstance.Has(RefreshCdTimerId))
		{
			RefreshCdTimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnRefreshCdDisplay, 500f, 1f, (Stat)null, (string)null, true);
		}
		RefreshTimeDilation();
	}

	private void RemoveItemCdTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(RefreshCdTimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(RefreshCdTimerId);
		}
		RefreshCdTimerId = null;
	}

	private void OnRefreshCdDisplay(float delta)
	{
		RefreshItemCdTime();
	}

	private void RefreshItemCdTime()
	{
		List<int> list = new List<int>();
		foreach (BuffItemData value in CurrentCdItemMap.Values)
		{
			int itemConfigId = value.ItemConfigId;
			for (int i = 0; i < ItemViewDataList.Count; i++)
			{
				if (ItemViewDataList[i].GetConfigId() == itemConfigId && ItemScrollView.IsGridDisplaying(i))
				{
					ItemScrollView.UnsafeGetGridProxy(i)?.RefreshCoolDown();
				}
			}
			if (value.GetBuffItemRemainCdTime() <= 0.0)
			{
				list.Add(itemConfigId);
			}
		}
		foreach (int item in list)
		{
			CurrentCdItemMap.Remove(item);
			if (item == SelectedItemViewData.GetConfigId())
			{
				SetTipsButtonEnableByType(ItemViewDefine.ETipsButtonType.Use, bEnable: true);
			}
		}
	}

	private void RequestInvalidItemInfo()
	{
		if (ShouldHandlePlayerInventoryServerNotices())
		{
			InventoryController.Instance.InvalidItemCheckRequest();
		}
	}

	private void OnNotifyInvalidItem(Dictionary<int, int> itemMap)
	{
		if (ShouldHandlePlayerInventoryServerNotices())
		{
			if (!IsInvalidItemViewShow)
			{
				ShowInvalidItemConfirmBox(itemMap);
			}
			else
			{
				InvalidItemTempList.Add(itemMap);
			}
		}
	}

	private void CheckInvalidItem()
	{
		if (InvalidItemTempList.Count > 0)
		{
			List<Dictionary<int, int>> invalidItemTempList = InvalidItemTempList;
			Dictionary<int, int> itemMap = invalidItemTempList[invalidItemTempList.Count - 1];
			InvalidItemTempList.RemoveAt(InvalidItemTempList.Count - 1);
			ShowInvalidItemConfirmBox(itemMap);
		}
	}

	private void ShowInvalidItemConfirmBox(Dictionary<int, int> itemMap)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ItemInvalidTips);
		confirmBoxDataNew.IsMultipleView = true;
		confirmBoxDataNew.ItemIdMap = itemMap;
		confirmBoxDataNew.SetCloseFunction(() =>
		{
			IsInvalidItemViewShow = false;
			CheckInvalidItem();
		});
		IsInvalidItemViewShow = true;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnNotifyExpireConvertItem(IReadOnlyList<TItem> beforeItemList, IReadOnlyList<TItem> afterItemList)
	{
		if (ShouldHandlePlayerInventoryServerNotices())
		{
			ItemExpiredAutoConvertTipsViewDefine itemExpiredAutoConvertTipsViewDefine = new ItemExpiredAutoConvertTipsViewDefine();
			itemExpiredAutoConvertTipsViewDefine.BeforeItemList = beforeItemList;
			itemExpiredAutoConvertTipsViewDefine.AfterItemList = afterItemList;
			itemExpiredAutoConvertTipsViewDefine.TitleText = "AutoConvertText_1";
			itemExpiredAutoConvertTipsViewDefine.BeforeTitleText = "AutoConvertText_2";
			itemExpiredAutoConvertTipsViewDefine.AfterTitleText = "AutoConvertText_3";
			itemExpiredAutoConvertTipsViewDefine.OnConfirmCallBack = (int _) =>
			{
				CheckExpireConvertItem();
			};
			CacheExpireShowDataList.Add(itemExpiredAutoConvertTipsViewDefine);
			CheckExpireConvertItem();
		}
	}

	private void CheckExpireConvertItem()
	{
		if (CacheExpireShowDataList.Count > 0)
		{
			ItemExpiredAutoConvertTipsViewDefine data = CacheExpireShowDataList[CacheExpireShowDataList.Count - 1];
			CacheExpireShowDataList.RemoveAt(CacheExpireShowDataList.Count - 1);
			ShowExpireConvertItemConfirmBox(data);
		}
	}

	private void ShowExpireConvertItemConfirmBox(ItemExpiredAutoConvertTipsViewDefine data)
	{
		UiManager.Instance.OpenView(EUiViewName.ItemExpiredAutoConvertTipsView, data);
	}

	private void OnClickedDestroyExitButton()
	{
		if (ViewMode == ItemViewDefine.EItemOperationMode.Destruction)
		{
			SetViewMode(ItemViewDefine.EItemOperationMode.Normal);
		}
	}

	private void OnClickedDestroyEnterButton()
	{
		if (ViewMode == ItemViewDefine.EItemOperationMode.Normal)
		{
			SetViewMode(ItemViewDefine.EItemOperationMode.Destruction);
		}
	}

	private void OnClickedUseItemButton(int _)
	{
		InventoryModel instance = InventoryModel.Instance;
		ItemViewData selectedItemData = instance.GetSelectedItemData();
		if (selectedItemData != null)
		{
			RemoveItemViewNewFlag(selectedItemData);
			if (selectedItemData.GetRedDotDisableRule() == InventoryDefine.ERedDotDisableRule.AfterUse)
			{
				RemoveItemViewRedDot(selectedItemData);
			}
			InventoryDefine.EItemDataType itemDataType = selectedItemData.GetItemDataType();
			if (itemDataType == InventoryDefine.EItemDataType.CommonItem)
			{
				instance.SaveNewCommonItemConfigIdList();
				instance.SaveRedDotCommonItemConfigIdList();
			}
			else
			{
				instance.SaveNewAttributeItemUniqueIdList();
				instance.SaveRedDotAttributeItemUniqueIdList();
			}
			int num = ItemViewDataList.IndexOf(selectedItemData);
			if (num >= 0)
			{
				ItemScrollView.RefreshGridProxy(num);
			}
			SetTipsButtonRedDotVisibleByType(ItemViewDefine.ETipsButtonType.Use, bVisible: false);
			RefreshSameConfigIdItemView(selectedItemData);
			if (itemDataType == InventoryDefine.EItemDataType.CalabashSkinItem)
			{
				SkinController.Instance.SkipToCalabashSkinView(selectedItemData.GetConfigId());
			}
			else
			{
				InventoryController.Instance.TryUseItem(selectedItemData.GetConfigId());
			}
		}
	}

	private void OnClickedSpecialItemFuncUseButton(int _)
	{
		InventoryModel instance = InventoryModel.Instance;
		ItemViewData selectedItemData = instance.GetSelectedItemData();
		if (selectedItemData != null)
		{
			RemoveItemViewNewFlag(selectedItemData);
			if (selectedItemData.GetRedDotDisableRule() == InventoryDefine.ERedDotDisableRule.AfterUse)
			{
				RemoveItemViewRedDot(selectedItemData);
			}
			if (selectedItemData.GetItemDataType() == InventoryDefine.EItemDataType.CommonItem)
			{
				instance.SaveNewCommonItemConfigIdList();
				instance.SaveRedDotCommonItemConfigIdList();
			}
			else
			{
				instance.SaveNewAttributeItemUniqueIdList();
				instance.SaveRedDotAttributeItemUniqueIdList();
			}
			RefreshSameConfigIdItemView(selectedItemData);
			if (SpecialItemController.Instance.AutoEquipOrUnEquipSpecialItem(selectedItemData.GetConfigId()))
			{
				UiManager.Instance.ResetToBattleView();
			}
		}
	}

	private void OnClickedWeaponCultivateButton(int _)
	{
		ItemViewData selectedItemData = InventoryModel.Instance.GetSelectedItemData();
		if (selectedItemData != null)
		{
			SkipTaskManager.Run(ESkipName.SkipToWeaponRoot, selectedItemData.GetUniqueId());
		}
	}

	private void OnClickedVisionCultivateButton(int _)
	{
		ItemViewData selectedItemData = InventoryModel.Instance.GetSelectedItemData();
		if (selectedItemData != null)
		{
			SkipTaskManager.Run(ESkipName.SkipToVisionIntensifyView, selectedItemData.GetUniqueId());
		}
	}

	private void OnClickFragmentMemoryButton(int _)
	{
		FragmentMemoryController.Instance.OpenFragmentMemoryView();
	}

	private void OnClickedPhantomPlan()
	{
		InventoryController.Instance.OpenManageConfigNewView();
	}

	private void OnClickedCloseButton()
	{
		UiManager.Instance.CloseView(EUiViewName.InventoryView);
		if (UiManager.Instance.IsViewShow(EUiViewName.PowerView))
		{
			UiManager.Instance.CloseView(EUiViewName.PowerView);
		}
	}

	private void OnClickedQuestReviewButton(int _)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = SpecialItemConfig.Instance.GetConfig(SelectedItemViewData?.GetConfigId() ?? 0);
		if (!config.HasValue)
		{
			return;
		}
		SpecialItem value = config.Value;
		int result = 0;
		if (value.ParametersLength > 0)
		{
			string text = value.Parameters(0);
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out result);
			}
		}
		QuestReviewController.Instance.OpenQuestReview(result);
	}

	private void OnClickedChineseZitherButton(int _)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		ItemInfo value = InventoryConfig.Instance.GetItemConfig(80700051).Value;
		int restrictConditionGroupId = value.RestrictConditionGroupId;
		if (restrictConditionGroupId > 0 && LevelGeneralController.Instance.CheckCondition(restrictConditionGroupId.ToString(), null, false))
		{
			string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(restrictConditionGroupId);
			if (conditionGroupHintText != null)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId(conditionGroupHintText);
			}
		}
		else
		{
			UniTaskExtensions.Forget(MusicalInstrumentController.Instance.Enter(new MusicalInstrumentEnterParam
			{
				Type = (EInstrumentType)0
			}));
		}
	}

	private void OnAddWeaponItemList(IReadOnlyList<WeaponItem> weaponItem, bool bAddFromRole, bool bShowNewTips)
	{
		RefreshInventoryView();
	}

	private void OnAddPhantomItemList(IReadOnlyList<PhantomItem> weaponItem, bool isCatch)
	{
		RefreshInventoryView();
	}

	private void OnCommonItemCountAnyChange(int configId, int count)
	{
		RefreshInventoryView();
	}

	private void OnRoleDevelopInventoryRefresh()
	{
		RefreshInventoryView();
	}

	private void OnRemoveWeaponItem(IReadOnlyList<int> uniqueIdList)
	{
		RefreshInventoryView();
	}

	private void OnRemovePhantomItem(IReadOnlyList<int> uniqueIdList)
	{
		RefreshInventoryView();
	}

	private void OnPhantomItemUpdate()
	{
		RefreshInventoryView();
	}

	private void OnUseBuffItem(int itemConfigId, long endCdTimeStamp, int useCount)
	{
		TryActivateRefreshItemCdTimer();
		if (BuffItemConfig.Instance.IsBuffItem(itemConfigId))
		{
			double buffItemRemainCdTime = BuffItemModel.Instance.GetBuffItemRemainCdTime(itemConfigId);
			SetTipsButtonEnableByType(ItemViewDefine.ETipsButtonType.Use, buffItemRemainCdTime <= 0.0);
		}
	}

	private void OnEquipBuffItemUpdate(int itemConfigId, bool equipped)
	{
		if (SelectedItemViewData != null)
		{
			ItemDataBase itemDataBase = SelectedItemViewData.GetItemDataBase();
			if (itemDataBase.IsBuffEquipItem())
			{
				RefreshBuffEquipItemFunction(itemDataBase);
			}
		}
	}

	private void OnItemUse(int configId, int useCount)
	{
	}

	private void RefreshInventoryView()
	{
		SetViewMode(ViewMode);
		RefreshAllItemList();
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.UseBuffItemView))
		{
			LevelSequencePlayer.StopSequenceByKey("Tc");
			LevelSequencePlayer.PlaySequencePurely("Tc", blockClick: false, playReverse: true);
			ItemViewData itemViewData = ItemViewDataList[SelectedItemIndex];
			if (itemViewData != null)
			{
				SelectedItem(itemViewData);
			}
		}
	}

	private void OnChangedTimeScale()
	{
		RefreshTimeDilation();
	}

	private void RefreshTimeDilation()
	{
		if (TimerSystem.GameplayTimeInstance.Has(RefreshCdTimerId))
		{
			float timeDilation = Time.Instance.TimeDilation;
			if (!(timeDilation <= 0f))
			{
				TimerSystem.GameplayTimeInstance.ChangeDilation(RefreshCdTimerId, timeDilation, (string)null);
			}
		}
	}

	private void OnItemFuncValueChange(int uniqueId)
	{
		AttributeItemData attributeItemData = InventoryModel.Instance.GetAttributeItemData(uniqueId);
		if (attributeItemData == null)
		{
			return;
		}
		for (int i = 0; i < ItemViewDataList.Count; i++)
		{
			ItemViewData itemViewData = ItemViewDataList[i];
			if (itemViewData.GetUniqueId() == uniqueId)
			{
				itemViewData.SetIsLock(attributeItemData.GetIsLock());
				itemViewData.SetIsDeprecate(attributeItemData.GetIsDeprecated());
				itemViewData.RemoveNewItem();
				ItemScrollView.RefreshGridProxy(i);
				break;
			}
		}
	}

	private void OnItemFuncValueBatchChange(IReadOnlyList<int> uniqueIdList)
	{
		InventoryModel instance = InventoryModel.Instance;
		HashSet<int> hashSet = new HashSet<int>(uniqueIdList);
		for (int i = 0; i < ItemViewDataList.Count; i++)
		{
			ItemViewData itemViewData = ItemViewDataList[i];
			if (hashSet.Contains(itemViewData.GetUniqueId()))
			{
				AttributeItemData attributeItemData = instance.GetAttributeItemData(itemViewData.GetUniqueId());
				if (attributeItemData != null)
				{
					itemViewData.SetIsLock(attributeItemData.GetIsLock());
					itemViewData.SetIsDeprecate(attributeItemData.GetIsDeprecated());
					itemViewData.RemoveNewItem();
					ItemScrollView.RefreshGridProxy(i);
				}
			}
		}
	}

	private void RefreshNormalItemFunction(ItemDataBase itemData)
	{
		int configId = itemData.GetConfigId();
		bool isShowUseButton = itemData.GetIsShowUseButton();
		if (isShowUseButton)
		{
			RefreshButtonByTypeList(new List<ItemViewDefine.ETipsButtonType> { ItemViewDefine.ETipsButtonType.Use });
		}
		if (itemData.IsBuffItem() & isShowUseButton)
		{
			double buffItemRemainCdTime = BuffItemModel.Instance.GetBuffItemRemainCdTime(configId);
			SetTipsButtonEnableByType(ItemViewDefine.ETipsButtonType.Use, buffItemRemainCdTime <= 0.0);
		}
		if (itemData.GetRedDotDisableRule() == InventoryDefine.ERedDotDisableRule.AfterUse)
		{
			SetTipsButtonRedDotVisibleByType(ItemViewDefine.ETipsButtonType.Use, itemData.HasRedDot());
		}
		else
		{
			SetTipsButtonRedDotVisibleByType(ItemViewDefine.ETipsButtonType.Use, bVisible: false);
		}
	}

	private void RefreshBuffEquipItemFunction(ItemDataBase itemData)
	{
		bool flag = itemData.IsBuffEquippedItem();
		string text = (flag ? "Mask_Remove_01" : "Mask_Wear_01");
		if (!flag && BuffItemModel.Instance.IsEquippedBuffCategory((EBuffItemEquipCategory)BuffItemConfig.Instance.GetBuffEquipItemCategory(itemData.GetConfigId())))
		{
			text = "Instead";
		}
		SetTipsButtonTextByType(ItemViewDefine.ETipsButtonType.EquipBuffItem, text);
	}

	private List<ItemViewDefine.ETipsButtonType> GetTipsButtonListByCurrentItemData(ItemDataBase dataBase)
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		List<ItemViewDefine.ETipsButtonType> list = new List<ItemViewDefine.ETipsButtonType>();
		if (SelectedItemViewData == null)
		{
			return list;
		}
		switch (SelectedItemViewData.GetItemType())
		{
		case InventoryDefine.EItemType.SpecialItem:
		{
			Nullable config = SpecialItemConfig.Instance.GetConfig(dataBase.GetConfigId());
			if (!config.HasValue)
			{
				break;
			}
			SpecialItem value = config.Value;
			if (value.UseButtonAdditionParamLength > 0)
			{
				for (int i = 0; i < value.UseButtonAdditionParamLength; i++)
				{
					ItemViewDefine.ETipsButtonType eTipsButtonType = (ItemViewDefine.ETipsButtonType)value.UseButtonAdditionParam(i);
					if (eTipsButtonType != ItemViewDefine.ETipsButtonType.RouletteEquip || RouletteModel.Instance.IsExploreRouletteOpen())
					{
						list.Add(eTipsButtonType);
					}
				}
			}
			else if (RouletteModel.Instance.IsExploreRouletteOpen() && value.SpecialItemType == 0)
			{
				list.Add(ItemViewDefine.ETipsButtonType.RouletteEquip);
			}
			break;
		}
		case InventoryDefine.EItemType.Weapon:
			list.Add(ItemViewDefine.ETipsButtonType.WeaponCultivate);
			break;
		case InventoryDefine.EItemType.Phantom:
			list.Add(ItemViewDefine.ETipsButtonType.VisionCultivate);
			break;
		default:
		{
			Nullable val = dataBase.GetConfig().As<ItemInfo>();
			if (!val.HasValue)
			{
				break;
			}
			ItemInfo valueOrDefault = val.GetValueOrDefault();
			if (valueOrDefault.ShowUseButton)
			{
				if (dataBase.IsBuffEquipItem())
				{
					list.Add(ItemViewDefine.ETipsButtonType.EquipBuffItem);
				}
				else
				{
					list.Add(ItemViewDefine.ETipsButtonType.Use);
				}
			}
			break;
		}
		}
		return list;
	}

	private void RefreshSpecialItemText()
	{
		if (SelectedItemViewData != null)
		{
			int configId = SelectedItemViewData.GetConfigId();
			int? equipSpecialItemId = SpecialItemModel.Instance.GetEquipSpecialItemId();
			string text = null;
			if (configId == equipSpecialItemId)
			{
				text = "UnEquip";
			}
			else
			{
				text = ((!equipSpecialItemId.HasValue) ? "Equip" : "Instead");
			}
			SetTipsButtonTextByType(ItemViewDefine.ETipsButtonType.RouletteEquip, text);
		}
	}

	private void InitializeFilterSortComponent()
	{
		FilterSortEntrance = new FilterSortEntrance<ItemViewData>(GetItem(12), OnFilterSortRefresh);
	}

	private void ClearFilterSortComponentData(ItemViewDefine.EItemOperationMode viewMode)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		foreach (ItemMainType itemType in ItemTypeList)
		{
			ItemMainType current = itemType;
			Nullable itemMainTypeConfig = InventoryConfig.Instance.GetItemMainTypeConfig(current.Id);
			if (itemMainTypeConfig.HasValue)
			{
				ItemMainType value = itemMainTypeConfig.Value;
				int groupId = ((viewMode == ItemViewDefine.EItemOperationMode.Normal) ? value.UseWayId : value.DestroyUseWayId);
				FilterSortEntrance.ClearData((EFilterSortGroupId)groupId);
			}
		}
	}

	private void RefreshFilterSortPerformance(InventoryDefine.EItemMainTypeId itemMainType)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemMainTypeConfig = InventoryConfig.Instance.GetItemMainTypeConfig((int)itemMainType);
		bool flag = false;
		if (itemMainTypeConfig.HasValue)
		{
			ItemMainType value = itemMainTypeConfig.Value;
			flag = value.BFilterSortVisible;
		}
		int useWayId = 0;
		ItemMainType value2 = InventoryConfig.Instance.GetItemMainTypeConfig((int)itemMainType).Value;
		switch (ViewMode)
		{
		case ItemViewDefine.EItemOperationMode.Normal:
			useWayId = value2.UseWayId;
			FilterSortEntrance.SetUiActive(flag);
			break;
		case ItemViewDefine.EItemOperationMode.Destruction:
		{
			useWayId = value2.DestroyUseWayId;
			bool flag2 = DestroyViewMode == ItemViewDefine.EDestroyViewMode.Default;
			FilterSortEntrance.SetUiActive(flag & flag2);
			break;
		}
		}
		List<ItemViewData> list = GenerateItemViewData(itemMainType);
		RefreshFilterSort(useWayId, list);
		RefreshCapacity(itemMainType, list);
	}

	private void RefreshPhantomManageButton(InventoryDefine.EItemMainTypeId itemMainType)
	{
		SetButtonUiActive(21, itemMainType == InventoryDefine.EItemMainTypeId.Phantom && ViewMode == ItemViewDefine.EItemOperationMode.Normal);
		bool flag = FunctionModel.Instance.IsOpen(10096);
		SetButtonUiActive(22, flag && itemMainType == InventoryDefine.EItemMainTypeId.Phantom && ViewMode == ItemViewDefine.EItemOperationMode.Normal);
		SetButtonUiActive(23, flag && itemMainType == InventoryDefine.EItemMainTypeId.Phantom && ViewMode == ItemViewDefine.EItemOperationMode.Normal);
	}

	private void RefreshFilterSort(int useWayId, List<ItemViewData> itemDataList)
	{
		EFilterSortConfigId saveConfigId = ((ViewMode == ItemViewDefine.EItemOperationMode.Normal) ? EFilterSortConfigId.InventoryView : EFilterSortConfigId.InventoryDestroy);
		FilterSortEntrance.UpdateDataWithConfig((EFilterSortGroupId)useWayId, saveConfigId, itemDataList);
	}

	private bool ShouldApplyDevelopDeficitPinSort()
	{
		RoleDevelopModel instance = RoleDevelopModel.Instance;
		if (instance == null || instance.DevTargetRoleId == 0)
		{
			return false;
		}
		return InventoryModel.Instance.IsResourceOrMaterialTab();
	}

	private List<ItemViewData> ApplyDevelopDeficitPinSort(List<ItemViewData> itemViewDataList)
	{
		if (!ShouldApplyDevelopDeficitPinSort())
		{
			return itemViewDataList;
		}
		RoleDevelopModel instance = RoleDevelopModel.Instance;
		List<ItemViewData> list = new List<ItemViewData>();
		List<ItemViewData> list2 = new List<ItemViewData>();
		foreach (ItemViewData itemViewData in itemViewDataList)
		{
			if (instance.GetDevelopRoleNeedItemDeficitCount(itemViewData.GetConfigId()) > 0)
			{
				list.Add(itemViewData);
			}
			else
			{
				list2.Add(itemViewData);
			}
		}
		list.AddRange(list2);
		return list;
	}

	private ItemViewData? GetCurrentTabMarkViewData()
	{
		int selectedTypeIndex = InventoryModel.Instance.GetSelectedTypeIndex();
		int num = TabMarkUniqueIds[selectedTypeIndex];
		if (num > 0)
		{
			foreach (ItemViewData itemViewData in ItemViewDataList)
			{
				if (itemViewData.GetUniqueId() == num)
				{
					return itemViewData;
				}
			}
		}
		int num2 = TabMarkPositions[selectedTypeIndex];
		if (num2 == -1 || ItemViewDataList.Count <= num2)
		{
			if (ItemViewDataList.Count <= 0)
			{
				return null;
			}
			return ItemViewDataList[0];
		}
		return ItemViewDataList[num2];
	}

	private void OnFilterSortRefresh(List<ItemViewData> list, bool isOutSideChange, EFilterSortType operationType)
	{
		IsReloadData = true;
		List<ItemViewData> list2 = list;
		if (ViewMode == ItemViewDefine.EItemOperationMode.Normal)
		{
			list2 = ApplyDevelopDeficitPinSort(list2);
		}
		if (ViewMode == ItemViewDefine.EItemOperationMode.Destruction)
		{
			List<ItemViewData> list3 = new List<ItemViewData>();
			List<ItemViewData> list4 = new List<ItemViewData>();
			foreach (ItemViewData item in list2)
			{
				if (item.GetSelectOn())
				{
					list3.Add(item);
				}
				else
				{
					list4.Add(item);
				}
			}
			list3.AddRange(list4);
			list2 = list3;
			SetDestroyAllSelectedState(null, false);
		}
		ItemViewDataList = list2;
		RefreshItemScrollView(list2);
		if (IsReSelectType)
		{
			SelectGridIndexByOpenParam(list2);
			SelectedItem(GetCurrentTabMarkViewData());
		}
		else if (operationType == EFilterSortType.Sort)
		{
			SelectedItem((list2.Count > 0) ? list2[0] : null);
		}
		else
		{
			ItemViewData itemViewData = null;
			if (SelectedItemViewData != null && ItemViewDataList.Contains(SelectedItemViewData))
			{
				itemViewData = SelectedItemViewData;
			}
			SelectedItem(itemViewData ?? ((list2.Count > 0) ? list2[0] : null));
		}
		IsReloadData = false;
		IsReSelectType = false;
	}

	private void RefreshItemScrollView(List<ItemViewData> itemViewDataList)
	{
		if (ItemScrollView != null)
		{
			int count = itemViewDataList.Count;
			ItemScrollView.RefreshByData(itemViewDataList, keepContentPosition: false, () =>
			{
				RefreshNoneItemVisible(itemViewDataList.Count <= 0);
			}, playGridAnim: true);
			if (count <= 0)
			{
				InventoryModel.Instance.SetSelectedItemViewData(null);
			}
		}
	}

	private void InitializeItemScrollView()
	{
		UUIItem? item = GetItem(7);
		AActor owner = ((UActorComponent)item).GetOwner();
		AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		item.SetUIActive(true);
		ItemScrollView = new LoopScrollView<InventoryMediumItemGrid, ItemViewData>(GetLoopScrollViewComponent(6), gridActor, OnGridProxyCreate);
		item.SetUIActive(false);
	}

	private void InitializePayShopCurrencyItem()
	{
		CommonCurrencyItem1.RefreshTemp(2);
		CommonCurrencyItem1.SetToPayShopFunction();
		CommonCurrencyItem1.RefreshAddButtonActive();
		CommonCurrencyItem2.RefreshTemp(3);
		CommonCurrencyItem2.SetToPayShopFunction();
		CommonCurrencyItem2.RefreshAddButtonActive();
	}

	private InventoryMediumItemGrid OnGridProxyCreate()
	{
		InventoryMediumItemGrid inventoryMediumItemGrid = new InventoryMediumItemGrid();
		inventoryMediumItemGrid.BindOnItemButtonClickedCallback(OnItemButtonClicked);
		return inventoryMediumItemGrid;
	}

	private void InitItemTypeList()
	{
		ItemTypeList = InventoryModel.Instance.GetOpenIdMainTypeConfig();
		if (ItemTypeList.Count > 0)
		{
			ItemTypeList.Sort((ItemMainType aTypeConfig, ItemMainType bTypeConfig) => aTypeConfig.SequenceId - bTypeConfig.SequenceId);
		}
	}

	[AsyncStateMachine(typeof(_003CCreateAllItemMainTypeButton_003Ed__99))]
	private UniTask CreateAllItemMainTypeButton(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAllItemMainTypeButton_003Ed__99 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAllItemMainTypeButton_003Ed__99>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private List<CommonTabItemData> GetTabItemData(List<ItemMainType> tabData)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		int count = tabData.Count;
		List<CommonTabItemData> list = TabComponent.CreateTabItemDataByLength(count);
		for (int i = 0; i < count; i++)
		{
			ItemMainType val = ItemTypeList[i];
			if (IsRealPlayerInventory())
			{
				list[i].RedDotName = GetRedDotNameByItemId(val.Id);
			}
		}
		return list;
	}

	private ERedDotName? GetRedDotNameByItemId(int id)
	{
		ERedDotName? result = null;
		switch (id)
		{
		case 0:
			result = ERedDotName.InventoryVirtual;
			break;
		case 1:
			result = ERedDotName.InventoryCommon;
			break;
		case 2:
			result = ERedDotName.InventoryWeapon;
			break;
		case 3:
			result = ERedDotName.InventoryPhantom;
			break;
		case 4:
			result = ERedDotName.InventoryCollection;
			break;
		case 5:
			result = ERedDotName.InventoryMaterial;
			break;
		case 6:
			result = ERedDotName.InventoryMission;
			break;
		case 7:
			result = ERedDotName.InventorySpecial;
			break;
		case 8:
			result = ERedDotName.InventoryCard;
			break;
		}
		return result;
	}

	private CommonTabItem? ProxyCreateTabItem(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	private void OnTypeButtonClicked(int index)
	{
		InventoryModel instance = InventoryModel.Instance;
		if (instance.GetSelectedTypeIndex() != index)
		{
			SaveCurrentMarkPosition();
			instance.SetSelectedTypeIndex(index);
			SelectedItemTypeHandle(index);
			if (index == 1)
			{
				EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "InventoryPhantomTab");
			}
		}
	}

	private CommonTabData GetCommonData(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		ItemMainType val = ItemTypeList[index];
		return new CommonTabData(val.Icon, new CommonTabTitleData(val.Name));
	}

	private void SelectedCurrentIndex()
	{
		int selectedTypeIndex = InventoryModel.Instance.GetSelectedTypeIndex();
		SelectedItemTypeHandle(selectedTypeIndex);
	}

	private void SelectedItemTypeHandle(int index)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		IsReSelectType = true;
		ItemMainType val = ItemTypeList[index];
		int id = val.Id;
		RefreshFilterSortPerformance((InventoryDefine.EItemMainTypeId)id);
		RefreshPhantomManageButton((InventoryDefine.EItemMainTypeId)id);
		TryActivateRefreshItemCdTimer();
		RefreshMaxCapacityNoticeAnimation();
	}

	private List<ItemViewData> GenerateItemViewData(InventoryDefine.EItemMainTypeId itemMainType)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		ClearAllItemViewData();
		InventoryModel instance = InventoryModel.Instance;
		foreach (ItemDataBase item in instance.GetItemDataBaseByMainType(itemMainType))
		{
			if (!item.IsShowInInventory())
			{
				continue;
			}
			if (item is CommonItemData commonItemData)
			{
				int maxStackCount = commonItemData.GetMaxStackCount();
				if (maxStackCount > 0)
				{
					ItemInfo value = commonItemData.GetConfig().As<ItemInfo>().Value;
					int configId = commonItemData.GetConfigId();
					NewCommonItemViewData(value.Id, commonItemData.GetCount(), maxStackCount, value.QualityId, isLock: false, isDeprecate: false, instance.IsNewCommonItem(configId), instance.IsCommonItemHasRedDot(configId), commonItemData);
				}
			}
			else
			{
				InventoryDefine.IItemViewDataInfo itemViewDataInfo = item.GetItemViewDataInfo(ViewMode);
				if (itemViewDataInfo != null)
				{
					NewItemViewData(itemViewDataInfo);
				}
			}
		}
		return ItemViewDataList;
	}

	private void ClearAllItemViewData()
	{
		ItemViewDataList.Clear();
		ItemViewDataMap.Clear();
	}

	private void RefreshAllItemList()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (ItemTypeList == null || !IsRealPlayerInventory())
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (ItemMainType itemType in ItemTypeList)
		{
			ItemMainType current = itemType;
			int inventoryItemGridCountByMainType = InventoryModel.Instance.GetInventoryItemGridCountByMainType((InventoryDefine.EItemMainTypeId)current.Id);
			Nullable itemMainTypeConfig = InventoryConfig.Instance.GetItemMainTypeConfig(current.Id);
			if (!itemMainTypeConfig.HasValue)
			{
				continue;
			}
			ItemMainType value = itemMainTypeConfig.Value;
			int packageId = value.PackageId;
			Nullable packageConfig = InventoryConfig.Instance.GetPackageConfig(packageId);
			if (packageConfig.HasValue)
			{
				PackageCapacity value2 = packageConfig.Value;
				int capacity = value2.Capacity;
				if (inventoryItemGridCountByMainType >= capacity && current.Id != 3)
				{
					string item = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null) + " ";
					list.Add(item);
				}
			}
		}
		RefreshMaxCapacityNoticeAnimation();
		if (InventoryController.Instance.CheckAndShowPhantomTips())
		{
			return;
		}
		bool flag = list.Count > 0;
		if (!(!IsMaxCapacityViewShow & flag))
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string item2 in list)
		{
			stringBuilder.Append(item2);
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.InventoryCapacityMax);
		confirmBoxDataNew.SetTextArgs(stringBuilder.ToString());
		IsMaxCapacityViewShow = true;
		confirmBoxDataNew.FunctionMap.Add(1, () =>
		{
			IsMaxCapacityViewShow = false;
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void RefreshMaxCapacityNoticeAnimation()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		int selectedTypeIndex = InventoryModel.Instance.GetSelectedTypeIndex();
		ItemMainType val = ItemTypeList[selectedTypeIndex];
		int inventoryItemGridCountByMainType = InventoryModel.Instance.GetInventoryItemGridCountByMainType((InventoryDefine.EItemMainTypeId)val.Id);
		ItemMainType value = InventoryConfig.Instance.GetItemMainTypeConfig(val.Id).Value;
		int packageId = value.PackageId;
		PackageCapacity value2 = InventoryConfig.Instance.GetPackageConfig(packageId).Value;
		int capacity = value2.Capacity;
		bool flag = inventoryItemGridCountByMainType >= capacity && val.Id != 3;
		if (IsMaxCapacityFlag != flag)
		{
			PlayMaxCapacityNoticeSequence(flag);
			IsMaxCapacityFlag = flag;
		}
	}

	private void PlayMaxCapacityNoticeSequence(bool isOn)
	{
		if (isOn)
		{
			UiViewSequence.PlaySequence("Notice");
		}
		else
		{
			UiViewSequence.StopSequenceByKey("Notice", needEvent: false, toLastFrame: true);
		}
	}

	private ItemViewData NewItemViewData(InventoryDefine.IItemViewDataInfo itemViewInfo)
	{
		ItemViewData itemViewData = new ItemViewData(itemViewInfo);
		foreach (ItemViewData item in new List<ItemViewData>(SelectItemSet))
		{
			if (item.IsEqual(itemViewData, true))
			{
				itemViewData.SetSelectOn(item.GetSelectOn());
				itemViewData.SetSelectNum(item.GetSelectNum());
				break;
			}
		}
		ItemViewDataList.Add(itemViewData);
		int configId = itemViewInfo.ConfigId;
		if (!ItemViewDataMap.TryGetValue(configId, out HashSet<ItemViewData> value))
		{
			value = new HashSet<ItemViewData>();
			ItemViewDataMap.Add(configId, value);
		}
		value.Add(itemViewData);
		return itemViewData;
	}

	private HashSet<ItemViewData>? GetItemViewDataSetByConfigId(int configId)
	{
		if (ItemViewDataMap.TryGetValue(configId, out HashSet<ItemViewData> value))
		{
			return value;
		}
		return null;
	}

	private void NewCommonItemViewData(int configId, int count, int stackCount, int qualityId, bool isLock, bool isDeprecate, bool isNewItem, bool hasRedDot, CommonItemData commonItemData)
	{
		if (stackCount > 0)
		{
			int num = count;
			int num2 = 0;
			InventoryDefine.ItemViewDataInfo itemViewDataInfo = new InventoryDefine.ItemViewDataInfo(configId, stackCount, 0, qualityId, isLock, isDeprecate, isNewItem, InventoryDefine.EItemDataType.CommonItem, commonItemData, hasRedDot, ViewMode, isSelectOn: false, 0);
			while (num - stackCount > 0)
			{
				InventoryDefine.ItemViewDataInfo itemViewDataInfo2 = new InventoryDefine.ItemViewDataInfo(configId, stackCount, 0, qualityId, isLock, isDeprecate, isNewItem, InventoryDefine.EItemDataType.CommonItem, commonItemData, hasRedDot, ViewMode, isSelectOn: false, 0);
				itemViewDataInfo2.Count = stackCount;
				itemViewDataInfo2.StackId = num2;
				NewItemViewData(itemViewDataInfo2);
				num -= stackCount;
				num2++;
			}
			itemViewDataInfo.Count = num;
			itemViewDataInfo.StackId = num2;
			NewItemViewData(itemViewDataInfo);
		}
	}

	private void SelectedItem(ItemViewData? selectedItemViewData)
	{
		if (selectedItemViewData == null)
		{
			HideDescription();
			return;
		}
		InventoryDefine.ERedDotDisableRule redDotDisableRule = selectedItemViewData.GetRedDotDisableRule();
		InventoryModel instance = InventoryModel.Instance;
		RemoveItemViewNewFlag(selectedItemViewData);
		if (redDotDisableRule == InventoryDefine.ERedDotDisableRule.AfterSelect || redDotDisableRule == InventoryDefine.ERedDotDisableRule.ServerFirstSelect)
		{
			RemoveItemViewRedDot(selectedItemViewData);
		}
		if (selectedItemViewData.GetItemDataType() == InventoryDefine.EItemDataType.CommonItem)
		{
			instance.SaveNewCommonItemConfigIdList();
			instance.SaveRedDotCommonItemConfigIdList();
		}
		else
		{
			instance.SaveNewAttributeItemUniqueIdList();
			instance.SaveRedDotAttributeItemUniqueIdList();
		}
		RefreshSelectedItemView(selectedItemViewData);
		RefreshSameConfigIdItemView(selectedItemViewData);
		RefreshItemDescription(selectedItemViewData);
		SaveCurrentMarkPosition();
		if (ViewMode == ItemViewDefine.EItemOperationMode.Destruction)
		{
			RefreshDestroyModeViewByItem(selectedItemViewData, IsReloadData);
			if (!IsReloadData && !TryOpenStackDestroyCountPopup(selectedItemViewData))
			{
				TrySetItemDestroyModeSelectOn(!selectedItemViewData.GetSelectOn(), selectedItemViewData);
			}
		}
	}

	private void RefreshCapacity(InventoryDefine.EItemMainTypeId itemMainTypeId, List<ItemViewData> allItemDataList)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		InventoryConfig instance = InventoryConfig.Instance;
		Nullable itemMainTypeConfig = instance.GetItemMainTypeConfig((int)itemMainTypeId);
		if (!itemMainTypeConfig.HasValue)
		{
			return;
		}
		ItemMainType value = itemMainTypeConfig.Value;
		string name = value.Name;
		int packageId = value.PackageId;
		Nullable packageConfig = instance.GetPackageConfig(packageId);
		if (packageConfig.HasValue)
		{
			PackageCapacity value2 = packageConfig.Value;
			UUIText text = GetText(5);
			LguiUtil.Instance.SetLocalTextNew(text, name);
			int count = allItemDataList.Count;
			int capacity = value2.Capacity;
			UUIText text2 = GetText(2);
			if (count >= capacity)
			{
				text2.SetText($"<color=red>{count}</color>/{capacity}", true);
				AudioSystem.Instance.PostEvent("ui_inventory_capacity_full");
			}
			else
			{
				text2.SetText($"{count}/{capacity}", true);
			}
		}
	}

	private void RefreshNoneItemVisible(bool bVisible)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(4);
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(6);
		item.SetUIActive(bVisible);
		((ULGUIBehaviour)loopScrollViewComponent).RootUIComp.Get().SetUIActive(!bVisible);
		RefreshDestroyEnterButton();
		if (bVisible && ViewMode == ItemViewDefine.EItemOperationMode.Destruction)
		{
			SetDestroyViewMode(ItemViewDefine.EDestroyViewMode.Default);
		}
	}

	private void OnItemButtonClicked(ItemViewData itemViewData)
	{
		if (SelectedItemViewData == itemViewData)
		{
			int gridIndex = ItemViewDataList.IndexOf(itemViewData);
			ItemScrollView.DeselectCurrentGridProxy();
			ItemScrollView.SelectGridProxy(gridIndex);
			if (ViewMode == ItemViewDefine.EItemOperationMode.Destruction && !TryOpenStackDestroyCountPopup(itemViewData))
			{
				TrySetItemDestroyModeSelectOn(!itemViewData.GetSelectOn(), itemViewData);
			}
		}
		else
		{
			SelectedItem(itemViewData);
		}
	}

	private void SaveCurrentMarkPosition()
	{
		int selectedTypeIndex = InventoryModel.Instance.GetSelectedTypeIndex();
		TabMarkPositions[selectedTypeIndex] = ItemScrollView.GetSelectedGridIndex();
		TabMarkUniqueIds[selectedTypeIndex] = SelectedItemViewData?.GetUniqueId() ?? 0;
	}

	private void RefreshSelectedItemView(ItemViewData itemViewData)
	{
		if (SelectedItemViewData != null)
		{
			ItemScrollView.DeselectCurrentGridProxy();
		}
		int num = ItemViewDataList.IndexOf(itemViewData);
		if (!ItemScrollView.IsGridDisplaying(num))
		{
			ItemScrollView.ScrollToGridIndex(num);
		}
		SelectedItemViewData = itemViewData;
		SelectedItemIndex = num;
		InventoryModel.Instance.SetSelectedItemViewData(itemViewData);
		ItemScrollView.SelectGridProxy(num, fireEvent: true);
		ItemScrollView.RefreshGridProxy(num);
		RefreshItemTipsFunction(itemViewData);
	}

	private void RemoveItemViewNewFlag(ItemViewData removeItemViewData)
	{
		removeItemViewData.RemoveNewItem();
		if (removeItemViewData.GetUniqueId() > 0)
		{
			return;
		}
		HashSet<ItemViewData> itemViewDataSetByConfigId = GetItemViewDataSetByConfigId(removeItemViewData.GetConfigId());
		if (itemViewDataSetByConfigId == null)
		{
			return;
		}
		foreach (ItemViewData item in itemViewDataSetByConfigId)
		{
			if (item != removeItemViewData)
			{
				item.RemoveNewItem();
			}
		}
	}

	private void RemoveItemViewRedDot(ItemViewData removeItemViewData)
	{
		removeItemViewData.RemoveRedDotItem();
		if (removeItemViewData.GetUniqueId() > 0)
		{
			return;
		}
		HashSet<ItemViewData> itemViewDataSetByConfigId = GetItemViewDataSetByConfigId(removeItemViewData.GetConfigId());
		if (itemViewDataSetByConfigId == null)
		{
			return;
		}
		foreach (ItemViewData item in itemViewDataSetByConfigId)
		{
			if (item != removeItemViewData)
			{
				item.RemoveRedDotItem();
			}
		}
	}

	private void RefreshSameConfigIdItemView(ItemViewData checkItemViewData)
	{
		if (checkItemViewData.GetUniqueId() > 0)
		{
			return;
		}
		HashSet<ItemViewData> itemViewDataSetByConfigId = GetItemViewDataSetByConfigId(checkItemViewData.GetConfigId());
		if (itemViewDataSetByConfigId == null)
		{
			return;
		}
		foreach (ItemViewData item in itemViewDataSetByConfigId)
		{
			if (item != checkItemViewData)
			{
				int gridIndex = ItemViewDataList.IndexOf(item);
				ItemScrollView.RefreshGridProxy(gridIndex);
			}
		}
	}

	public void RefreshItemTipsFunction(ItemViewData itemViewData)
	{
		InventoryDefine.EItemType itemType = SelectedItemViewData.GetItemType();
		ItemDataBase itemDataBase = itemViewData.GetItemDataBase();
		ItemTipsComponent.ClearButtonList();
		List<ItemViewDefine.ETipsButtonType> tipsButtonListByCurrentItemData = GetTipsButtonListByCurrentItemData(itemDataBase);
		RefreshButtonByTypeList(tipsButtonListByCurrentItemData);
		switch (itemType)
		{
		case InventoryDefine.EItemType.SpecialItem:
			if (RouletteModel.Instance.IsExploreRouletteOpen() && !tipsButtonListByCurrentItemData.Contains(ItemViewDefine.ETipsButtonType.FragmentMemory) && !tipsButtonListByCurrentItemData.Contains(ItemViewDefine.ETipsButtonType.QuestReview))
			{
				RefreshSpecialItemText();
			}
			break;
		default:
			if (itemDataBase.IsBuffEquipItem())
			{
				RefreshBuffEquipItemFunction(itemDataBase);
			}
			else
			{
				RefreshNormalItemFunction(itemDataBase);
			}
			break;
		case InventoryDefine.EItemType.Weapon:
		case InventoryDefine.EItemType.Phantom:
			break;
		}
	}

	public void RefreshItemDescription(ItemViewData itemViewData)
	{
		ItemDataBase itemDataBase = itemViewData.GetItemDataBase();
		int configId = itemDataBase.GetConfigId();
		int uniqueId = itemDataBase.GetUniqueId();
		ItemTipsData tipsDataById = ItemTipsComponentUtilTool.GetTipsDataById(configId, uniqueId);
		tipsDataById.ShowPreview = false;
		if (tipsDataById is TipsVisionData tipsVisionData)
		{
			tipsVisionData.SelectedCount = ((ViewMode == ItemViewDefine.EItemOperationMode.Destruction && itemViewData.GetSelectOn()) ? itemViewData.GetSelectNum() : 0);
		}
		ItemTipsComponent.SetPreviewVisible(tipsDataById.PreviewType != ESkipName.NoSkip);
		switch (ViewMode)
		{
		case ItemViewDefine.EItemOperationMode.Destruction:
		{
			IGetWayItemData[] array = tipsDataById.GetWayData ?? Array.Empty<IGetWayItemData>();
			IGetWayItemData[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].Function = ForbiddenJumpFunction;
			}
			tipsDataById.GetWayData = array;
			ItemTipsComponent.RefreshTips(tipsDataById);
			ItemTipsComponent.SetVisible(isShow: true);
			ItemTipsComponent.SetTipsComponentLockButton(isShow: false);
			break;
		}
		case ItemViewDefine.EItemOperationMode.Normal:
			ItemTipsComponent.RefreshTips(tipsDataById);
			ItemTipsComponent.SetVisible(isShow: true);
			break;
		}
		LevelSequencePlayer.StopCurrentSequence();
	}

	private void OnSpecialItemUpdate(int? itemId)
	{
		RefreshSpecialItemText();
	}

	private void ForbiddenJumpFunction()
	{
		GenericPromptController.Instance.ShowPromptByCode("ItemDestroyNotJump");
	}

	private void HideDescription()
	{
		ItemTipsComponent.SetVisible(isShow: false);
	}

	private void SetTipsButtonEnableByType(ItemViewDefine.ETipsButtonType type, bool bEnable)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (TipsButtonIndexMap.TryGetValue(type, out var value) && value != 0)
		{
			ItemTipsComponent.SetButtonEnableByIndex(value, bEnable);
		}
	}

	private void SetTipsButtonTextByType(ItemViewDefine.ETipsButtonType type, string text, string[]? @params = null)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (TipsButtonIndexMap.ContainsKey(type))
		{
			TipsButtonIndexMap.TryGetValue(type, out var value);
			ItemTipsComponent.SetButtonTextByIndex(value, text, @params);
		}
	}

	private void SetTipsButtonRedDotVisibleByType(ItemViewDefine.ETipsButtonType type, bool bVisible)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (TipsButtonIndexMap.TryGetValue(type, out var value))
		{
			ItemTipsComponent.SetButtonRedDotVisible(value, bVisible);
		}
	}

	private void RefreshButtonByTypeList(List<ItemViewDefine.ETipsButtonType> typeList)
	{
		int num = 0;
		List<IButtonInfo> list = new List<IButtonInfo>();
		TipsButtonIndexMap.Clear();
		foreach (ItemViewDefine.ETipsButtonType type in typeList)
		{
			if (!TipsButtonRelationMap.TryGetValue(type, out IButtonInfo value))
			{
				Log.Instance.Error((ELogModule)53, (ELogAuthor)38, "背包Tips按钮功能设置错误", default(ReadOnlySpan<(string, object)>));
				return;
			}
			value.Index = num;
			TipsButtonIndexMap.Add(type, num);
			list.Add(value);
			num++;
		}
		ItemTipsComponent.RefreshButton(list);
	}

	private bool IsDestroyModeSelectMax()
	{
		return SelectItemSet.Count == 100;
	}

	protected void SetViewMode(ItemViewDefine.EItemOperationMode viewMode)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		ItemViewDefine.EItemOperationMode viewMode2 = ViewMode;
		ViewMode = viewMode;
		SelectItemSet.Clear();
		UUIButtonComponent button = GetButton(14);
		UUIButtonComponent button2 = GetButton(20);
		UUIExtendToggle extendToggle = GetExtendToggle(18);
		UUIItem item = GetItem(15);
		UUIText text = GetText(16);
		UUIText text2 = GetText(17);
		if (viewMode2 != ViewMode)
		{
			ClearFilterSortComponentData(viewMode2);
		}
		TabComponent.NeedCaptionSwitchWithToggle = ViewMode == ItemViewDefine.EItemOperationMode.Normal;
		int selectedTypeIndex = InventoryModel.Instance.GetSelectedTypeIndex();
		TabComponent.SelectToggleByIndex(selectedTypeIndex, bIgnored: true);
		SelectedCurrentIndex();
		RefreshDestroyEnterButton();
		switch (ViewMode)
		{
		case ItemViewDefine.EItemOperationMode.Normal:
			TabComponent.SetCloseBtnShowState(state: true);
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
			ItemTipsComponent.SetButtonPanelVisible(isVisible: true);
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(false);
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
			NumberSelect.SetUiActive(visibility: false);
			item.SetUIActive(false);
			((UUIItem)text).SetUIActive(false);
			((UUIItem)text2).SetUIActive(false);
			break;
		case ItemViewDefine.EItemOperationMode.Destruction:
		{
			TabComponent.SetTitle(ConfigMultiTextLang.GetLocalTextNew("Text_ItemRecycle_text", (string)null));
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_DestroyModeIcon");
			TabComponent.SetTitleIcon(resourcePath);
			TabComponent.SetCloseBtnShowState(state: false);
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
			ItemTipsComponent.SetButtonPanelVisible(isVisible: false);
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(true);
			item.SetUIActive(true);
			RefreshTotalSelectOnNum();
			((UUIItem)text2).SetUIActive(true);
			break;
		}
		}
		if (viewMode2 != ViewMode)
		{
			string sequenceName = ((viewMode2 == ItemViewDefine.EItemOperationMode.Normal) ? "DestroyShow" : "DestroyHide");
			UiViewSequence.PlaySequence(sequenceName, blockClick: true);
		}
	}

	protected void SetDestroyViewMode(ItemViewDefine.EDestroyViewMode destroyViewMode)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		DestroyViewMode = destroyViewMode;
		UUIText text = GetText(16);
		switch (DestroyViewMode)
		{
		case ItemViewDefine.EDestroyViewMode.Default:
		{
			int selectedTypeIndex = InventoryModel.Instance.GetSelectedTypeIndex();
			ItemMainType val = ItemTypeList[selectedTypeIndex];
			int id = val.Id;
			Nullable itemMainTypeConfig = InventoryConfig.Instance.GetItemMainTypeConfig(id);
			bool flag = false;
			if (itemMainTypeConfig.HasValue)
			{
				val = itemMainTypeConfig.Value;
				flag = val.BFilterSortVisible;
			}
			if (!flag)
			{
				text.ShowTextNew("Text_ItemRecycleChooseTip_text");
			}
			((UUIItem)text).SetUIActive(!flag);
			FilterSortEntrance.SetUiActive(flag);
			SetDestroyAllSelectedState(flag);
			NumberSelect.SetUiActive(visibility: false);
			break;
		}
		case ItemViewDefine.EDestroyViewMode.Disabled:
			((UUIItem)text).SetUIActive(true);
			text.ShowTextNew("Text_ItemRecycleLimited_text");
			NumberSelect.SetUiActive(visibility: false);
			FilterSortEntrance.SetUiActive(visibility: false);
			SetDestroyAllSelectedState(false);
			break;
		case ItemViewDefine.EDestroyViewMode.Multiple:
			((UUIItem)text).SetUIActive(false);
			NumberSelect.SetUiActive(visibility: true);
			FilterSortEntrance.SetUiActive(visibility: false);
			SetDestroyAllSelectedState(false);
			break;
		}
		Log.Instance.Info((ELogModule)53, (ELogAuthor)38, "切换摧毁模式表现", new ReadOnlySpan<(string, object)>(("Mode", (object)DestroyViewMode.ToString())));
	}

	private void RefreshDestroyModeViewByItem(ItemViewData itemViewData, bool isReloadData)
	{
		if (!itemViewData.IsItemCanDestroy())
		{
			SetDestroyViewMode((!isReloadData) ? ItemViewDefine.EDestroyViewMode.Disabled : ItemViewDefine.EDestroyViewMode.Default);
			return;
		}
		switch (itemViewData.GetItemDataType())
		{
		case InventoryDefine.EItemDataType.CommonItem:
			SetDestroyViewMode((!isReloadData) ? ItemViewDefine.EDestroyViewMode.Multiple : ItemViewDefine.EDestroyViewMode.Default);
			if (!isReloadData)
			{
				RefreshNumberSelect(itemViewData);
			}
			break;
		case InventoryDefine.EItemDataType.WeaponItem:
		case InventoryDefine.EItemDataType.PhantomItem:
			SetDestroyViewMode(ItemViewDefine.EDestroyViewMode.Default);
			break;
		}
	}

	private void TrySetItemDestroyModeSelectOn(bool isSelectedOn, ItemViewData? itemViewData)
	{
		if (itemViewData == null)
		{
			return;
		}
		if (IsDestroyModeSelectMax() & isSelectedOn)
		{
			GenericPromptController.Instance.ShowPromptByCode("ItemDestroyCountLimit");
			return;
		}
		if (!itemViewData.IsItemCanDestroy())
		{
			if (DestroyViewMode != ItemViewDefine.EDestroyViewMode.Disabled)
			{
				SetDestroyViewMode(ItemViewDefine.EDestroyViewMode.Disabled);
			}
			return;
		}
		int num = ItemViewDataList.IndexOf(itemViewData);
		if (num < 0)
		{
			return;
		}
		foreach (ItemViewData item in new List<ItemViewData>(SelectItemSet))
		{
			if (item.IsEqual(itemViewData, true))
			{
				SelectItemSet.Remove(item);
				break;
			}
		}
		if (isSelectedOn)
		{
			SelectItemSet.Add(itemViewData);
			int destroyStackCount = GetDestroyStackCount(itemViewData);
			itemViewData.SetSelectNum(destroyStackCount);
		}
		else
		{
			itemViewData.SetSelectNum(0);
		}
		itemViewData.SetSelectOn(isSelectedOn);
		ItemScrollView.RefreshGridProxy(num);
		RefreshSelectOnPerformance(isSelectedOn, itemViewData);
	}

	private PhantomItemData? GetStackPhantomItemData(ItemViewData itemViewData)
	{
		if (itemViewData.GetItemDataType() != InventoryDefine.EItemDataType.PhantomItem)
		{
			return null;
		}
		PhantomItemData phantomItemData = InventoryModel.Instance.GetPhantomItemData(itemViewData.GetUniqueId());
		if (phantomItemData == null || !phantomItemData.IsStack())
		{
			return null;
		}
		return phantomItemData;
	}

	private int GetDestroyStackCount(ItemViewData itemViewData)
	{
		return GetStackPhantomItemData(itemViewData)?.GetStackCount() ?? 1;
	}

	private bool TryOpenStackDestroyCountPopup(ItemViewData itemViewData)
	{
		PhantomItemData stackPhantomItemData = GetStackPhantomItemData(itemViewData);
		if (stackPhantomItemData == null)
		{
			return false;
		}
		if (!itemViewData.IsItemCanDestroy())
		{
			if (DestroyViewMode != ItemViewDefine.EDestroyViewMode.Disabled)
			{
				SetDestroyViewMode(ItemViewDefine.EDestroyViewMode.Disabled);
			}
			return true;
		}
		if (IsDestroyModeSelectMax() && !itemViewData.GetSelectOn())
		{
			GenericPromptController.Instance.ShowPromptByCode("ItemDestroyCountLimit");
			return true;
		}
		int num = (itemViewData.GetSelectOn() ? itemViewData.GetSelectNum() : 0);
		UiManager.Instance.OpenView(EUiViewName.PhantomStackCountPopupView, new PhantomStackCountPopupData
		{
			IncId = itemViewData.GetUniqueId(),
			MaxCount = stackPhantomItemData.GetStackCount(),
			MinCount = 0,
			InitCount = ((num <= 0) ? 1 : num),
			OnConfirm = (int count) =>
			{
				SetItemDestroyModeSelectCount(itemViewData, count);
			}
		});
		return true;
	}

	private void SetItemDestroyModeSelectCount(ItemViewData itemViewData, int count)
	{
		int num = ItemViewDataList.IndexOf(itemViewData);
		if (num < 0)
		{
			return;
		}
		foreach (ItemViewData item in new List<ItemViewData>(SelectItemSet))
		{
			if (item.IsEqual(itemViewData, true))
			{
				SelectItemSet.Remove(item);
				break;
			}
		}
		bool flag = count > 0;
		if (flag)
		{
			SelectItemSet.Add(itemViewData);
		}
		itemViewData.SetSelectNum(count);
		itemViewData.SetSelectOn(flag);
		ItemScrollView.RefreshGridProxy(num);
		RefreshSelectOnPerformance(flag, itemViewData);
		if (SelectedItemViewData == itemViewData)
		{
			RefreshItemDescription(itemViewData);
		}
	}

	private void RefreshSelectOnPerformance(bool isSelectedOn, ItemViewData itemViewData)
	{
		RefreshTotalSelectOnNum();
		switch (DestroyViewMode)
		{
		case ItemViewDefine.EDestroyViewMode.Default:
			if (isSelectedOn)
			{
				RefreshDestroyModeViewByItem(itemViewData, isReloadData: false);
			}
			break;
		case ItemViewDefine.EDestroyViewMode.Multiple:
			if (isSelectedOn)
			{
				RefreshNumberSelect(SelectedItemViewData);
			}
			else
			{
				SetDestroyViewMode(ItemViewDefine.EDestroyViewMode.Default);
			}
			break;
		}
	}

	protected void SetDestroyAllSelectedState(bool? isShow = null, bool? isOn = null)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(18);
		if (isShow.HasValue)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(isShow.Value);
		}
		if (isOn.HasValue)
		{
			extendToggle.SetToggleState((EToggleState)(isOn.Value ? 1 : 0), false, false, false);
		}
	}

	private void RefreshTotalSelectOnNum()
	{
		int count = SelectItemSet.Count;
		UUIText text = GetText(17);
		LguiUtil.Instance.SetLocalTextNew(text, "Text_ItemRecycleChosenTotal_text", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			count.ToString(),
			100.ToString()
		}));
	}

	private void RefreshDestroyEnterButton()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(13);
		bool flag = ViewMode == ItemViewDefine.EItemOperationMode.Destruction;
		bool flag2 = ItemScrollView.EndGridIndex >= 0;
		((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive((!flag & flag2) && IsRealPlayerInventory());
	}

	protected void OnClickedDestroyExecuteButton()
	{
		if (ViewMode != ItemViewDefine.EItemOperationMode.Destruction)
		{
			return;
		}
		if (SelectItemSet.Count == 0)
		{
			GenericPromptController.Instance.ShowPromptByCode("ItemDestroyNotChoose");
			return;
		}
		bool flag = false;
		bool flag2 = false;
		bool ifHighQuality = false;
		int stackSelectedCount = 0;
		List<DecomposeItemInfo> itemList = new List<DecomposeItemInfo>();
		List<ItemViewData> list = new List<ItemViewData>(SelectItemSet);
		list.Sort(SortViewDataConfigId);
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			int num = 0;
			for (; i + 1 < count && list[i].GetConfigId() == list[i + 1].GetConfigId() && list[i].GetUniqueId() == 0 && list[i + 1].GetUniqueId() == 0; i++)
			{
				num += list[i].GetSelectNum();
			}
			DecomposeItemInfo val = DecomposeItemInfo.Create();
			val.ItemId = list[i].GetConfigId();
			val.IncrId = list[i].GetUniqueId();
			val.Count = num + list[i].GetSelectNum();
			itemList.Add(val);
			if (val.IncrId > 0 && VisionEquipGroupModel.Instance.CheckVisionConsumeBreakGroup(val.IncrId, val.Count))
			{
				flag = true;
			}
			if (PhantomStackUtil.IsStackedPhantom(val.IncrId))
			{
				stackSelectedCount += val.Count;
			}
			if (list[i].GetQuality() >= 4)
			{
				ifHighQuality = true;
			}
			if (flag || stackSelectedCount > 0 || (!flag2 & ifHighQuality))
			{
				flag2 = true;
			}
		}
		if (InventoryModel.Instance.IsConfirmDestruction || !flag2)
		{
			confirmCallback();
		}
		else if (flag)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DestroyVisionInGroup);
			confirmBoxDataNew.FunctionMap.Add(2, openConfirmDestroyConfirm);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			openConfirmDestroyConfirm();
		}
		void confirmCallback()
		{
			InventoryController.Instance.ItemDestructPreviewRequest(itemList.ToArray());
		}
		void openConfirmDestroyConfirm()
		{
			if (stackSelectedCount > 0)
			{
				ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(ifHighQuality ? EConfirmBoxConfigId.ItemDestroyStackHighQualityConfirm : EConfirmBoxConfigId.ItemDestroyStackConfirm);
				confirmBoxDataNew2.SetTextArgs(stackSelectedCount.ToString());
				confirmBoxDataNew2.HasToggle = true;
				confirmBoxDataNew2.ToggleText = ConfigMultiTextLang.GetLocalTextNew("Text_ItemRecycleConfirmToggle_text", (string)null);
				confirmBoxDataNew2.SetToggleFunction(OnClickedNotShowConfirm);
				confirmBoxDataNew2.FunctionMap.Add(2, confirmCallback);
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew2);
			}
			else if (ifHighQuality)
			{
				ConfirmBoxDataNew confirmBoxDataNew3 = new ConfirmBoxDataNew(EConfirmBoxConfigId.ItemDestructionConfirm);
				confirmBoxDataNew3.HasToggle = true;
				confirmBoxDataNew3.ToggleText = ConfigMultiTextLang.GetLocalTextNew("Text_ItemRecycleConfirmToggle_text", (string)null);
				confirmBoxDataNew3.SetToggleFunction(OnClickedNotShowConfirm);
				confirmBoxDataNew3.FunctionMap.Add(2, confirmCallback);
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew3);
			}
			else
			{
				confirmCallback();
			}
		}
	}

	private void OnClickedNotShowConfirm(bool toggleState)
	{
		InventoryModel.Instance.IsConfirmDestruction = toggleState;
	}

	private void OnClickedAllSelect(EToggleState toggleState)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		if (ViewMode == ItemViewDefine.EItemOperationMode.Destruction)
		{
			selectAll((int)toggleState == 1);
		}
		void selectAll(bool selectOn)
		{
			if (!selectOn)
			{
				foreach (ItemViewData itemViewData in ItemViewDataList)
				{
					if (itemViewData.IsItemCanDestroy() && itemViewData.GetUniqueId() != 0)
					{
						TrySetItemDestroyModeSelectOn(isSelectedOn: false, itemViewData);
					}
				}
				return;
			}
			foreach (ItemViewData item in new List<ItemViewData>(SelectItemSet))
			{
				int destroyStackCount = GetDestroyStackCount(item);
				if (item.GetSelectNum() < destroyStackCount)
				{
					SetItemDestroyModeSelectCount(item, destroyStackCount);
				}
			}
			foreach (ItemViewData itemViewData2 in ItemViewDataList)
			{
				if (IsDestroyModeSelectMax())
				{
					break;
				}
				if (!itemViewData2.GetSelectOn() && itemViewData2.IsItemCanDestroy() && itemViewData2.GetUniqueId() != 0)
				{
					TrySetItemDestroyModeSelectOn(isSelectedOn: true, itemViewData2);
				}
			}
		}
	}

	private void OnClickedManage()
	{
		int num = SelectedItemViewData?.GetUniqueId() ?? 0;
		ItemViewData? selectedItemViewData = SelectedItemViewData;
		if (selectedItemViewData == null || selectedItemViewData.GetItemDataType() != InventoryDefine.EItemDataType.PhantomItem)
		{
			num = 0;
		}
		UiManager.Instance.OpenView(EUiViewName.PhantomManageView, num);
	}

	private void OnClickedRecovery()
	{
		CalabashController.Instance.JumpToCalabashRootView(EUiTabViewName.VisionRecoveryTabView);
	}

	protected int SortViewDataSelectOn(ItemViewData dataA, ItemViewData dataB)
	{
		int selectOn = (dataA.GetSelectOn() ? 1 : 0);
		return (dataB.GetSelectOn() ? 1 : 0) - selectOn;
	}

	protected int SortViewDataConfigId(ItemViewData dataA, ItemViewData dataB)
	{
		return dataA.GetConfigId() - dataB.GetConfigId();
	}

	private void RefreshNumberSelect(ItemViewData? itemViewData)
	{
		if (itemViewData != null)
		{
			INumberSelectData data = new INumberSelectData
			{
				MaxNumber = itemViewData.GetCount(),
				GetExchangeTableText = GetExchangeTableText,
				ValueChangeFunction = ValueChangeFunction
			};
			NumberSelect.Init(data);
		}
	}

	private TableTextArgNew GetExchangeTableText(int selectValue)
	{
		return new TableTextArgNew(TextConfig.Instance.GetTextContentIdById("ItemRecycleCount"), new _003C_003Ez__ReadOnlySingleElementList<object>(selectValue));
	}

	private void ValueChangeFunction(int selectValue)
	{
		if (SelectedItemViewData != null)
		{
			int num = ItemViewDataList.IndexOf(SelectedItemViewData);
			if (num >= 0)
			{
				SelectedItemViewData.SetSelectNum(selectValue);
				ItemScrollView.RefreshGridProxy(num);
			}
		}
	}

	private void SelectTypeIndexByOpenParam()
	{
		if (OpenParam == null)
		{
			return;
		}
		if (!(OpenParam is int))
		{
			Log.Instance.Error((ELogModule)53, (ELogAuthor)88, "跳转参数类型错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int num = (int)OpenParam;
		AttributeItemData attributeItemData = InventoryModel.Instance.GetAttributeItemData(num);
		if (attributeItemData == null)
		{
			Log.Instance.Warn((ELogModule)53, (ELogAuthor)88, "要定位的背包物品不存在", new ReadOnlySpan<(string, object)>(("uniqueId", (object)num)));
			return;
		}
		InventoryDefine.EItemMainTypeId? mainType = attributeItemData.GetMainType();
		int num2 = ItemTypeList.FindIndex((ItemMainType item) => item.Id == (int)mainType.Value);
		if (num2 != -1)
		{
			InventoryModel.Instance.SetSelectedTypeIndex(num2);
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("uniqueId", num);
		buffer[1] = ("mainType", mainType);
		instance.Warn((ELogModule)53, (ELogAuthor)88, "要定位的物品找不到对应页签", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void SelectGridIndexByOpenParam(List<ItemViewData> itemViewDataList)
	{
		if (OpenParam == null)
		{
			return;
		}
		if (!(OpenParam is int))
		{
			Log.Instance.Error((ELogModule)53, (ELogAuthor)88, "跳转参数类型错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int uniqueId = (int)OpenParam;
		int num = itemViewDataList.FindIndex((ItemViewData item) => item.GetUniqueId() == uniqueId);
		if (num != -1)
		{
			SaveCurrentMarkPositionByGridIndex(num, uniqueId);
		}
		else
		{
			Log.Instance.Warn((ELogModule)53, (ELogAuthor)88, "要定位的物品找不到对应格子", new ReadOnlySpan<(string, object)>(("uniqueId", (object)uniqueId)));
		}
		OpenParam = null;
	}

	private void SaveCurrentMarkPositionByGridIndex(int gridIndex, int uniqueId)
	{
		int selectedTypeIndex = InventoryModel.Instance.GetSelectedTypeIndex();
		TabMarkPositions[selectedTypeIndex] = gridIndex;
		TabMarkUniqueIds[selectedTypeIndex] = uniqueId;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams[0] == "Filter")
		{
			UUIItem filterToggleItem = FilterSortEntrance.GetFilterToggleItem();
			if (filterToggleItem == null)
			{
				return null;
			}
			return new UUIItem[2] { filterToggleItem, filterToggleItem };
		}
		return null;
	}

	public virtual bool TryGetMember(string key, out object value)
	{
		switch (key)
		{
		case "SelectedItemViewData":
			value = SelectedItemViewData;
			return true;
		case "SelectedItemIndex":
			value = SelectedItemIndex;
			return true;
		case "AccessPathButtonList":
			value = AccessPathButtonList;
			return true;
		case "ItemScrollView":
			value = ItemScrollView;
			return true;
		case "FilterSortEntrance":
			value = FilterSortEntrance;
			return true;
		case "RefreshCdTimerId":
			value = RefreshCdTimerId;
			return true;
		case "CurrentCdItemMap":
			value = CurrentCdItemMap;
			return true;
		case "CommonCurrencyItem1":
			value = CommonCurrencyItem1;
			return true;
		case "CommonCurrencyItem2":
			value = CommonCurrencyItem2;
			return true;
		case "ItemViewDataList":
			value = ItemViewDataList;
			return true;
		case "ItemViewDataMap":
			value = ItemViewDataMap;
			return true;
		case "TabComponent":
			value = TabComponent;
			return true;
		case "ItemTypeList":
			value = ItemTypeList;
			return true;
		case "LevelSequencePlayer":
			value = LevelSequencePlayer;
			return true;
		case "ItemTipsComponent":
			value = ItemTipsComponent;
			return true;
		case "TipsButtonRelationMap":
			value = TipsButtonRelationMap;
			return true;
		case "TipsButtonIndexMap":
			value = TipsButtonIndexMap;
			return true;
		case "TabMarkPositions":
			value = TabMarkPositions;
			return true;
		case "TabMarkUniqueIds":
			value = TabMarkUniqueIds;
			return true;
		case "ViewMode":
			value = ViewMode;
			return true;
		case "NumberSelect":
			value = NumberSelect;
			return true;
		case "IsReloadData":
			value = IsReloadData;
			return true;
		case "IsReSelectType":
			value = IsReSelectType;
			return true;
		case "IsMaxCapacityViewShow":
			value = IsMaxCapacityViewShow;
			return true;
		case "IsMaxCapacityFlag":
			value = IsMaxCapacityFlag;
			return true;
		case "InvalidItemTempList":
			value = InvalidItemTempList;
			return true;
		case "IsInvalidItemViewShow":
			value = IsInvalidItemViewShow;
			return true;
		case "CacheExpireShowDataList":
			value = CacheExpireShowDataList;
			return true;
		case "IsExpireConvertItemViewShow":
			value = IsExpireConvertItemViewShow;
			return true;
		case "DestroyViewMode":
			value = DestroyViewMode;
			return true;
		case "SelectItemSet":
			value = SelectItemSet;
			return true;
		default:
			value = null;
			return false;
		}
	}

	public virtual void SetMember(string key, object value)
	{
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Expected Obj, but got Unknown
		switch (key)
		{
		case "SelectedItemViewData":
			SelectedItemViewData = (ItemViewData)value;
			break;
		case "SelectedItemIndex":
		{
			int selectedItemIndex;
			if (value is double num)
			{
				selectedItemIndex = (int)num;
			}
			else if (value is float num2)
			{
				selectedItemIndex = (int)num2;
			}
			else if (value is int num3)
			{
				selectedItemIndex = num3;
			}
			else
			{
				selectedItemIndex = (int)((!(value is long num4)) ? ((int)value) : num4);
			}
			SelectedItemIndex = selectedItemIndex;
			break;
		}
		case "ItemScrollView":
			ItemScrollView = (LoopScrollView<InventoryMediumItemGrid, ItemViewData>)value;
			break;
		case "FilterSortEntrance":
			FilterSortEntrance = (FilterSortEntrance<ItemViewData>)value;
			break;
		case "RefreshCdTimerId":
			RefreshCdTimerId = (TimerHandle)value;
			break;
		case "CommonCurrencyItem1":
			CommonCurrencyItem1 = (CommonCurrencyItem)value;
			break;
		case "CommonCurrencyItem2":
			CommonCurrencyItem2 = (CommonCurrencyItem)value;
			break;
		case "ItemViewDataList":
			ItemViewDataList = (List<ItemViewData>)value;
			break;
		case "TabComponent":
			TabComponent = (TabComponentWithCaptionItem<CommonTabItem>)value;
			break;
		case "ItemTypeList":
			ItemTypeList = (List<ItemMainType>)value;
			break;
		case "LevelSequencePlayer":
			LevelSequencePlayer = (LevelSequencePlayer)value;
			break;
		case "ItemTipsComponent":
			ItemTipsComponent = (ItemTipsWithButtonComponent)value;
			break;
		case "TipsButtonRelationMap":
			TipsButtonRelationMap = (Dictionary<ItemViewDefine.ETipsButtonType, IButtonInfo>)value;
			break;
		case "TipsButtonIndexMap":
			TipsButtonIndexMap = (Dictionary<ItemViewDefine.ETipsButtonType, int>)value;
			break;
		case "TabMarkPositions":
			TabMarkPositions = (int[])value;
			break;
		case "TabMarkUniqueIds":
			TabMarkUniqueIds = (int[])value;
			break;
		case "ViewMode":
			ViewMode = (ItemViewDefine.EItemOperationMode)value;
			break;
		case "NumberSelect":
			NumberSelect = (NumberSelectComponent)value;
			break;
		case "IsReloadData":
			IsReloadData = (bool)value;
			break;
		case "IsReSelectType":
			IsReSelectType = (bool)value;
			break;
		case "IsMaxCapacityViewShow":
			IsMaxCapacityViewShow = (bool)value;
			break;
		case "IsMaxCapacityFlag":
			IsMaxCapacityFlag = (bool)value;
			break;
		case "InvalidItemTempList":
			InvalidItemTempList = (List<Dictionary<int, int>>)value;
			break;
		case "IsInvalidItemViewShow":
			IsInvalidItemViewShow = (bool)value;
			break;
		case "IsExpireConvertItemViewShow":
			IsExpireConvertItemViewShow = (bool)value;
			break;
		case "DestroyViewMode":
			DestroyViewMode = (ItemViewDefine.EDestroyViewMode)value;
			break;
		default:
			throw new KeyNotFoundException("设置InventoryView成员属性失败" + key + ")");
		}
	}
}
