using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class HonamiStoryBackpackLogicController
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDoTipsWithPluginsInstead_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public HonamiStoryBackpackLogicController _003C_003E4__this;

		public HonamiStoryItemDataBase exchangeItem;

		public int pos;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryBackpackLogicController honamiStoryBackpackLogicController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0128;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b6;
				}
				bool flag;
				if (honamiStoryBackpackLogicController.TipsInsteadItem != null)
				{
					flag = false;
					if (honamiStoryBackpackLogicController.TipsBackpackId != EHonamiStoryBackpack.Player)
					{
						bool flag2 = false;
						if (exchangeItem != null && honamiStoryBackpackLogicController.TipsBackpackId == EHonamiStoryBackpack.Inventory)
						{
							flag2 = HonamiStoryModel.Instance.GetBackPackData(1).GetCapacity() <= honamiStoryBackpackLogicController.TipsInsteadItem.GetPosition();
						}
						if (!flag2)
						{
							val = HonamiStoryController.Instance.RequestSwitchItem(honamiStoryBackpackLogicController.TipsInsteadItem, exchangeItem, honamiStoryBackpackLogicController.TipsInsteadItem.GetPosition(), pos, honamiStoryBackpackLogicController.TipsBackpackId.Value, EHonamiStoryBackpack.Player).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDoTipsWithPluginsInstead_003Ed__29>(ref val, ref this);
								return;
							}
							goto IL_0128;
						}
						flag = true;
						ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_NoSpaceForQuickAll");
						goto IL_01be;
					}
					val = HonamiStoryController.Instance.RequestSwitchInSameBag(honamiStoryBackpackLogicController.TipsInsteadItem, pos, EHonamiStoryBackpack.Player).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDoTipsWithPluginsInstead_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_01b6;
				}
				Log.Instance.Error((ELogModule)284, (ELogAuthor)78, "Enter TipsWithPlugins Error", default(ReadOnlySpan<(string, object)>));
				result = false;
				goto end_IL_000e;
				IL_01be:
				if (flag)
				{
					honamiStoryBackpackLogicController.TipsItem.OnClickedMask();
				}
				result = flag;
				goto end_IL_000e;
				IL_0128:
				flag = val.GetResult();
				goto IL_01be;
				IL_01b6:
				flag = val.GetResult();
				goto IL_01be;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	public HonamiStoryBackpackView? BackpackView;

	private TimerHandle? DoubleClickedHandle;

	private HonamiStoryItemDataBase? CurClickedItemData;

	private HonamiStoryItemGridItem? CurClickedUiItem;

	public List<HonamiStoryBackpackPanelBase> PanelBaseList = new List<HonamiStoryBackpackPanelBase>();

	private EHonamiStoryBackpackLogicState CurState;

	private HonamiStoryBackpackValueCountItem? ValuePanel;

	private readonly HashSet<HonamiStoryItemDataBase> SellItemSet = new HashSet<HonamiStoryItemDataBase>();

	private int CurValueSum;

	private HonamiStoryItemDataBase? TipsInsteadItem;

	private EHonamiStoryBackpack? TipsBackpackId;

	public HonamiStoryItemTipsBase? TipsItem;

	private HonamiStoryInteractController InteractController;

	public void Destroy()
	{
		DestroyTimer();
	}

	public bool OnClickGrid(HonamiStoryItemDataBase itemData, Action cb, HonamiStoryItemGridItem uiItem)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		if (CurClickedItemData != null && itemData != CurClickedItemData)
		{
			CurClickedUiItem?.CancelToggleSelect();
			DestroyTimer();
		}
		CurClickedUiItem = uiItem;
		CurClickedItemData = itemData;
		if (DoubleClickedHandle != null && DoubleClickedHandle.Valid())
		{
			DestroyTimer();
			CurClickedUiItem = null;
			CurClickedItemData = null;
			return true;
		}
		int doubleClickDelay = HonamiStoryConfig.Instance.GetDoubleClickDelay();
		DoubleClickedHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			DoubleClickedHandle = null;
			CurClickedUiItem = null;
			CurClickedItemData = null;
			cb();
		}), (float)doubleClickDelay, (Stat)null, (string)null, true, 1f);
		return false;
	}

	private void DestroyTimer()
	{
		if (DoubleClickedHandle != null)
		{
			if (DoubleClickedHandle.Valid())
			{
				TimerSystem.GameplayTimeInstance.Remove(DoubleClickedHandle);
			}
			DoubleClickedHandle = null;
		}
	}

	public void RegisterPanel(HonamiStoryBackpackPanelBase panel)
	{
		PanelBaseList.Add(panel);
	}

	public void RegisterValuePanel(HonamiStoryBackpackValueCountItem item)
	{
		ValuePanel = item;
	}

	public void RegisterTipsItem(HonamiStoryItemTipsBase tips)
	{
		TipsItem = tips;
	}

	public void RegisterBackpackView(HonamiStoryBackpackView? view)
	{
		BackpackView = view;
	}

	public bool IsBackpackView()
	{
		return BackpackView != null;
	}

	public void SetLogicState(EHonamiStoryBackpackLogicState state, HonamiStoryItemDataBase? insteadItem = null, EHonamiStoryBackpack? tipsBackpackId = null)
	{
		DestroyTimer();
		EHonamiStoryBackpackLogicState curState = CurState;
		CurState = state;
		TipsInsteadItem = insteadItem;
		TipsBackpackId = tipsBackpackId;
		switch (state)
		{
		case EHonamiStoryBackpackLogicState.Normal:
			SellItemSet.Clear();
			InitDataSelectState();
			if (curState == EHonamiStoryBackpackLogicState.Sell)
			{
				BackpackView?.SetSellMode(active: false);
			}
			HandleGamepadLogicToNormal();
			break;
		case EHonamiStoryBackpackLogicState.Sell:
			InitDataSelectState();
			BackpackView?.SetSellMode(active: true);
			SellItemSet.Clear();
			CurValueSum = 0;
			ValuePanel.SetValue(0);
			break;
		}
		foreach (HonamiStoryBackpackPanelBase panelBase in PanelBaseList)
		{
			panelBase.OnBackpackLogicStateChange(state);
		}
	}

	public EHonamiStoryBackpackLogicState GetLogicState()
	{
		return CurState;
	}

	protected void InitDataSelectState()
	{
		EHonamiStoryBackpack backpackId = ((!HonamiStoryUtil.CheckInHonamiStoryDungeon()) ? EHonamiStoryBackpack.Inventory : EHonamiStoryBackpack.Backpack);
		foreach (HonamiStoryItemDataBase itemData in HonamiStoryModel.Instance.GetBackPackData((int)backpackId).GetItemDataList())
		{
			itemData.SetIsSelected(value: false);
		}
	}

	protected void HandleGamepadLogicToNormal()
	{
		HonamiStoryModel.Instance.GetGamepadLogic()?.TriggerCurItemEnterGrid();
	}

	public void OnUnlockSlot(int rolePos)
	{
		foreach (HonamiStoryBackpackPanelBase panelBase in PanelBaseList)
		{
			if (panelBase.GetBackpackType() == 3)
			{
				(panelBase as HonamiStoryEquipBackpackPanel)?.RefreshUnlockSlot();
				break;
			}
		}
	}

	public void RefreshItemLockState(HonamiStoryItemDataBase itemData, EHonamiStoryBackpackType backpackType)
	{
		foreach (HonamiStoryBackpackPanelBase panelBase in PanelBaseList)
		{
			if (panelBase.GetBackpackType() == (int)backpackType)
			{
				panelBase.RefreshSingleItem(itemData);
				break;
			}
		}
	}

	public void RegisterSingleSellItem(HonamiStoryItemDataBase itemData)
	{
		bool flag = !itemData.GetIsSelected();
		itemData.SetIsSelected(flag);
		if (flag)
		{
			SellItemSet.Add(itemData);
			CurValueSum += itemData.GetSellPrice();
		}
		else
		{
			SellItemSet.Remove(itemData);
			CurValueSum -= itemData.GetSellPrice();
		}
		ValuePanel.SetValue(CurValueSum);
	}

	public void DoSell()
	{
		if (SellItemSet.Count == 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_Sell_NoItem_Tip");
			return;
		}
		List<IHonamiStoryItemSellInfo> list = new List<IHonamiStoryItemSellInfo>();
		foreach (HonamiStoryItemDataBase item2 in SellItemSet)
		{
			HonamiStoryItemSellInfo item = new HonamiStoryItemSellInfo
			{
				ItemData = item2,
				BackpackType = EHonamiStoryBackpack.Inventory
			};
			list.Add(item);
		}
		UiManager.Instance.OpenView(EUiViewName.HonamiStorySellConfirmBoxView, new HonamiStorySellConfirmBoxOpenParam
		{
			SellItemList = list,
			SellCallback = () =>
			{
				SellItemSet.Clear();
				CurValueSum = 0;
				ValuePanel.SetValue(0);
				SetLogicState(EHonamiStoryBackpackLogicState.Normal);
				UiNavigationNewController.Instance.SetLockUseDragStateByPanelItem(BackpackView.GetRootItem(), lockState: false);
			}
		});
	}

	public void DoSellToAll(bool isSelected, EHonamiStoryItemType itemType, int qualityId = 0)
	{
		List<HonamiStoryItemDataBase> list = new List<HonamiStoryItemDataBase>();
		if (!isSelected)
		{
			foreach (HonamiStoryItemDataBase item in SellItemSet)
			{
				if (item.GetItemType() == itemType && (qualityId == 0 || qualityId == item.GetQuality()))
				{
					list.Add(item);
					item.SetIsSelected(value: false);
				}
			}
			foreach (HonamiStoryItemDataBase item2 in list)
			{
				SellItemSet.Remove(item2);
				CurValueSum -= item2.GetSellPrice();
			}
		}
		else
		{
			foreach (HonamiStoryItemDataBase itemData in HonamiStoryModel.Instance.GetBackPackData(1).GetItemDataList())
			{
				if (itemData.GetItemType() == itemType && !itemData.IsLock() && (qualityId == 0 || qualityId == itemData.GetQuality()))
				{
					itemData.SetIsSelected(value: true);
					list.Add(itemData);
					SellItemSet.Add(itemData);
				}
			}
			CurValueSum = 0;
			foreach (HonamiStoryItemDataBase item3 in SellItemSet)
			{
				CurValueSum += item3.GetSellPrice();
			}
		}
		ValuePanel.SetValue(CurValueSum);
		foreach (HonamiStoryBackpackPanelBase panelBase in PanelBaseList)
		{
			if (panelBase.GetBackpackType() != 0)
			{
				continue;
			}
			{
				foreach (HonamiStoryItemDataBase item4 in list)
				{
					panelBase.RefreshSingleItem(item4);
				}
				break;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CDoTipsWithPluginsInstead_003Ed__29))]
	public UniTask<bool> DoTipsWithPluginsInstead(int pos, HonamiStoryItemDataBase? exchangeItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CDoTipsWithPluginsInstead_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.pos = pos;
		obj.exchangeItem = exchangeItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDoTipsWithPluginsInstead_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public HonamiStoryItemDataBase GetInsteadItem()
	{
		return TipsInsteadItem;
	}

	public bool GetTipsOpen()
	{
		if (GetLogicState() != EHonamiStoryBackpackLogicState.Tips)
		{
			return GetLogicState() == EHonamiStoryBackpackLogicState.TipsWithPlugins;
		}
		return true;
	}

	public void CloseTips()
	{
		TipsItem.OnClickedMask();
	}

	public void SetInteractController(HonamiStoryInteractController controller)
	{
		InteractController = controller;
	}

	public HonamiStoryInteractController GetInteractController()
	{
		return InteractController;
	}

	public void RefreshNeedQuickAll()
	{
		foreach (HonamiStoryBackpackPanelBase panelBase in PanelBaseList)
		{
			if (panelBase.GetBackpackType() == 3)
			{
				if (HonamiStoryUtil.IsMobileView())
				{
					(panelBase as HonamiStoryMobileEquipPanel)?.RefreshNeedQuickAll();
				}
				else
				{
					(panelBase as HonamiStoryEquipBackpackPanel)?.RefreshNeedQuickAll();
				}
				break;
			}
		}
	}
}
