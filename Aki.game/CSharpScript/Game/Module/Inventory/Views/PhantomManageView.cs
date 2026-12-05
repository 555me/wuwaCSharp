using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using FilterDefine;
using UnrealEngine;

namespace CSharpScript.Game.Module.Inventory.Views;

public class PhantomManageView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomManageView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomManageView phantomManageView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					phantomManageView.BtnLock = new ButtonItem();
					phantomManageView.BtnDispose = new ButtonItem();
					phantomManageView.BtnLock.SetFunction(phantomManageView.OnClickedBtnLock);
					phantomManageView.BtnDispose.SetFunction(phantomManageView.OnClickedBtnDispose);
					list.Add(phantomManageView.BtnLock.CreateThenShowByActorAsync(((UActorComponent)phantomManageView.GetItem(15)).GetOwner()));
					list.Add(phantomManageView.BtnDispose.CreateThenShowByActorAsync(((UActorComponent)phantomManageView.GetItem(14)).GetOwner()));
					phantomManageView.ItemTipsComponent = new ItemTipsWithButtonComponent();
					list.Add(phantomManageView.ItemTipsComponent.CreateByActorAsync(((UActorComponent)phantomManageView.GetItem(7)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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
	private struct _003COnDisposeConfirm_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomManageView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomManageView phantomManageView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					HashSet<int> selectSet = phantomManageView.ViewModel.GetSelectSet();
					int[] array = new int[selectSet.Count];
					selectSet.CopyTo(array);
					val = InventoryController.Instance.PhantomFuncValueBatchRequest(array, (PhantomBatchOper)1).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnDisposeConfirm_003Ed__52>(ref val, ref this);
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
					ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_Warning07");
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
	private struct _003COnLockConfirm_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomManageView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomManageView phantomManageView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b3;
				}
				HashSet<int> selectSet = phantomManageView.ViewModel.GetSelectSet();
				if (selectSet.Count > 0)
				{
					int[] array = new int[selectSet.Count];
					selectSet.CopyTo(array);
					val = InventoryController.Instance.PhantomFuncValueBatchRequest(array, (PhantomBatchOper)0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnLockConfirm_003Ed__53>(ref val, ref this);
						return;
					}
					goto IL_00b3;
				}
				ScrollingTipsController.Instance.ShowTipsByTextId("PhantomManage_Tips01");
				goto end_IL_000e;
				IL_00b3:
				if (val.GetResult())
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_Warning05");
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnResetConfirm_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomManageView _003C_003E4__this;

		public bool fromLock;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomManageView phantomManageView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b3;
				}
				HashSet<int> selectSet = phantomManageView.ViewModel.GetSelectSet();
				if (selectSet.Count > 0)
				{
					int[] array = new int[selectSet.Count];
					selectSet.CopyTo(array);
					val = InventoryController.Instance.PhantomFuncValueBatchRequest(array, (PhantomBatchOper)2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnResetConfirm_003Ed__54>(ref val, ref this);
						return;
					}
					goto IL_00b3;
				}
				ScrollingTipsController.Instance.ShowTipsByTextId("PhantomManage_Tips01");
				goto end_IL_000e;
				IL_00b3:
				if (val.GetResult())
				{
					string textId = (fromLock ? "PhantomProject_Warning06" : "PhantomProject_Warning08");
					ScrollingTipsController.Instance.ShowTipsByTextId(textId);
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

	private int OpenParamId;

	private int SelectId;

	private InventoryDefine.EItemDataFunctionValue? AllSameState;

	private List<PhantomItemData> AllData = new List<PhantomItemData>();

	private PhantomManageViewModel? ViewModel;

	private LoopScrollView<PhantomManageMediumItemGrid, PhantomItemData>? ItemScroll;

	private FilterEntrance<PhantomItemData>? FilterEntrance;

	private PopupCaptionItem? CaptionItem;

	private ItemTipsWithButtonComponent? ItemTipsComponent;

	private ButtonItem? BtnLock;

	private ButtonItem? BtnDispose;

	private bool ShowStrengthened;

	protected override void OnRegisterComponent()
	{
		int num = 20;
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
		span[num2] = (4, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (18, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (19, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 7;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action(OnClickedBtnClose));
		num++;
		span2[num] = (12, new Action<EToggleState>(OnClickedBtnSelectAll));
		num++;
		span2[num] = (13, new Action(OnClickedBtnClearSelect));
		num++;
		span2[num] = (11, new Action(OnClickedBtnConfig));
		num++;
		span2[num] = (17, new Action(OnClickedBtnSmartDiscard));
		num++;
		span2[num] = (18, new Action(OnClickedBtnManage));
		num++;
		span2[num] = (19, new Action<EToggleState>(OnToggleShowStrengthened));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ViewModel = new PhantomManageViewModel();
		ViewModel.Bind(OnViewModelUpdate);
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(4);
		AActor owner = ((UActorComponent)GetItem(5)).GetOwner();
		ItemScroll = new LoopScrollView<PhantomManageMediumItemGrid, PhantomItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), InitItem);
		PhantomManageMediumItemGrid.CallbackCheckTips = CheckItemTips;
		PhantomManageMediumItemGrid.CallbackCheckSelect = CheckItemSelect;
		PhantomManageMediumItemGrid.CallbackListenerFocus = OnListenerFocus;
		FilterEntrance = new FilterEntrance<PhantomItemData>(GetItem(8), OnFilterSortRefresh);
		CaptionItem = new PopupCaptionItem(GetItem(1));
		CaptionItem.SetHelpBtnActive(state: false);
		CaptionItem.SetCloseBtnShowState(state: false);
	}

	protected override void OnBeforeShow()
	{
		OpenParamId = (OpenParam as int?).GetValueOrDefault();
		if (((OpenParamId > 0) ? InventoryModel.Instance.GetPhantomItemData(OpenParamId) : null) != null)
		{
			SelectId = OpenParamId;
		}
		else
		{
			SelectId = 0;
		}
		SetButtonUiActive(11, value: false);
		RefreshCapacity();
		ClearInvalidSelectItems();
		RefreshList();
		RefreshBtn();
	}

	private void ClearInvalidSelectItems()
	{
		foreach (int item in new List<int>(ViewModel.GetSelectSet()))
		{
			if (InventoryModel.Instance.GetPhantomItemData(item) == null)
			{
				ViewModel.GetSelectSet().Clear();
				break;
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		ViewModel.UnBind(OnViewModelUpdate);
		ViewModel.ClearSelectSet();
		ClearFilterData();
	}

	private void RefreshCapacity()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemMainTypeConfig = InventoryConfig.Instance.GetItemMainTypeConfig(3);
		if (itemMainTypeConfig.HasValue)
		{
			ItemMainType value = itemMainTypeConfig.Value;
			int packageId = value.PackageId;
			Nullable packageConfig = InventoryConfig.Instance.GetPackageConfig(packageId);
			int count = InventoryModel.Instance.GetItemDataBaseByMainType(InventoryDefine.EItemMainTypeId.Phantom).Count;
			int num = 0;
			if (packageConfig.HasValue)
			{
				PackageCapacity value2 = packageConfig.Value;
				num = value2.Capacity;
			}
			UUIText text = GetText(2);
			if (count >= num)
			{
				text.SetText($"<color=red>{count}</color>/{num}", true);
			}
			else
			{
				text.SetText($"{count}/{num}", true);
			}
		}
	}

	private void RefreshList()
	{
		HashSet<ItemDataBase> itemDataBaseByMainType = InventoryModel.Instance.GetItemDataBaseByMainType(InventoryDefine.EItemMainTypeId.Phantom);
		List<PhantomItemData> list = new List<PhantomItemData>();
		foreach (PhantomItemData item in itemDataBaseByMainType)
		{
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(item.GetUniqueId());
			if (phantomBattleData != null && (ShowStrengthened || phantomBattleData.GetPhantomLevel() <= 0))
			{
				list.Add(item);
			}
		}
		FilterEntrance.UpdateDataWithConfig(EFilterSortGroupId.PhantomManage, EFilterSortConfigId.PhantomManage, list, "");
	}

	private void RefreshItem(PhantomItemData itemData)
	{
		RefreshTips(itemData);
		RefreshRedDot(itemData);
		RefreshNew(itemData);
		RefreshSelect(itemData);
	}

	private void RefreshTips(PhantomItemData itemData)
	{
		int configId = itemData.GetConfigId();
		int uniqueId = itemData.GetUniqueId();
		ItemTipsData tipsDataById = ItemTipsComponentUtilTool.GetTipsDataById(configId, uniqueId);
		if (tipsDataById != null)
		{
			ItemTipsComponent.RefreshTips(tipsDataById);
			ItemTipsComponent.SetVisible(isShow: true);
		}
		else
		{
			ItemTipsComponent.SetVisible(isShow: false);
		}
		ItemTipsComponent.SetTipsComponentLockButton(isShow: false);
	}

	private void RefreshRedDot(PhantomItemData itemData)
	{
		InventoryModel instance = InventoryModel.Instance;
		int configId = itemData.GetConfigId();
		int uniqueId = itemData.GetUniqueId();
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(configId);
		if (itemConfigData != null && itemConfigData.RedDotDisableRule == InventoryDefine.ERedDotDisableRule.AfterSelect)
		{
			instance.RemoveRedDotAttributeItem(uniqueId);
		}
		instance.SaveNewAttributeItemUniqueIdList();
		instance.SaveRedDotAttributeItemUniqueIdList();
	}

	private void RefreshNew(PhantomItemData itemData)
	{
		InventoryModel.Instance.RemoveNewAttributeItem(itemData.GetUniqueId());
	}

	private void RefreshSelect(PhantomItemData itemData)
	{
		int gridIndex = AllData.IndexOf(itemData);
		if (ItemScroll.IsGridDisplaying(gridIndex))
		{
			ItemScroll.RefreshGridProxy(gridIndex);
		}
	}

	private void RefreshBtn()
	{
		InventoryDefine.EItemDataFunctionValue? allSameState = CheckSelectStateSame();
		AllSameState = allSameState;
		string textId = ((AllSameState == InventoryDefine.EItemDataFunctionValue.Lock) ? "PhantomManage_UnLock" : "PhantomManage_Lock");
		BtnLock.SetLocalTextNew(textId);
		string textId2 = ((AllSameState == InventoryDefine.EItemDataFunctionValue.Deprecate) ? "PhantomManage_Reset" : "PhantomManage_Discard");
		BtnDispose.SetLocalTextNew(textId2);
	}

	private void OnViewModelUpdate(EPhantomManageViewData data)
	{
		if (data == EPhantomManageViewData.SelectSet)
		{
			RefreshBtn();
		}
	}

	private int ComparePhantomDefaultSort(PhantomItemData dataA, PhantomItemData dataB)
	{
		PhantomBattleModel instance = PhantomBattleModel.Instance;
		int num = instance.GetPhantomBattleData(dataA.GetUniqueId())?.GetQuality() ?? 0;
		int num2 = instance.GetPhantomBattleData(dataB.GetUniqueId())?.GetQuality() ?? 0;
		if (num != num2)
		{
			return num2 - num;
		}
		int configId = dataA.GetConfigId();
		int configId2 = dataB.GetConfigId();
		if (configId != configId2)
		{
			return configId2 - configId;
		}
		return dataB.GetUniqueId() - dataA.GetUniqueId();
	}

	private void OnFilterSortRefresh(List<PhantomItemData> list, bool isOutSideChange, EFilterSortType operationType)
	{
		if (!isOutSideChange)
		{
			ResetSelectOnFilter();
		}
		list.Sort(ComparePhantomDefaultSort);
		AllData = list;
		ItemScroll.RefreshByData(list);
		ItemTipsComponent.SetVisible(AllData.Count > 0);
		GetItem(16).SetUIActive(AllData.Count <= 0);
		if (AllData.Count > 0)
		{
			if (OpenParamId > 0)
			{
				RefreshOpenParamItem();
				return;
			}
			PhantomItemData phantomItemData = AllData[0];
			RefreshTipsGrid(phantomItemData.GetUniqueId());
			RefreshTips(phantomItemData);
		}
	}

	private void RefreshOpenParamItem()
	{
		for (int i = 0; i < AllData.Count; i++)
		{
			PhantomItemData phantomItemData = AllData[i];
			if (phantomItemData.GetUniqueId() == OpenParamId)
			{
				ItemScroll.RefreshGridProxy(i);
				RefreshItem(phantomItemData);
				ItemScroll.ScrollToGridIndex(i);
				break;
			}
		}
		OpenParamId = 0;
	}

	private void RefreshTipsGrid(int newUniqueId)
	{
		int selectId = SelectId;
		SelectId = newUniqueId;
		for (int i = 0; i < AllData.Count; i++)
		{
			int uniqueId = AllData[i].GetUniqueId();
			if (selectId == uniqueId || SelectId == uniqueId)
			{
				ItemScroll.RefreshGridProxy(i);
			}
		}
	}

	private void OnItemFuncValueChange(int changeId)
	{
		RefreshBtn();
		for (int i = 0; i < AllData.Count; i++)
		{
			int uniqueId = AllData[i].GetUniqueId();
			if (changeId == uniqueId)
			{
				ItemScroll.RefreshGridProxy(i);
				break;
			}
		}
	}

	private void OnItemFuncValueBatchChange(IReadOnlyList<int> uniqueIdList)
	{
		for (int i = 0; i < AllData.Count; i++)
		{
			int uniqueId = AllData[i].GetUniqueId();
			bool flag = false;
			foreach (int uniqueId2 in uniqueIdList)
			{
				if (uniqueId2 == uniqueId)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				ItemScroll.RefreshGridProxy(i);
			}
		}
		RefreshBtn();
	}

	private void OnListenerFocus(PhantomItemData data)
	{
		RefreshTipsGrid(data.GetUniqueId());
		RefreshTips(data);
	}

	private bool CheckItemSelect(PhantomItemData data)
	{
		return ViewModel.GetSelectSet().Contains(data.GetUniqueId());
	}

	private bool CheckItemTips(PhantomItemData data)
	{
		return data.GetUniqueId() == SelectId;
	}

	private InventoryDefine.EItemDataFunctionValue? CheckSelectStateSame()
	{
		HashSet<int> selectSet = ViewModel.GetSelectSet();
		if (selectSet.Count == 0)
		{
			return null;
		}
		InventoryDefine.EItemDataFunctionValue? eItemDataFunctionValue = null;
		foreach (int item in selectSet)
		{
			InventoryDefine.EItemDataFunctionValue functionValueType = InventoryModel.Instance.GetPhantomItemData(item).GetFunctionValueType();
			if (!eItemDataFunctionValue.HasValue)
			{
				eItemDataFunctionValue = functionValueType;
			}
			else if (functionValueType != eItemDataFunctionValue)
			{
				return null;
			}
		}
		return eItemDataFunctionValue;
	}

	private bool CheckSelectHasLock(HashSet<int> uniqueIdSet)
	{
		if (uniqueIdSet.Count == 0)
		{
			return false;
		}
		foreach (int item in uniqueIdSet)
		{
			if (InventoryModel.Instance.GetPhantomItemData(item).GetFunctionValueType() == InventoryDefine.EItemDataFunctionValue.Lock)
			{
				return true;
			}
		}
		return false;
	}

	private bool OnItemCanExecuteChange(object data, bool isForceSelected, EToggleState state)
	{
		return isForceSelected;
	}

	private void OnClickedItem(MediumItemGridExtendCallback callbackData)
	{
		PhantomItemData phantomItemData = callbackData.Data as PhantomItemData;
		ViewModel.SwitchSelectState(phantomItemData.GetUniqueId());
		RefreshTipsGrid(phantomItemData.GetUniqueId());
		RefreshItem(phantomItemData);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnItemFuncValueChange, OnItemFuncValueChange);
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.OnItemFuncValueBatchChange, OnItemFuncValueBatchChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnItemFuncValueChange, (Delegate)new Action<int>(OnItemFuncValueChange));
		EventSystem.Instance.Remove(EEventName.OnItemFuncValueBatchChange, (Delegate)new Action<IReadOnlyList<int>>(OnItemFuncValueBatchChange));
	}

	private PhantomManageMediumItemGrid InitItem()
	{
		PhantomManageMediumItemGrid phantomManageMediumItemGrid = new PhantomManageMediumItemGrid();
		phantomManageMediumItemGrid.SetUseFixedAsync(bUseFixedAsync: true);
		phantomManageMediumItemGrid.BindOnExtendToggleStateChanged(OnClickedItem);
		phantomManageMediumItemGrid.BindOnCanExecuteChange(OnItemCanExecuteChange);
		return phantomManageMediumItemGrid;
	}

	private void ClearFilterData()
	{
		int filterIdConst = InventoryModel.Instance.GetFilterIdConst();
		FilterStorageData data = new FilterStorageData
		{
			ConfigId = filterIdConst,
			SelectRuleMap = new Dictionary<FilterDefine.EFilterType, List<int>>()
		};
		FilterModel.Instance.SetFilterConfigData(EFilterSortConfigId.PhantomManage, 43, data, "");
	}

	private void OnClickedBtnClose()
	{
		CloseMe();
	}

	private void OnClickedBtnSelectAll(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			foreach (PhantomItemData allDatum in AllData)
			{
				ViewModel.SetSelectState(allDatum.GetUniqueId(), add: true);
			}
			ItemScroll.RefreshAllGridProxies();
		}
		else
		{
			OnClickedBtnClearSelect();
		}
	}

	private void OnClickedBtnClearSelect()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		foreach (int item in ViewModel.GetSelectSet())
		{
			ViewModel.SetSelectState(item, add: false);
		}
		ItemScroll.RefreshAllGridProxies();
		GetExtendToggle(12).SetToggleState((EToggleState)0, false, false, false);
	}

	private void ResetSelectOnFilter()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel.GetSelectSet().Count > 0)
		{
			ViewModel.ClearSelectSet();
		}
		GetExtendToggle(12).SetToggleState((EToggleState)0, false, false, false);
	}

	private void OnClickedBtnLock(int __)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (CheckSelectStateSame() != InventoryDefine.EItemDataFunctionValue.Lock)
		{
			OnLockConfirm();
		}
		else
		{
			OnResetConfirm(fromLock: true);
		}
	}

	private void OnClickedBtnDispose(int __)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (CheckSelectStateSame() != InventoryDefine.EItemDataFunctionValue.Deprecate)
		{
			ShowDisposeConfirm();
		}
		else
		{
			OnResetConfirm(fromLock: false);
		}
	}

	private void ShowDisposeConfirm()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> selectSet = ViewModel.GetSelectSet();
		if (selectSet.Count <= 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PhantomManage_Tips01");
		}
		else if (CheckSelectHasLock(selectSet))
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomManageBatchDisposeConfirm);
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				OnDisposeConfirm();
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			OnDisposeConfirm();
		}
	}

	[AsyncStateMachine(typeof(_003COnDisposeConfirm_003Ed__52))]
	private UniTask OnDisposeConfirm()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnDisposeConfirm_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnDisposeConfirm_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnLockConfirm_003Ed__53))]
	private UniTask OnLockConfirm()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnLockConfirm_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnLockConfirm_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnResetConfirm_003Ed__54))]
	private UniTask OnResetConfirm(bool fromLock)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnResetConfirm_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.fromLock = fromLock;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnResetConfirm_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickedBtnConfig()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.PhantomManageConfigView) || UiManager.Instance.IsViewHide(EUiViewName.PhantomManageConfigView))
		{
			UiManager.Instance.CloseView(EUiViewName.PhantomManageConfigView, OnCloseManageConfigView);
		}
		else
		{
			OnCloseManageConfigView(success: true);
		}
	}

	private void OnCloseManageConfigView(bool success)
	{
		if (success)
		{
			InventoryController.Instance.OpenManageConfigView();
		}
	}

	private void OnClickedBtnManage()
	{
		CalabashController.Instance.JumpToCalabashRootView(EUiTabViewName.VisionRecoveryTabView);
	}

	private void OnClickedBtnSmartDiscard()
	{
		UiManager.Instance.OpenView(EUiViewName.PhantomSmartDiscardPopupView, null, (bool success, int viewId) =>
		{
			UiViewBase uiViewBase = null;
			if (UiManager.Instance.IsViewOpen(EUiViewName.PhantomManageView))
			{
				uiViewBase = UiManager.Instance.GetViewByName(EUiViewName.PhantomManageView);
			}
			else if (UiManager.Instance.IsViewOpen(EUiViewName.InventoryView))
			{
				uiViewBase = UiManager.Instance.GetViewByName(EUiViewName.InventoryView);
			}
			uiViewBase?.AddChildViewById(viewId);
		});
	}

	private void OnToggleShowStrengthened(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		ShowStrengthened = (int)state == 1;
		RefreshList();
		RefreshBtn();
	}
}
