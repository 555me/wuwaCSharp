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

public abstract class DockyardViewModelBase : IDockyardBackpackInterface
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTryAddToWareHouse_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DockyardViewModelBase _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardViewModelBase dockyardViewModelBase = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017a;
				}
				DockyardViewModelBase dockyardViewModelBase2 = _003C_003E4__this;
				if (!dockyardViewModelBase.ListPanelModel.HasItemBlockInWareHouse(dockyardViewModelBase.BackpackPanelModel.InSelectedBlockId))
				{
					CustomPromise<bool> customPromise = new CustomPromise<bool>();
					List<FishingItemInfo> leftPanelItemBlockDataList = dockyardViewModelBase.GetLeftPanelItemBlockDataList();
					List<FishingItemInfo> itemBlockDataListExcludeSelected = dockyardViewModelBase.BackpackPanelModel.Panel.GetItemBlockDataListExcludeSelected();
					DockyardItemBlockData data = dockyardViewModelBase.BackpackPanelModel.Panel.InSelectItemBlock.GetData();
					FishingItemInfo item = DockyardPanelUtil.CreateFishingItemInfo(data.Data, data.Rotate, data.LeftTopPosInPanel);
					leftPanelItemBlockDataList.Add(item);
					RequestCabinPut requestData = new RequestCabinPut
					{
						Type = dockyardViewModelBase.RequestCabinType,
						LeftDataList = leftPanelItemBlockDataList,
						RightDataList = itemBlockDataListExcludeSelected,
						Callback = (bool isSuccess) =>
						{
							if (isSuccess)
							{
								dockyardViewModelBase2.BackpackPanelModel.Panel.SetItemBlockToWareHouse();
							}
							else
							{
								dockyardViewModelBase2.BackpackPanelModel.Panel.HandleDragFail();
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryAddToWareHouse_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_017a;
				}
				dockyardViewModelBase.ListPanelModel.ResetSelectedBlock();
				dockyardViewModelBase.ListPanelModel.Panel.RefreshListItemStateByIncId(dockyardViewModelBase.BackpackPanelModel.InSelectedBlockId);
				dockyardViewModelBase.BackpackPanelModel.Panel.DestroySelectItemBlock();
				result = true;
				goto end_IL_000e;
				IL_017a:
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
	private struct _003CTrySetSelectedItemBlockToBackpack_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DockyardViewModelBase _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardViewModelBase dockyardViewModelBase = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					DockyardViewModelBase dockyardViewModelBase2 = _003C_003E4__this;
					CustomPromise<bool> customPromise = new CustomPromise<bool>();
					List<FishingItemInfo> leftPanelItemBlockDataList = dockyardViewModelBase.GetLeftPanelItemBlockDataList();
					List<FishingItemInfo> itemBlockDataList = dockyardViewModelBase.BackpackPanelModel.Panel.GetItemBlockDataList();
					RequestCabinPut requestData = new RequestCabinPut
					{
						Type = dockyardViewModelBase.RequestCabinType,
						LeftDataList = leftPanelItemBlockDataList,
						RightDataList = itemBlockDataList,
						Callback = (bool isSuccess) =>
						{
							if (isSuccess)
							{
								dockyardViewModelBase2.ListPanelModel.DeleteSelectedItemBlockAndRefresh();
								dockyardViewModelBase2.BackpackPanelModel.Panel.HandleFinishConfirm();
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTrySetSelectedItemBlockToBackpack_003Ed__24>(ref val, ref this);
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
	private struct _003CTrySetSelectedItemBlockToWareHouse_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DockyardViewModelBase _003C_003E4__this;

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
			DockyardViewModelBase dockyardViewModelBase = _003C_003E4__this;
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
				if (dockyardViewModelBase.ListPanelModel.CanDragToListPanel(ignoreViewportCheck: true))
				{
					val = dockyardViewModelBase.TryAddToWareHouse().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTrySetSelectedItemBlockToWareHouse_003Ed__22>(ref val, ref this);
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

	private IDockyardViewInterface View;

	public bool IsInTrawlState;

	protected CabinType RequestCabinType
	{
		get
		{
			if (IsInTrawlState)
			{
				return (CabinType)2;
			}
			return (CabinType)0;
		}
	}

	public abstract DockyardBackpackPanelModelBase BackpackPanelModel { get; }

	public abstract DockyardItemListPanelModel ListPanelModel { get; }

	public void RegisterView(IDockyardViewInterface view)
	{
		View = view;
		BackpackPanelModel.RegisterViewModel(this);
		ListPanelModel.RegisterBackpackPanelModel(BackpackPanelModel);
	}

	public void CloseClick()
	{
		if (BackpackPanelModel.IsInSelectState)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Fishing_SelectingQuit");
		}
		else
		{
			View?.CloseMe();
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

	public virtual void AllSellClick()
	{
	}

	public bool IsTrawlInteractive()
	{
		return IsInTrawlState;
	}

	public bool IsConfirmInteractive()
	{
		return true;
	}

	public bool IsConfirmNiagaraActive()
	{
		return true;
	}

	public void SetInSelectState(bool inSelectState)
	{
		if (!inSelectState)
		{
			View?.HideTipsPanel();
			ListPanelModel.Panel?.SetDragTipsActive(isActive: false);
		}
	}

	public void TrawlClick(bool isSelected)
	{
		IsInTrawlState = isSelected;
		View?.SetTrawlState(isSelected);
	}

	public virtual void ItemBlockClick(int id)
	{
		View?.ShowTipsPanel(id);
	}

	public void DeleteClick()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		List<FishingItemInfo> leftPanelItemBlockDataListExcludeSelected = GetLeftPanelItemBlockDataListExcludeSelected();
		List<FishingItemInfo> itemBlockDataListExcludeSelected = BackpackPanelModel.Panel.GetItemBlockDataListExcludeSelected();
		RequestCabinPut requestData = new RequestCabinPut
		{
			Type = RequestCabinType,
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

	public void HandleDragResult()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (!BackpackPanelModel.IsDragFail)
		{
			BackpackPanelModel?.Panel.HandleDragSuccess();
			return;
		}
		if (IsInTrawlState)
		{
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
			ListPanelModel.RefreshDragTips(isInDrag: false, isInBackpack: true);
		}
		BackpackPanelModel.Panel.HandleDragFail();
	}

	public void BackpackTick(float deltaTime)
	{
		BackpackPanelModel.Tick();
		ListPanelModel.RefreshDragTips(BackpackPanelModel.IsInDragState, !BackpackPanelModel.IsDragFail);
	}

	public void NotifyItemBlockToWareHouse(DockyardItemBlockOriginalData data)
	{
		ListPanelModel.SetItemBlockToWareHouse(data);
	}

	public UUIItem? GetQuicklySellPanelParentItem()
	{
		return View.GetQuicklySellPanelParentItem();
	}

	public void NotifyQuicklySellActive(bool isActive)
	{
		View.NotifyQuicklySellActive(isActive);
	}

	[AsyncStateMachine(typeof(_003CTrySetSelectedItemBlockToWareHouse_003Ed__22))]
	public UniTask<bool> TrySetSelectedItemBlockToWareHouse()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTrySetSelectedItemBlockToWareHouse_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTrySetSelectedItemBlockToWareHouse_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void HandleDragBegin()
	{
	}

	[AsyncStateMachine(typeof(_003CTrySetSelectedItemBlockToBackpack_003Ed__24))]
	public UniTask<bool> TrySetSelectedItemBlockToBackpack()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTrySetSelectedItemBlockToBackpack_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTrySetSelectedItemBlockToBackpack_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected List<FishingItemInfo> GetLeftPanelItemBlockDataList()
	{
		List<FishingItemInfo> list = new List<FishingItemInfo>();
		if (IsInTrawlState)
		{
			foreach (DockyardItemBlockOriginalData showItem in ListPanelModel.ShowItemList)
			{
				if (showItem.IncId != ListPanelModel.InSelectedBlockId)
				{
					list.Add(showItem.GetServerData());
				}
			}
		}
		return list;
	}

	private List<FishingItemInfo> GetLeftPanelItemBlockDataListExcludeSelected()
	{
		List<FishingItemInfo> list = new List<FishingItemInfo>();
		if (IsInTrawlState)
		{
			foreach (DockyardItemBlockOriginalData showItem in ListPanelModel.ShowItemList)
			{
				if (showItem.IncId != ListPanelModel.InSelectedBlockId && showItem.IncId != BackpackPanelModel.InSelectedBlockId)
				{
					list.Add(showItem.GetServerData());
				}
			}
		}
		return list;
	}

	[AsyncStateMachine(typeof(_003CTryAddToWareHouse_003Ed__27))]
	private UniTask<bool> TryAddToWareHouse()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CTryAddToWareHouse_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryAddToWareHouse_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public DockyardItemBlockOriginalData GetItemBlockData(int id)
	{
		DockyardItemBlockOriginalData itemBlockData = DockyardModel.Instance.GetItemBlockData(id);
		if (itemBlockData != null)
		{
			return itemBlockData;
		}
		return DockyardModel.Instance.GetDataByTrawl(id);
	}
}
