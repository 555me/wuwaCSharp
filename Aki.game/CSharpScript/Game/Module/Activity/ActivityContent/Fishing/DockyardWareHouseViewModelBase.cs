using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public abstract class DockyardWareHouseViewModelBase : IDockyardBackpackInterface
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBeforeStartAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardWareHouseViewModelBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardWareHouseViewModelBase dockyardWareHouseViewModelBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0073;
				}
				if (dockyardWareHouseViewModelBase.View != null)
				{
					UniTask val2 = dockyardWareHouseViewModelBase.View.CreateQuestPanel(withExitButton: false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBeforeStartAsync_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_0073;
				}
				goto end_IL_000e;
				IL_0073:
				val.GetResult();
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
	private struct _003CTryAddToWareHouse_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DockyardWareHouseViewModelBase _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardWareHouseViewModelBase dockyardWareHouseViewModelBase = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_018b;
				}
				DockyardWareHouseViewModelBase dockyardWareHouseViewModelBase2 = _003C_003E4__this;
				if (!dockyardWareHouseViewModelBase.ListPanelModel.HasItemBlockInWareHouse(dockyardWareHouseViewModelBase.BackpackPanelModel.InSelectedBlockId))
				{
					CustomPromise<bool> customPromise = new CustomPromise<bool>();
					List<FishingItemInfo> leftPanelItemBlockDataList = dockyardWareHouseViewModelBase.GetLeftPanelItemBlockDataList();
					List<FishingItemInfo> itemBlockDataListExcludeSelected = dockyardWareHouseViewModelBase.BackpackPanelModel.Panel.GetItemBlockDataListExcludeSelected();
					DockyardItemBlockData data = dockyardWareHouseViewModelBase.BackpackPanelModel.Panel.InSelectItemBlock.GetData();
					FishingItemInfo item = DockyardPanelUtil.CreateFishingItemInfo(data.Data, data.Rotate, data.LeftTopPosInPanel);
					leftPanelItemBlockDataList.Add(item);
					RequestCabinPut requestData = new RequestCabinPut
					{
						Type = dockyardWareHouseViewModelBase.RequestCabinType,
						RequestId = dockyardWareHouseViewModelBase.RequestId,
						LeftDataList = leftPanelItemBlockDataList,
						RightDataList = itemBlockDataListExcludeSelected,
						Callback = (bool isSuccess) =>
						{
							if (isSuccess)
							{
								dockyardWareHouseViewModelBase2.BackpackPanelModel.Panel.SetItemBlockToWareHouse();
							}
							else
							{
								dockyardWareHouseViewModelBase2.BackpackPanelModel.Panel.HandleDragFail();
							}
							customPromise.SetResult(isSuccess);
						}
					};
					FishingController.Instance.RequestFishingCabinPut(requestData);
					val = customPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryAddToWareHouse_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_018b;
				}
				dockyardWareHouseViewModelBase.ListPanelModel.ResetSelectedBlock();
				dockyardWareHouseViewModelBase.ListPanelModel.Panel.RefreshListItemStateByIncId(dockyardWareHouseViewModelBase.BackpackPanelModel.InSelectedBlockId);
				dockyardWareHouseViewModelBase.BackpackPanelModel.Panel.DestroySelectItemBlock();
				result = true;
				goto end_IL_000e;
				IL_018b:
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
	private struct _003CTrySetSelectedItemBlockToBackpack_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DockyardWareHouseViewModelBase _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardWareHouseViewModelBase dockyardWareHouseViewModelBase = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					DockyardWareHouseViewModelBase dockyardWareHouseViewModelBase2 = _003C_003E4__this;
					CustomPromise<bool> customPromise = new CustomPromise<bool>();
					List<FishingItemInfo> leftPanelItemBlockDataList = dockyardWareHouseViewModelBase.GetLeftPanelItemBlockDataList();
					List<FishingItemInfo> itemBlockDataList = dockyardWareHouseViewModelBase.BackpackPanelModel.Panel.GetItemBlockDataList();
					RequestCabinPut requestData = new RequestCabinPut
					{
						Type = dockyardWareHouseViewModelBase.RequestCabinType,
						RequestId = dockyardWareHouseViewModelBase.RequestId,
						LeftDataList = leftPanelItemBlockDataList,
						RightDataList = itemBlockDataList,
						Callback = (bool isSuccess) =>
						{
							if (isSuccess)
							{
								dockyardWareHouseViewModelBase2.ListPanelModel.DeleteSelectedItemBlockAndRefresh();
								dockyardWareHouseViewModelBase2.BackpackPanelModel.Panel.HandleFinishConfirm();
							}
							customPromise.SetResult(isSuccess);
						}
					};
					FishingController.Instance.RequestFishingCabinPut(requestData);
					val = customPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTrySetSelectedItemBlockToBackpack_003Ed__16>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003CTrySetSelectedItemBlockToWareHouse_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DockyardWareHouseViewModelBase _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardWareHouseViewModelBase dockyardWareHouseViewModelBase = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0074;
				}
				if (dockyardWareHouseViewModelBase.ListPanelModel.CanDragToListPanel(ignoreViewportCheck: true))
				{
					val = dockyardWareHouseViewModelBase.TryAddToWareHouse().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTrySetSelectedItemBlockToWareHouse_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0074;
				}
				result = false;
				goto end_IL_000e;
				IL_0074:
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

	protected DockyardWareHouseView? View;

	public string ViewTitle = "";

	public abstract DockyardBackpackPanelModelBase BackpackPanelModel { get; }

	public abstract DockyardItemListPanelModel ListPanelModel { get; }

	protected abstract CabinType RequestCabinType { get; }

	protected virtual int RequestId => 0;

	public void RegisterView(DockyardWareHouseView view)
	{
		View = view;
		BackpackPanelModel.RegisterViewModel(this);
		ListPanelModel.RegisterBackpackPanelModel(BackpackPanelModel);
		OnInit();
	}

	public void CloseClick()
	{
		if (BackpackPanelModel.IsInSelectState)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_SelectingQuit");
		}
		else
		{
			OnCloseClick();
		}
	}

	public bool CheckCurrencyItemClick(int itemId)
	{
		if (BackpackPanelModel.IsInSelectState)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_SelectingQuit");
			return false;
		}
		return true;
	}

	public void ItemBlockClick(int id)
	{
		View?.ShowTipsPanel(id);
	}

	public void SetInSelectState(bool inSelectState)
	{
		if (!inSelectState)
		{
			View?.HideTipsPanel();
			ListPanelModel.Panel?.SetDragTipsActive(isActive: false);
		}
	}

	public void HandleDragResult()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (!BackpackPanelModel.IsDragFail)
		{
			BackpackPanelModel.Panel.HandleDragSuccess();
			return;
		}
		if (BackpackPanelModel.Panel.IsWareHouseDragToBackpack())
		{
			BackpackPanelModel.Panel.SetItemBlockToWareHouse();
			return;
		}
		if (ListPanelModel.CanDragToListPanel(ignoreViewportCheck: false))
		{
			UniTaskExtensions.Forget<bool>(TryAddToWareHouse());
			return;
		}
		BackpackPanelModel.Panel.HandleDragFail();
		ListPanelModel.RefreshDragTips(isInDrag: false, isInBackpack: true);
	}

	public void DeleteClick()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		List<FishingItemInfo> leftPanelItemBlockDataListExcludeSelected = GetLeftPanelItemBlockDataListExcludeSelected();
		List<FishingItemInfo> itemBlockDataListExcludeSelected = BackpackPanelModel.Panel.GetItemBlockDataListExcludeSelected();
		RequestCabinPut requestData = new RequestCabinPut
		{
			Type = RequestCabinType,
			RequestId = RequestId,
			LeftDataList = leftPanelItemBlockDataListExcludeSelected,
			RightDataList = itemBlockDataListExcludeSelected,
			RemoveIncId = BackpackPanelModel.InSelectedBlockId,
			Callback = (bool isSuccess) =>
			{
				if (isSuccess)
				{
					ListPanelModel.DeleteSelectedItemBlockAndRefresh();
					BackpackPanelModel.Panel.DestroySelectItemBlock();
				}
			}
		};
		FishingController.Instance.RequestFishingCabinPut(requestData);
	}

	public void RotateClick()
	{
		if (!BackpackPanelModel.IsOutOfRange)
		{
			BackpackPanelModel.Panel.RotateClick();
		}
	}

	public void ConfirmClick()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (!BackpackPanelModel.CanConfirm())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_CantPutDown");
		}
		else if (BackpackPanelModel.IsOverlap())
		{
			BackpackPanelModel.Panel.HandleOverlapConfirm();
		}
		else
		{
			UniTaskExtensions.Forget<bool>(TrySetSelectedItemBlockToBackpack());
		}
	}

	public void NotifyItemBlockToWareHouse(DockyardItemBlockOriginalData data)
	{
		ListPanelModel.SetItemBlockToWareHouse(data);
	}

	public void BackpackTick(float deltaTime)
	{
		BackpackPanelModel.Tick();
		ListPanelModel.RefreshDragTips(BackpackPanelModel.IsInDragState, !BackpackPanelModel.IsDragFail);
	}

	public UUIItem GetQuicklySellPanelParentItem()
	{
		return View.GetPanelParentItem();
	}

	public void NotifyQuicklySellActive(bool isActive)
	{
		View.NotifyQuicklySellActive(isActive);
	}

	[AsyncStateMachine(typeof(_003CTrySetSelectedItemBlockToWareHouse_003Ed__15))]
	public UniTask<bool> TrySetSelectedItemBlockToWareHouse()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTrySetSelectedItemBlockToWareHouse_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTrySetSelectedItemBlockToWareHouse_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTrySetSelectedItemBlockToBackpack_003Ed__16))]
	public UniTask<bool> TrySetSelectedItemBlockToBackpack()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTrySetSelectedItemBlockToBackpack_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTrySetSelectedItemBlockToBackpack_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private List<FishingItemInfo> GetLeftPanelItemBlockDataList()
	{
		List<FishingItemInfo> list = new List<FishingItemInfo>();
		foreach (DockyardItemBlockOriginalData showItem in ListPanelModel.ShowItemList)
		{
			if (showItem.IncId != ListPanelModel.InSelectedBlockId)
			{
				list.Add(showItem.GetServerData());
			}
		}
		return list;
	}

	private List<FishingItemInfo> GetLeftPanelItemBlockDataListExcludeSelected()
	{
		List<FishingItemInfo> list = new List<FishingItemInfo>();
		foreach (DockyardItemBlockOriginalData showItem in ListPanelModel.ShowItemList)
		{
			if (showItem.IncId != ListPanelModel.InSelectedBlockId && showItem.IncId != BackpackPanelModel.InSelectedBlockId)
			{
				list.Add(showItem.GetServerData());
			}
		}
		return list;
	}

	[AsyncStateMachine(typeof(_003CTryAddToWareHouse_003Ed__19))]
	private UniTask<bool> TryAddToWareHouse()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTryAddToWareHouse_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryAddToWareHouse_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void HandleDragBegin()
	{
	}

	public bool IsConfirmInteractive()
	{
		return true;
	}

	public bool IsConfirmNiagaraActive()
	{
		return true;
	}

	public bool IsTrawlInteractive()
	{
		return false;
	}

	public void TrawlClick(bool isSelected)
	{
	}

	public void AllSellClick()
	{
	}

	public abstract DockyardItemBlockOriginalData? GetItemBlockData(int id);

	protected virtual void OnInit()
	{
	}

	[AsyncStateMachine(typeof(_003CBeforeStartAsync_003Ed__34))]
	public virtual UniTask BeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CBeforeStartAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBeforeStartAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual void OnCloseClick()
	{
		View?.CloseMe();
	}
}
