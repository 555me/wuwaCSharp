using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryGamepadLogicController
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSellSingleOne_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryGamepadLogicController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryGamepadLogicController honamiStoryGamepadLogicController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a2;
				}
				if (honamiStoryGamepadLogicController.CurItem != null)
				{
					HonamiStoryItemDataBase data = honamiStoryGamepadLogicController.CurItem.GetData();
					if (data != null)
					{
						EHonamiStoryBackpack backpack = ((honamiStoryGamepadLogicController.CurItem.GetBackpackType() == EHonamiStoryBackpackType.Inventory) ? EHonamiStoryBackpack.Inventory : EHonamiStoryBackpack.Player);
						val = HonamiStoryModel.Instance.SellSingleItem(data, backpack).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSellSingleOne_003Ed__44>(ref val, ref this);
							return;
						}
						goto IL_00a2;
					}
				}
				goto end_IL_000e;
				IL_00a2:
				if (val.GetResult())
				{
					HonamiStoryModel.Instance.SetBackpackLogicState(EHonamiStoryBackpackLogicState.Normal);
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
	private struct _003CSetLockStatus_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryGamepadLogicController _003C_003E4__this;

		private HonamiStoryItemDataBase _003CitemData_003E5__2;

		private EHonamiStoryBackpackType _003CbackpackType_003E5__3;

		private bool _003CcurLock_003E5__4;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryGamepadLogicController honamiStoryGamepadLogicController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f3;
				}
				if (honamiStoryGamepadLogicController.CurItem != null)
				{
					_003CitemData_003E5__2 = honamiStoryGamepadLogicController.CurItem.GetData();
					if (_003CitemData_003E5__2 != null)
					{
						_003CbackpackType_003E5__3 = honamiStoryGamepadLogicController.CurItem.GetBackpackType();
						_003CcurLock_003E5__4 = _003CitemData_003E5__2.IsLock();
						if (HonamiStoryDefine.Instance.HonamiBackpackTypeMap.TryGetValue(_003CbackpackType_003E5__3, out var value))
						{
							val = HonamiStoryController.Instance.RequestHonamiStoryLockItem(_003CitemData_003E5__2.GetIncId(), value, !_003CcurLock_003E5__4).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSetLockStatus_003Ed__47>(ref val, ref this);
								return;
							}
							goto IL_00f3;
						}
					}
				}
				goto end_IL_000e;
				IL_00f3:
				val.GetResult();
				_003CitemData_003E5__2.SetIsLock(!_003CcurLock_003E5__4);
				HonamiStoryModel.Instance.GetBackpackLogic()?.RefreshItemLockState(_003CitemData_003E5__2, _003CbackpackType_003E5__3);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CitemData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CitemData_003E5__2 = null;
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

	private HonamiStoryItemGridItem? CurItem;

	private HonamiStoryItemGridItem? CurSelectItem;

	private int CurItemDataId = -1;

	private HonamiStoryGamepadInteractController InteractController;

	private int CurPanelIndex = 1;

	private int CurPosition = -1;

	private int CurScrollingPosition = -1;

	private readonly Dictionary<int, HonamiStoryGridItemBase> JumpMap = new Dictionary<int, HonamiStoryGridItemBase>();

	private readonly Dictionary<UUIItem, HonamiStoryGridItemBase> BtnMap = new Dictionary<UUIItem, HonamiStoryGridItemBase>();

	private readonly Dictionary<UUIItem, HonamiStoryGridItemBase> ItemToGridMap = new Dictionary<UUIItem, HonamiStoryGridItemBase>();

	private readonly Vector2D TempPivot = Vector2D.Create();

	public void InitInteract(UUIItem attachPanel)
	{
		if (InteractController == null)
		{
			InteractController = new HonamiStoryGamepadInteractController();
		}
	}

	public void RegisterPanel(HonamiStoryBackpackPanelBase panel)
	{
		InteractController.RegisterPanel(panel);
	}

	public void RegisterBtnToGrid(UUIItem btnItem, HonamiStoryGridItemBase gridItem)
	{
		BtnMap[btnItem] = gridItem;
	}

	public void RegisterItemToGrid(UUIItem realItem, HonamiStoryGridItemBase gridItem)
	{
		ItemToGridMap[realItem] = gridItem;
	}

	public void SetCurItem(HonamiStoryItemGridItem? item)
	{
		CurItem = item;
		CurItemDataId = item?.GetData()?.GetIncId() ?? (-1);
	}

	public void SetScrollingPosition(int position)
	{
		CurScrollingPosition = position;
	}

	public HonamiStoryItemGridItem? GetCurItem()
	{
		return CurItem;
	}

	public HonamiStoryItemGridItem? GetSelectItem()
	{
		return null;
	}

	public int GetScrollingPosition()
	{
		return CurScrollingPosition;
	}

	public HonamiStoryGridItemBase? GetGridItemByAnyItem(UUIItem anyItem)
	{
		HonamiStoryGridItemBase value = null;
		BtnMap.TryGetValue(anyItem, out value);
		if (value == null)
		{
			ItemToGridMap.TryGetValue(anyItem, out value);
		}
		return value;
	}

	public HonamiStoryGridItemBase? GetGridItemByBtnItem(UUIItem btnItem)
	{
		if (BtnMap.TryGetValue(btnItem, out HonamiStoryGridItemBase value))
		{
			return value;
		}
		return null;
	}

	public int GetCurPanelIndex()
	{
		return CurPanelIndex;
	}

	public HonamiStoryGamepadInteractController GetInteractController()
	{
		return InteractController;
	}

	public int GetBackpackTypeByPanelIndex(int index)
	{
		int result = -1;
		switch (index)
		{
		case 1:
			result = 3;
			break;
		case 2:
			result = (IsInGame() ? 1 : 0);
			break;
		case 3:
			result = 2;
			break;
		}
		return result;
	}

	public bool IsInGame()
	{
		return HonamiStoryUtil.CheckInHonamiStoryDungeon();
	}

	private (int, bool) GetMousePositionNearlyPanelData()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		Vector2D mouseViewportPosition = UiNavigationNewController.Instance.GetMouseViewportPosition();
		if (mouseViewportPosition == null)
		{
			return (-1, false);
		}
		int count = InteractController.PanelBaseList.Count;
		int item = -1;
		bool item2 = false;
		for (int i = 0; i < count; i++)
		{
			HonamiStoryBackpackPanelBase honamiStoryBackpackPanelBase = InteractController.PanelBaseList[i];
			TempPivot.Set(0.0, 0.0);
			UUIItem? rootItem = honamiStoryBackpackPanelBase.GetRootItem();
			FVector2D val = TempPivot.ToUeVector2D(false);
			FVector2D positionInViewportWithPivot = rootItem.GetPositionInViewportWithPivot(true, ref val);
			TempPivot.Set(1.0, 1.0);
			UUIItem? rootItem2 = honamiStoryBackpackPanelBase.GetRootItem();
			val = TempPivot.ToUeVector2D(false);
			FVector2D positionInViewportWithPivot2 = rootItem2.GetPositionInViewportWithPivot(true, ref val);
			if (mouseViewportPosition.X < (double)positionInViewportWithPivot.X)
			{
				break;
			}
			item2 = mouseViewportPosition.X <= (double)positionInViewportWithPivot2.X;
			item = i;
		}
		return (item, item2);
	}

	public void JumpToPrevPanelNew()
	{
		(int, bool) mousePositionNearlyPanelData = GetMousePositionNearlyPanelData();
		int item = mousePositionNearlyPanelData.Item1;
		bool item2 = mousePositionNearlyPanelData.Item2;
		int num = -1;
		if (item2)
		{
			num = ((item - 1 < 0) ? (InteractController.PanelBaseList.Count - 1) : (item - 1));
		}
		else
		{
			num = ((item < 0) ? (InteractController.PanelBaseList.Count - 1) : item);
		}
		HonamiStoryBackpackPanelBase honamiStoryBackpackPanelBase = InteractController.PanelBaseList[num];
		if (honamiStoryBackpackPanelBase != null)
		{
			UiNavigationNewController.Instance.SetNavigationMousePositionForView(honamiStoryBackpackPanelBase.GetRootItem());
		}
	}

	public void JumpToNextPanelNew()
	{
		int item = GetMousePositionNearlyPanelData().Item1;
		int index = ((item + 1 <= InteractController.PanelBaseList.Count - 1) ? (item + 1) : 0);
		HonamiStoryBackpackPanelBase honamiStoryBackpackPanelBase = InteractController.PanelBaseList[index];
		if (honamiStoryBackpackPanelBase != null)
		{
			UiNavigationNewController.Instance.SetNavigationMousePositionForView(honamiStoryBackpackPanelBase.GetRootItem());
		}
	}

	public void SetPanelIndexByGridItem(HonamiStoryGridItemBase gridItem)
	{
		CurPanelIndex = InteractController.GetPanelIndexByGridItem(gridItem);
		HonamiStoryItemDataBase data = gridItem.GetData();
		if (data != null)
		{
			CurPosition = data.GetPosition();
		}
		else
		{
			CurPosition = gridItem.GetEmptyPosition();
		}
	}

	public void SetFocusByGridItem(HonamiStoryGridItemBase gridItem)
	{
		if (gridItem.Data != null && gridItem.Data.GetIncId() == CurItemDataId)
		{
			UUIItem btnItem = gridItem.GetBtnItem();
			if (btnItem != null)
			{
				UiNavigationNewController.Instance.SetNavigationMousePositionForView(btnItem);
			}
		}
	}

	private HonamiStoryGridItemBase FindSuitableGridByItemList(List<HonamiStoryGridItemBase> list)
	{
		HonamiStoryGridItemBase result = list[0];
		foreach (HonamiStoryGridItemBase item in list)
		{
			if (item.GetItemGridItem() != null)
			{
				result = item;
				break;
			}
		}
		return result;
	}

	public void SetFocusByCurPanelIndex()
	{
		int backpackTypeByPanelIndex = GetBackpackTypeByPanelIndex(CurPanelIndex);
		if (JumpMap.TryGetValue(CurPanelIndex, out HonamiStoryGridItemBase value))
		{
			SetFocusByGridItem(value);
			return;
		}
		List<HonamiStoryGridItemBase> gridItemListByBackpackType = InteractController.GetGridItemListByBackpackType(backpackTypeByPanelIndex);
		HonamiStoryGridItemBase honamiStoryGridItemBase = FindSuitableGridByItemList(gridItemListByBackpackType);
		if (honamiStoryGridItemBase != null)
		{
			SetFocusByGridItem(honamiStoryGridItemBase);
		}
	}

	public void PickUp(HonamiStoryGridItemBase targetItem)
	{
		CurSelectItem = targetItem.GetItemGridItem();
		InteractController.OnPickUp(targetItem);
	}

	public void PutDown(HonamiStoryGridItemBase targetItem)
	{
		InteractController.OnPutDown(targetItem);
		CurSelectItem = null;
	}

	private void HideAllTips()
	{
		if (UiManager.Instance.GetViewByName(EUiViewName.HonamiStoryBackpackView) is HonamiStoryBackpackView honamiStoryBackpackView)
		{
			honamiStoryBackpackView.HideAllTips();
		}
		if (UiManager.Instance.GetViewByName(EUiViewName.HonamiStoryPickUpBackpackView) is HonamiStoryPickUpBackpackView honamiStoryPickUpBackpackView)
		{
			honamiStoryPickUpBackpackView.HideAllTips();
		}
	}

	public void Reset()
	{
		Cancel();
	}

	public void SwitchToKeyboardState()
	{
		Cancel();
	}

	public void SwitchToGamepadState(bool isPickUp = false)
	{
		bool lockUseDragState = HonamiStoryModel.Instance.GetBackpackLogicState() == EHonamiStoryBackpackLogicState.Sell;
		UiNavigationNewController.Instance.SetLockUseDragState(lockUseDragState);
		SetDefaultFocus(isPickUp);
	}

	public void CancelOperationByGamepad()
	{
		if (CurSelectItem != null)
		{
			GetGridItemByAnyItem(CurSelectItem.GetRootItem())?.MarkUseCancel();
		}
		Cancel();
	}

	public void SetDefaultFocus(bool isPickUp = false)
	{
		CurPanelIndex = (isPickUp ? 3 : 2);
		SetFocusByCurPanelIndex();
	}

	private bool IsGamepadInCurItem()
	{
		if (CurItem == null)
		{
			return false;
		}
		ULGUIPointerEventData pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0);
		if (pointerEventData != null && HonamiStoryUtil.CheckEventDataInItemViewport(pointerEventData, CurItem.GetRootItem(), needOffset: true))
		{
			return true;
		}
		return false;
	}

	public void Cancel()
	{
		if (CurSelectItem != null)
		{
			HonamiStoryGridItemBase gridItemByAnyItem = GetGridItemByAnyItem(CurSelectItem.GetRootItem());
			if (gridItemByAnyItem != null)
			{
				SetPanelIndexByGridItem(gridItemByAnyItem);
			}
		}
		HideAllTips();
		InteractController.Reset();
		if (IsGamepadInCurItem())
		{
			TriggerCurItemEnterGrid();
		}
		else
		{
			CurItem = null;
			CurItemDataId = -1;
		}
		CurSelectItem = null;
	}

	public void Discard()
	{
		if (CurItem == null)
		{
			return;
		}
		HonamiStoryItemDataBase data = CurItem.GetData();
		if (data == null)
		{
			return;
		}
		EHonamiStoryBackpack eHonamiStoryBackpack = ((CurItem.GetBackpackType() == EHonamiStoryBackpackType.Backpack) ? EHonamiStoryBackpack.Backpack : EHonamiStoryBackpack.Player);
		HonamiStoryBackpackData backPackData = HonamiStoryModel.Instance.GetBackPackData(3);
		if (backPackData != null)
		{
			if (backPackData.GetCapacity() <= 0)
			{
				HonamiStoryController.Instance.RequestDiscardItem(data, eHonamiStoryBackpack);
				HonamiStoryModel.Instance.SetBackpackLogicState(EHonamiStoryBackpackLogicState.Normal);
			}
			else if (HonamiStoryModel.Instance.SetItemIntoBag(data, eHonamiStoryBackpack, EHonamiStoryBackpack.PickUpBox))
			{
				HonamiStoryModel.Instance.SetBackpackLogicState(EHonamiStoryBackpackLogicState.Normal);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CSellSingleOne_003Ed__44))]
	public UniTask SellSingleOne()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSellSingleOne_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSellSingleOne_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void QuickEquipOn()
	{
		if (CurItem == null)
		{
			return;
		}
		HonamiStoryItemDataBase data = CurItem.GetData();
		if (data == null)
		{
			return;
		}
		EHonamiStoryBackpackType backpackType = CurItem.GetBackpackType();
		int position = data.GetPosition();
		switch (backpackType)
		{
		case EHonamiStoryBackpackType.Inventory:
		case EHonamiStoryBackpackType.Backpack:
			if (data.GetItemType() == EHonamiStoryItemType.Plugin)
			{
				if (!HonamiStoryModel.Instance.QuickEquipFromBackpack(data, position))
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_ShowTips_CantQuickEquip");
				}
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_CantEquipNormalItem");
			}
			break;
		case EHonamiStoryBackpackType.PickUpBox:
			HonamiStoryModel.Instance.QuickPickUpFromPickUpBox(data, position);
			break;
		}
	}

	public void QuickEquipOff()
	{
		if (CurItem == null)
		{
			return;
		}
		HonamiStoryItemDataBase data = CurItem.GetData();
		if (data != null)
		{
			EHonamiStoryBackpack toBackpack = ((!IsInGame()) ? EHonamiStoryBackpack.Inventory : EHonamiStoryBackpack.Backpack);
			if (!HonamiStoryModel.Instance.SetItemIntoBag(data, EHonamiStoryBackpack.Player, toBackpack))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_NoEnoughSpace");
			}
		}
	}

	[AsyncStateMachine(typeof(_003CSetLockStatus_003Ed__47))]
	public UniTask SetLockStatus()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSetLockStatus_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetLockStatus_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Collect()
	{
		if (CurItem != null)
		{
			HonamiStoryItemDataBase data = CurItem.GetData();
			if (data != null)
			{
				int position = data.GetPosition();
				HonamiStoryModel.Instance.QuickPickUpFromPickUpBox(data, position);
			}
		}
	}

	public void TriggerCurItemEnterGrid()
	{
		if (CurItem != null)
		{
			GetGridItemByAnyItem(CurItem.GetRootItem())?.TriggerOnEnterGridCb();
		}
	}
}
