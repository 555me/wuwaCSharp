using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.GenericPrompt;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public abstract class DockyardBackpackPanelModelBase : IDockyardGridInterface, IDockyardWareHouseInterface
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTrySetItemBlockBackToWareHouse_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DockyardBackpackPanelModelBase _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardBackpackPanelModelBase dockyardBackpackPanelModelBase = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0087;
				}
				if (dockyardBackpackPanelModelBase.InSelectedBlockId != -1)
				{
					val = (dockyardBackpackPanelModelBase.ViewModel?.TrySetSelectedItemBlockToWareHouse() ?? UniTask.FromResult<bool>(true)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTrySetItemBlockBackToWareHouse_003Ed__52>(ref val, ref this);
						return;
					}
					goto IL_0087;
				}
				result = true;
				goto end_IL_000e;
				IL_0087:
				result = val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTrySetSelectedItemBlockConfirm_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DockyardBackpackPanelModelBase _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardBackpackPanelModelBase dockyardBackpackPanelModelBase = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0099;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010c;
				}
				if (dockyardBackpackPanelModelBase.InSelectedBlockId != -1)
				{
					if (dockyardBackpackPanelModelBase.IsInCanConfirm)
					{
						val = (dockyardBackpackPanelModelBase.ViewModel?.TrySetSelectedItemBlockToBackpack() ?? UniTask.FromResult<bool>(true)).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTrySetSelectedItemBlockConfirm_003Ed__53>(ref val, ref this);
							return;
						}
						goto IL_0099;
					}
					val = (dockyardBackpackPanelModelBase.ViewModel?.TrySetSelectedItemBlockToWareHouse() ?? UniTask.FromResult<bool>(true)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTrySetSelectedItemBlockConfirm_003Ed__53>(ref val, ref this);
						return;
					}
					goto IL_010c;
				}
				result = true;
				goto end_IL_000e;
				IL_0099:
				result = val.GetResult();
				goto end_IL_000e;
				IL_010c:
				result = val.GetResult();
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

	private bool IsInSelectStateInternal;

	public int InSelectedBlockId = -1;

	public bool IsInDragState;

	public bool IsOutOfRange;

	public bool IsSetFail;

	public DockyardBackpackPanel Panel;

	protected IDockyardBackpackInterface? ViewModel;

	protected Dictionary<IPanelPos, int> PreviewBackpackMap = new Dictionary<IPanelPos, int>();

	public EBackpackQuicklySellType TempQuicklySellType;

	public HashSet<int> TempQuicklySellIncIdSet = new HashSet<int>();

	public DockyardBackpackData BackpackData;

	public bool IsDragFail;

	public bool IsMoved;

	public bool IsInSelectState
	{
		get
		{
			return IsInSelectStateInternal;
		}
		set
		{
			IsInSelectStateInternal = value;
			Panel.SetAllSellBtnState(value);
			Panel.SetItemBlockTextureMaskActive(value);
			ViewModel?.SetInSelectState(value);
			if (!value)
			{
				Panel.SetButtonsState(isInSelectState: false);
			}
		}
	}

	public bool IsInHighlight => !IsInCanConfirm;

	public bool IsInCanConfirm
	{
		get
		{
			if (IsSetFail)
			{
				return false;
			}
			if (IsOverlap())
			{
				return false;
			}
			return true;
		}
	}

	public virtual bool IsAllSellOpen { get; set; }

	public virtual bool IsDeleteOpen { get; set; } = true;

	public DockyardBackpackPanelModelBase()
	{
		BackpackData = new DockyardBackpackData(IsQuickSellOpen());
	}

	private void InitPreviewBackpackData()
	{
		foreach (IPanelPos backpackData in BackpackData.GetBackpackDataList())
		{
			PreviewBackpackMap.Add(backpackData, -1);
		}
	}

	public void SetPreviewBackpackData(IPanelPos pos, int id)
	{
		PreviewBackpackMap[pos] = id;
	}

	public int GetPreviewBackpackData(IPanelPos pos)
	{
		return PreviewBackpackMap[pos];
	}

	public void RefreshBackpackQuicklySellData()
	{
		BackpackData.RefreshQuicklySellOpen(IsQuickSellOpen());
	}

	public void InitPanel(DockyardBackpackPanel panel)
	{
		Panel = panel;
		InitPreviewBackpackData();
	}

	public void RegisterViewModel(IDockyardBackpackInterface viewModel)
	{
		ViewModel = viewModel;
	}

	public void SetItemBlockToWareHouse(DockyardItemBlockOriginalData data)
	{
		ViewModel?.NotifyItemBlockToWareHouse(data);
	}

	public void QuicklySellClick()
	{
		if (IsInSelectState)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_SelectingQuit");
			return;
		}
		List<int> quicklySellItemIdList = Panel.GetQuicklySellItemIdList();
		if (!FishingQuestModel.Instance.OnFishingItemSell(quicklySellItemIdList, IsInSelectState, RequestFinishingQuickSell))
		{
			RequestFinishingQuickSell();
		}
	}

	private void RequestFinishingQuickSell()
	{
		FishingController.Instance.RequestFishingQuickSell((bool isSuccess) =>
		{
			if (isSuccess)
			{
				Panel.CloseQuicklySellPanel();
				foreach (int item in TempQuicklySellIncIdSet)
				{
					Panel.DestroyItemBlockById(item);
				}
				TempQuicklySellIncIdSet.Clear();
			}
		});
	}

	public void OnSellClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ViewModel?.NotifyQuicklySellActive(isActive: true);
			Panel.ShowQuicklySellPanel();
		}
		else
		{
			ViewModel?.NotifyQuicklySellActive(isActive: false);
			Panel.HideQuicklySellPanel();
		}
	}

	public void OnTrawlClick(EToggleState state)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		if (IsInSelectState)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_SelectingQuit");
		}
		else
		{
			ViewModel?.TrawlClick((int)state == 1);
		}
	}

	public void OnDeleteClick()
	{
		if (!FunctionModel.Instance.IsOpen(10076))
		{
			GenericPromptController.Instance.ShowPromptByCode("NotOpen");
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DockyardDeleteItem);
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			ViewModel?.DeleteClick();
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public void OnRotateClick()
	{
		ViewModel?.RotateClick();
	}

	public void OnConfirmClick()
	{
		ViewModel?.ConfirmClick();
	}

	public void OnAllSellClick()
	{
		ViewModel?.AllSellClick();
	}

	public void OnBackToWareHouseClick()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(TrySetItemBlockBackToWareHouse());
	}

	public void OnMaskClick()
	{
		ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_SelectingQuit");
	}

	public void BackpackTick(float deltaTime)
	{
		if (IsInSelectState && IsInDragState && InSelectedBlockId != -1)
		{
			ViewModel?.BackpackTick(deltaTime);
		}
	}

	public void Tick()
	{
		RefreshPanel();
	}

	public void RefreshPanel(bool checkRangeChange = true)
	{
		Panel.RefreshAllBackpackGridState(checkRangeChange);
		IDockyardConfirmProvider obj = ((ViewModel is IDockyardConfirmProvider) ? (ViewModel as IDockyardConfirmProvider) : null);
		bool confirmInteractive = obj?.IsConfirmInteractive() ?? (!IsSetFail);
		Panel.SetConfirmInteractive(confirmInteractive);
		bool confirmNiagaraActive = obj?.IsConfirmNiagaraActive() ?? IsInCanConfirm;
		Panel.SetConfirmNiagaraActive(confirmNiagaraActive);
	}

	public bool CanConfirm()
	{
		return Panel.CanConfirm();
	}

	public bool IsOverlap()
	{
		return Panel.IsOverlap();
	}

	public UUIItem? GetQuicklySellPanelParentItem()
	{
		return ViewModel?.GetQuicklySellPanelParentItem();
	}

	public void OnItemBlockClick(int id)
	{
		if (!IsInSelectState)
		{
			Panel.ItemBlockClick(id);
			ViewModel?.ItemBlockClick(id);
		}
	}

	public bool CanDrag(int id)
	{
		return Panel.CanDrag(id);
	}

	public bool DragBegin(int id)
	{
		if (!IsInDragState)
		{
			IsInDragState = true;
			IsMoved = false;
			ViewModel?.HandleDragBegin();
			Panel.SetButtonsState(isInSelectState: false);
			return true;
		}
		return false;
	}

	public bool DragEnd(int id)
	{
		if (IsInDragState)
		{
			IsInDragState = false;
			ViewModel?.HandleDragResult();
			return true;
		}
		return false;
	}

	public void WareHouseItemClick(DockyardItemBlockOriginalData itemData)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(Panel.CreateItemBlockByView(itemData));
	}

	public void WareHouseItemDragBegin(DockyardItemBlockOriginalData itemData)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(Panel.CreateItemBlockByViewAndFollow(itemData));
	}

	public bool IsWareHouseItemCanClick(int id)
	{
		return !IsInSelectState;
	}

	public int GetSelectedId()
	{
		return InSelectedBlockId;
	}

	[AsyncStateMachine(typeof(_003CTrySetItemBlockBackToWareHouse_003Ed__52))]
	public UniTask<bool> TrySetItemBlockBackToWareHouse()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTrySetItemBlockBackToWareHouse_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTrySetItemBlockBackToWareHouse_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTrySetSelectedItemBlockConfirm_003Ed__53))]
	public UniTask<bool> TrySetSelectedItemBlockConfirm()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTrySetSelectedItemBlockConfirm_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTrySetSelectedItemBlockConfirm_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual bool IsQuickSellOpen()
	{
		if (!FishingModel.Instance.IsInDock)
		{
			return DockyardModel.Instance.IsQuicklySellOpen;
		}
		return false;
	}

	public virtual bool GetIsTrawlOpen()
	{
		return false;
	}

	public virtual bool GetIsBackToWareHouseOpen()
	{
		return true;
	}
}
