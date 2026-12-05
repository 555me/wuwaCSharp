using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardBackpackPanel : UiPanelBase
{
	private class EComponentDefine
	{
		public const int Title = 0;

		public const int Layout = 1;

		public const int GridItem = 2;

		public const int DragRoot = 3;

		public const int SellToggle = 4;

		public const int TrawlToggle = 5;

		public const int DeleteBtn = 6;

		public const int RotateBtn = 7;

		public const int ConfirmBtn = 8;

		public const int ItemRoot = 9;

		public const int AllSellBtn = 10;

		public const int BackToWareHouseBtn = 11;

		public const int TrawlRedDot = 12;

		public const int MaskBtn = 13;

		public const int QuickSellNiagara = 14;

		public const int ConfirmNiagara = 15;

		public const int BottomBtnParent = 16;
	}

	private class ButtonSequencePlayer
	{
		private readonly UiSequencePlayer SequencePlayer;

		private readonly UUIItem UiItem;

		public ButtonSequencePlayer(UUIItem uiItem)
		{
			UiItem = uiItem;
			SequencePlayer = new UiSequencePlayer(UiItem);
		}

		public void SetActive(bool active)
		{
			UiItem.SetUIActive(active);
			if (active)
			{
				SequencePlayer.PlaySequencePurely("Show");
			}
		}

		public void Clear()
		{
			SequencePlayer.Clear();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateItemBlock_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DockyardItemBlock> _003C_003Et__builder;

		public DockyardItemBlockData itemData;

		public DockyardBackpackPanel _003C_003E4__this;

		public UUIItem parentItem;

		private DockyardItemBlock _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardBackpackPanel dockyardBackpackPanel = _003C_003E4__this;
			DockyardItemBlock result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Citem_003E5__2 = new DockyardItemBlock(itemData);
					_003Citem_003E5__2.OpenParam = dockyardBackpackPanel.PanelModel;
					dockyardBackpackPanel.ItemBlockMap.Add(itemData.Data.IncId, _003Citem_003E5__2);
					UniTask val = _003Citem_003E5__2.CreateThenShowByResourceIdAsync("UiItem_InteractionSeaGridItem", parentItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateItemBlock_003Ed__32>(ref val2, ref this);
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
				result = _003Citem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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
	private struct _003CCreateItemBlockByView_003Ed__80 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardBackpackPanel _003C_003E4__this;

		public DockyardItemBlockOriginalData itemData;

		private Awaiter<DockyardItemBlock> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardBackpackPanel dockyardBackpackPanel = _003C_003E4__this;
			try
			{
				Awaiter<DockyardItemBlock> val;
				if (num != 0)
				{
					DockyardItemBlockData dockyardItemBlockData = dockyardBackpackPanel.PanelModel.BackpackData.AddItemBlockData(itemData);
					val = dockyardBackpackPanel.CreateItemBlock(dockyardItemBlockData, dockyardBackpackPanel.DragRoot).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DockyardItemBlock>, _003CCreateItemBlockByView_003Ed__80>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DockyardItemBlock result = val.GetResult();
				result.InitAnchorOffset(dockyardBackpackPanel.GridItem.Width, dockyardBackpackPanel.GridItem.Height, -itemData.ValidStartPos.RowIndex, -itemData.ValidStartPos.ColIndex);
				result.PlaySelectSequence("Drop");
				dockyardBackpackPanel.PanelModel.OnItemBlockClick(itemData.IncId);
				dockyardBackpackPanel.SetButtonsState(isInSelectState: true);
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
	private struct _003CCreateItemBlockByViewAndFollow_003Ed__81 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardBackpackPanel _003C_003E4__this;

		public DockyardItemBlockOriginalData itemData;

		private Awaiter<DockyardItemBlock> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardBackpackPanel dockyardBackpackPanel = _003C_003E4__this;
			try
			{
				Awaiter<DockyardItemBlock> val;
				if (num != 0)
				{
					dockyardBackpackPanel.AddItemDragTick();
					DockyardItemBlockData dockyardItemBlockData = dockyardBackpackPanel.PanelModel.BackpackData.AddItemBlockData(itemData);
					val = dockyardBackpackPanel.CreateItemBlock(dockyardItemBlockData, dockyardBackpackPanel.DragRoot).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DockyardItemBlock>, _003CCreateItemBlockByViewAndFollow_003Ed__81>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DockyardItemBlock result = val.GetResult();
				if (dockyardBackpackPanel.ListDragTick != -1)
				{
					ULGUIPointerEventData pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0, createIfNotExist: true);
					result.SetAnchorOffsetByEventDataPointerPosition(pointerEventData.pointerPosition);
					result.OnPointerDown(pointerEventData);
				}
				else
				{
					dockyardBackpackPanel.SetItemBlockToWareHouse();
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
	private struct _003CInitLayout_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardBackpackPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardBackpackPanel dockyardBackpackPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUILayoutBase? layoutBase = dockyardBackpackPanel.GetLayoutBase(1);
					Func<DockyardBackpackGrid> gridProxyCreateFunction = dockyardBackpackPanel.InitItem;
					AActor owner = ((UActorComponent)dockyardBackpackPanel.GridItem).GetOwner();
					dockyardBackpackPanel.Layout = new GenericLayout<DockyardBackpackGrid, IPanelPos>(layoutBase, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					List<IPanelPos> backpackDataList = dockyardBackpackPanel.PanelModel.BackpackData.GetBackpackDataList();
					UniTask val = dockyardBackpackPanel.Layout.RefreshByDataAsync(backpackDataList, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitLayout_003Ed__31>(ref val2, ref this);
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
				if (dockyardBackpackPanel.PanelModel.IsQuickSellOpen())
				{
					List<DockyardBackpackGrid>.Enumerator enumerator = dockyardBackpackPanel.Layout.GetLayoutItemList().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DockyardBackpackGrid current = enumerator.Current;
							if (current.IsQuicklySell())
							{
								dockyardBackpackPanel.QuicklySellGridSet.Add(current);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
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
	private struct _003CInitQuicklySellPanel_003Ed__86 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardBackpackPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardBackpackPanel CS_0024_003C_003E8__locals8 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d5;
				}
				if (CS_0024_003C_003E8__locals8.PanelModel.IsQuickSellOpen())
				{
					UUIItem quicklySellPanelParentItem = CS_0024_003C_003E8__locals8.PanelModel.GetQuicklySellPanelParentItem();
					if (quicklySellPanelParentItem != null)
					{
						CS_0024_003C_003E8__locals8.QuicklySellPanel = new DockyardQuicklySellPanel();
						CS_0024_003C_003E8__locals8.QuicklySellPanel.ConfirmBtnClick = CS_0024_003C_003E8__locals8.PanelModel.QuicklySellClick;
						CS_0024_003C_003E8__locals8.QuicklySellPanel.CloseBtnClick = () =>
						{
							//IL_0010: Unknown result type (might be due to invalid IL or missing references)
							UUIExtendToggle? extendToggle = CS_0024_003C_003E8__locals8.GetExtendToggle(4);
							if (extendToggle != null)
							{
								extendToggle.SetToggleState((EToggleState)0, true, false, false);
							}
						};
						UniTask val2 = CS_0024_003C_003E8__locals8.QuicklySellPanel.CreateByResourceIdAsync("UiItem_TipInfoSell", quicklySellPanelParentItem);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitQuicklySellPanel_003Ed__86>(ref val, ref this);
							return;
						}
						goto IL_00d5;
					}
				}
				goto end_IL_000e;
				IL_00d5:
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
	private struct _003COnBeforeShowAsyncImplement_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardBackpackPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardBackpackPanel dockyardBackpackPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dockyardBackpackPanel.RefreshPanel();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__39>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardBackpackPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardBackpackPanel dockyardBackpackPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dockyardBackpackPanel.InitTickSystem();
					dockyardBackpackPanel.InitOther();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						dockyardBackpackPanel.InitLayout(),
						dockyardBackpackPanel.InitQuicklySellPanel()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__37>(ref val2, ref this);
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
				dockyardBackpackPanel.RefreshTitle();
				dockyardBackpackPanel.RefreshTrawlRedDot();
				dockyardBackpackPanel.RefreshQuicklySellPanel();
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
	private struct _003CRefreshPanel_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DockyardBackpackPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DockyardBackpackPanel dockyardBackpackPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017a;
				}
				if (num != 1)
				{
					Dictionary<int, DockyardItemBlockData> backpackItemMap = dockyardBackpackPanel.PanelModel.BackpackData.GetBackpackItemMap();
					UniTask val2;
					if (dockyardBackpackPanel.ItemBlockMap.Count > 0)
					{
						dockyardBackpackPanel.PanelModel.BackpackData.RefreshBackpackData();
						Dictionary<int, DockyardItemBlock>.KeyCollection.Enumerator enumerator = dockyardBackpackPanel.ItemBlockMap.Keys.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int current = enumerator.Current;
								backpackItemMap.TryGetValue(current, out var value);
								if (value == null)
								{
									dockyardBackpackPanel.DestroyItemBlockById(current);
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						List<UniTask> list = new List<UniTask>();
						Dictionary<int, DockyardItemBlockData>.Enumerator enumerator2 = backpackItemMap.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								var (key, itemData) = enumerator2.Current;
								dockyardBackpackPanel.ItemBlockMap.TryGetValue(key, out DockyardItemBlock value2);
								if (value2 == null)
								{
									list.Add(UniTask<DockyardItemBlock>.op_Implicit(dockyardBackpackPanel.CreateItemBlock(itemData, dockyardBackpackPanel.AttachItem)));
								}
								else
								{
									value2.RefreshItemBlockData(itemData);
								}
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
						}
						val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPanel_003Ed__38>(ref val, ref this);
							return;
						}
						goto IL_017a;
					}
					List<UniTask> list2 = new List<UniTask>();
					Dictionary<int, DockyardItemBlockData>.ValueCollection.Enumerator enumerator3 = backpackItemMap.Values.GetEnumerator();
					try
					{
						while (enumerator3.MoveNext())
						{
							DockyardItemBlockData current2 = enumerator3.Current;
							list2.Add(UniTask<DockyardItemBlock>.op_Implicit(dockyardBackpackPanel.CreateItemBlock(current2, dockyardBackpackPanel.AttachItem)));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshPanel_003Ed__38>(ref val, ref this);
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
				dockyardBackpackPanel.InitItemBlockState();
				goto end_IL_000e;
				IL_017a:
				val.GetResult();
				dockyardBackpackPanel.InitItemBlockState();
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

	public DockyardItemBlock? InSelectItemBlock;

	private readonly Dictionary<int, List<DockyardBackpackGrid>> OverlapMap = new Dictionary<int, List<DockyardBackpackGrid>>();

	private readonly HashSet<DockyardBackpackGrid> SelectItemBlockGridSet = new HashSet<DockyardBackpackGrid>();

	private readonly HashSet<int> UnValidGridOverlapSet = new HashSet<int>();

	protected GenericLayout<DockyardBackpackGrid, IPanelPos> Layout;

	protected Dictionary<int, DockyardItemBlock> ItemBlockMap = new Dictionary<int, DockyardItemBlock>();

	private int TickId = -1;

	public readonly DockyardBackpackPanelModelBase PanelModel;

	private UUIButtonComponent ConfirmBtn;

	private bool ConfirmInteractive;

	private UUIItem AttachItem;

	public UUIItem DragRoot;

	private UUIItem GridItem;

	private int ListDragTick = -1;

	private IPanelPosRange LastLeftTopPos = new PanelPosRange
	{
		RowStartIndex = -1,
		RowEndIndex = -1,
		ColStartIndex = -1,
		ColEndIndex = -1
	};

	private readonly IPanelPosRange AppropriatePos = new PanelPosRange
	{
		RowStartIndex = -1,
		RowEndIndex = -1,
		ColStartIndex = -1,
		ColEndIndex = -1
	};

	private ButtonSequencePlayer Sell;

	private ButtonSequencePlayer Trawl;

	private ButtonSequencePlayer Delete;

	private ButtonSequencePlayer Rotate;

	private ButtonSequencePlayer Confirm;

	private ButtonSequencePlayer AllSell;

	private ButtonSequencePlayer BackToWareHouse;

	protected DockyardQuicklySellPanel? QuicklySellPanel;

	private readonly HashSet<DockyardBackpackGrid> QuicklySellGridSet = new HashSet<DockyardBackpackGrid>();

	public DockyardBackpackPanel(DockyardBackpackPanelModelBase panelModel)
	{
		PanelModel = panelModel;
		PanelModel.InitPanel(this);
	}

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUILayoutBase));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 8;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action<EToggleState>(PanelModel.OnSellClick));
		num++;
		span2[num] = (5, new Action<EToggleState>(PanelModel.OnTrawlClick));
		num++;
		span2[num] = (6, new Action(PanelModel.OnDeleteClick));
		num++;
		span2[num] = (7, new Action(PanelModel.OnRotateClick));
		num++;
		span2[num] = (8, new Action(PanelModel.OnConfirmClick));
		num++;
		span2[num] = (10, new Action(PanelModel.OnAllSellClick));
		num++;
		span2[num] = (11, new Action(PanelModel.OnBackToWareHouseClick));
		num++;
		span2[num] = (13, new Action(PanelModel.OnMaskClick));
		BtnBindInfo = list2;
	}

	private void InitTickSystem()
	{
		TickId = TickSystem.Instance.Add((Action<float>)PanelModel.BackpackTick, "DockyardBackpackPanel", (ETickingGroup)0, true, 0, true)?.Id ?? (-1);
		if (TickId != -1)
		{
			TickSystem.Instance.Pause(TickId);
		}
	}

	private void InitOther()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		Sell = new ButtonSequencePlayer(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetExtendToggle(4)).RootUIComp));
		Trawl = new ButtonSequencePlayer(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetExtendToggle(5)).RootUIComp));
		Delete = new ButtonSequencePlayer(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(6)).RootUIComp));
		Rotate = new ButtonSequencePlayer(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(7)).RootUIComp));
		Confirm = new ButtonSequencePlayer(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(8)).RootUIComp));
		AllSell = new ButtonSequencePlayer(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(10)).RootUIComp));
		BackToWareHouse = new ButtonSequencePlayer(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(11)).RootUIComp));
		GridItem = GetItem(2);
		AttachItem = GetItem(9);
		DragRoot = GetItem(3);
		ConfirmBtn = GetButton(8);
		((UUISelectableComponent)ConfirmBtn).SetCanClickWhenDisable(true);
		ConfirmInteractive = ((UUISelectableComponent)ConfirmBtn).IsSelfInteractive;
		SetQuickSellToggleState();
		SetTrawlToggleState();
		SetConfirmNiagaraActive(active: false);
		SetQuicklySellRedDotState(isActive: false);
	}

	private void SetQuickSellToggleState()
	{
		Sell.SetActive(PanelModel.IsQuickSellOpen());
		EventSystem.Instance.Emit(EEventName.OnFishingBackpackQuickSellToggleStateChange, PanelModel.IsQuickSellOpen());
	}

	private void SetTrawlToggleState()
	{
		Trawl.SetActive(PanelModel.GetIsTrawlOpen());
	}

	[AsyncStateMachine(typeof(_003CInitLayout_003Ed__31))]
	private UniTask InitLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitLayout_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitLayout_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateItemBlock_003Ed__32))]
	private UniTask<DockyardItemBlock> CreateItemBlock(DockyardItemBlockData itemData, UUIItem parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateItemBlock_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DockyardItemBlock>.Create();
		obj._003C_003E4__this = this;
		obj.itemData = itemData;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateItemBlock_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitItemBlockState()
	{
		foreach (DockyardBackpackGrid layoutItem in Layout.GetLayoutItemList())
		{
			layoutItem.ResetPreviewBgForce();
		}
		foreach (DockyardItemBlock value in ItemBlockMap.Values)
		{
			value.InitAnchorOffset(GridItem.Width, GridItem.Height, value.GetData().LeftTopPosInPanel.RowIndex, value.GetData().LeftTopPosInPanel.ColIndex);
			RefreshBackpackGridState(value);
		}
	}

	private void RefreshTitle()
	{
		int backpackUseSize = DockyardModel.Instance.BackpackUseSize;
		int backpackSize = DockyardModel.Instance.BackpackSize;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "Fishing_CabinCapacity", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { backpackUseSize, backpackSize }));
	}

	private void RefreshTrawlRedDot()
	{
		bool uIActive = DockyardModel.Instance.GetTrawlDataList().Count > 0;
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void SetQuicklySellRedDotState(bool isActive)
	{
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(isActive);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__37))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshPanel_003Ed__38))]
	private UniTask RefreshPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshPanel_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshPanel_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__39))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		if (TickId != -1)
		{
			TickSystem.Instance.Resume(TickId);
		}
		EventSystem.Instance.Add(EEventName.FishingRefreshBackpackData, (Action)RefreshBackpackData);
	}

	protected override void OnAfterHide()
	{
		if (TickId != -1)
		{
			TickSystem.Instance.Pause(TickId);
		}
		EventSystem.Instance.Remove(EEventName.FishingRefreshBackpackData, (Action)RefreshBackpackData);
	}

	private void RefreshBackpackData()
	{
		RefreshTitle();
		RefreshTrawlRedDot();
	}

	protected override void OnBeforeDestroy()
	{
		if (TickId != -1)
		{
			TickSystem.Instance.Remove(TickId);
			TickId = -1;
		}
		Sell.Clear();
		Trawl.Clear();
		Delete.Clear();
		Rotate.Clear();
		Confirm.Clear();
		AllSell.Clear();
		BackToWareHouse.Clear();
	}

	private DockyardBackpackGrid InitItem()
	{
		return new DockyardBackpackGrid(PanelModel);
	}

	private void ChangeBackpackGridShowType(DockyardItemBlock itemBlock, IPanelPosRange rangePos)
	{
		OverlapMap.Clear();
		SelectItemBlockGridSet.Clear();
		UnValidGridOverlapSet.Clear();
		int num = Math.Max(rangePos.RowStartIndex, 0);
		int num2 = Math.Min(rangePos.RowEndIndex, 6);
		int num3 = Math.Max(rangePos.ColStartIndex, 0);
		int num4 = Math.Min(rangePos.ColEndIndex, 7);
		int uniqueId = itemBlock.GetUniqueId();
		bool flag = itemBlock.IsPartOutOfRange(rangePos, 7, 8);
		bool flag2 = false;
		for (int i = num; i <= num2; i++)
		{
			for (int j = num3; j <= num4; j++)
			{
				DockyardBackpackGrid itemGridInLayout = GetItemGridInLayout(i, j);
				if (itemGridInLayout == null)
				{
					continue;
				}
				int itemBlockId = itemGridInLayout.GetItemBlockId();
				if (!itemBlock.IsValidGridPos(i, j))
				{
					if (itemBlockId != -1)
					{
						UnValidGridOverlapSet.Add(itemBlockId);
					}
					continue;
				}
				flag2 = flag2 || itemGridInLayout.InDisable();
				SelectItemBlockGridSet.Add(itemGridInLayout);
				if ((itemBlockId != uniqueId && itemBlockId != -1) | flag)
				{
					if (!OverlapMap.TryGetValue(itemBlockId, out List<DockyardBackpackGrid> value))
					{
						value = new List<DockyardBackpackGrid>();
						OverlapMap.Add(itemBlockId, value);
					}
					value.Add(itemGridInLayout);
				}
			}
		}
		PanelModel.IsSetFail = (flag || OverlapMap.Count > 1) | flag2;
		PanelModel.IsDragFail = PanelModel.IsOutOfRange;
		if (PanelModel.IsInSelectState)
		{
			RefreshOverlapGridShowType(uniqueId);
		}
		else
		{
			RefreshOverlapGridFinishType(uniqueId);
		}
	}

	private void ResetBackpackGridShowType(IPanelPosRange rangePos, int itemBlockId)
	{
		int num = ((rangePos.RowStartIndex >= 0) ? rangePos.RowStartIndex : 0);
		int num2 = ((rangePos.RowEndIndex < 7) ? rangePos.RowEndIndex : 6);
		int num3 = ((rangePos.ColStartIndex >= 0) ? rangePos.ColStartIndex : 0);
		int num4 = ((rangePos.ColEndIndex < 8) ? rangePos.ColEndIndex : 7);
		for (int i = num; i <= num2; i++)
		{
			for (int j = num3; j <= num4; j++)
			{
				GetItemGridInLayout(i, j)?.ResetPreviewBg(itemBlockId);
			}
		}
	}

	private DockyardItemBlock? GetItemBlockById(int id)
	{
		DockyardItemBlock valueOrDefault = ItemBlockMap.GetValueOrDefault(id);
		if (valueOrDefault == null)
		{
			Log.Instance.Error((ELogModule)253, (ELogAuthor)10, "选择的道具不存在", new ReadOnlySpan<(string, object)>(("ItemBlockId", (object)id)));
			return null;
		}
		return valueOrDefault;
	}

	private DockyardBackpackGrid? GetItemGridInLayout(int rowIndex, int colIndex)
	{
		IPanelPos backpackPosByPos = PanelModel.BackpackData.GetBackpackPosByPos(rowIndex, colIndex);
		if (backpackPosByPos == null)
		{
			return null;
		}
		return Layout.GetLayoutItemByKey(backpackPosByPos);
	}

	private void RefreshBackpackGridState(DockyardItemBlock itemBlock)
	{
		IPanelPosRange leftTopPosRangeByPanel = itemBlock.GetLeftTopPosRangeByPanel(DragRoot);
		ChangeBackpackGridShowType(itemBlock, leftTopPosRangeByPanel);
	}

	private void RefreshOverlapGridShowType(int itemBlockId)
	{
		EFishingGridShowType showType = EFishingGridShowType.Preview;
		if (PanelModel.IsSetFail)
		{
			showType = EFishingGridShowType.MultiOccupancy;
		}
		else if (OverlapMap.Count == 1)
		{
			showType = EFishingGridShowType.SingleOccupancy;
		}
		foreach (DockyardBackpackGrid item in SelectItemBlockGridSet)
		{
			item.RefreshPreview(itemBlockId, showType);
		}
	}

	private void RefreshOverlapGridFinishType(int itemBlockId)
	{
		foreach (DockyardBackpackGrid item in SelectItemBlockGridSet)
		{
			item.RefreshPreview(itemBlockId, EFishingGridShowType.Finish);
		}
	}

	private void PlaySelectItemBlockGridSequence(string sequenceName)
	{
		foreach (DockyardBackpackGrid item in SelectItemBlockGridSet)
		{
			item.PlaySequence(sequenceName);
		}
	}

	private void TryHandleRotateFail()
	{
		if (PanelModel.IsDragFail)
		{
			InSelectItemBlock?.ResetToAppropriatePos(7, 8, DragRoot);
			PanelModel.RefreshPanel();
		}
	}

	private void SetDeleteBtnState(bool isInSelectState)
	{
		Delete.SetActive(PanelModel.IsDeleteOpen & isInSelectState);
	}

	public void SetButtonsState(bool isInSelectState)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		SetDeleteBtnState(isInSelectState);
		Rotate.SetActive(isInSelectState);
		Confirm.SetActive(isInSelectState);
		BackToWareHouse.SetActive(isInSelectState && PanelModel.GetIsBackToWareHouseOpen());
		((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(isInSelectState);
		GetItem(16).SetUIActive(isInSelectState);
		EventSystem.Instance.Emit(EEventName.FishingBackpackBtnStateChange, isInSelectState);
	}

	public void SetAllSellBtnState(bool isInSelectState)
	{
		AllSell.SetActive(PanelModel.IsAllSellOpen && !isInSelectState);
	}

	public void SetItemBlockTextureMaskActive(bool isActive)
	{
		foreach (DockyardItemBlock value in ItemBlockMap.Values)
		{
			if (value.GetData().Data.IncId != PanelModel.InSelectedBlockId)
			{
				value.SetTextureMaskActive(isActive);
			}
		}
		foreach (DockyardBackpackGrid layoutItem in Layout.GetLayoutItemList())
		{
			if (layoutItem.GetItemBlockId() != -1)
			{
				layoutItem.SetSpriteMaskActive(isActive);
			}
		}
	}

	public void RefreshAllBackpackGridState(bool checkRangeChange = true)
	{
		IPanelPosRange leftTopPosRangeByPanel = InSelectItemBlock.GetLeftTopPosRangeByPanel(DragRoot);
		bool flag = InSelectItemBlock.IsRangeChange(LastLeftTopPos, leftTopPosRangeByPanel);
		if (!flag & checkRangeChange)
		{
			DockyardPanelUtil.DeepCopyItemRangePos(LastLeftTopPos, leftTopPosRangeByPanel);
			return;
		}
		bool flag2 = InSelectItemBlock.IsOutOfRange(leftTopPosRangeByPanel, 7, 8);
		if (PanelModel.IsOutOfRange & flag2)
		{
			DockyardPanelUtil.DeepCopyItemRangePos(LastLeftTopPos, leftTopPosRangeByPanel);
			return;
		}
		PanelModel.IsMoved = flag && PanelModel.IsInDragState;
		PanelModel.IsOutOfRange = flag2;
		ResetBackpackGridShowType(LastLeftTopPos, PanelModel.InSelectedBlockId);
		ChangeBackpackGridShowType(InSelectItemBlock, leftTopPosRangeByPanel);
		DockyardPanelUtil.DeepCopyItemRangePos(LastLeftTopPos, leftTopPosRangeByPanel);
	}

	public void HandleDragFail()
	{
		InSelectItemBlock.AdsorbToAppropriatePosByAttachItem(AppropriatePos.RowStartIndex, AppropriatePos.ColStartIndex, DragRoot);
		PanelModel.RefreshPanel();
		PlaySelectItemBlockGridSequence("Success");
		if (!PanelModel.IsInHighlight)
		{
			HandleFinishConfirm();
		}
		else
		{
			SetButtonsState(isInSelectState: true);
		}
	}

	public void HandleDragSuccess()
	{
		DockyardPanelUtil.DeepCopyItemRangePos(AppropriatePos, LastLeftTopPos);
		InSelectItemBlock.AdsorbToAppropriatePosByAttachItem(AppropriatePos.RowStartIndex, AppropriatePos.ColStartIndex, DragRoot);
		string sequenceName = (PanelModel.IsSetFail ? "Fail" : "Success");
		PlaySelectItemBlockGridSequence(sequenceName);
		if (!PanelModel.IsInHighlight && PanelModel.IsMoved)
		{
			PanelModel.OnConfirmClick();
		}
		else
		{
			SetButtonsState(isInSelectState: true);
		}
	}

	public void SetItemBlockToWareHouse()
	{
		PanelModel.SetItemBlockToWareHouse(InSelectItemBlock.GetData().Data);
		DestroySelectItemBlock();
		TryRefreshQuicklySellPanel();
	}

	public bool CanDrag(int id)
	{
		if (PanelModel.InSelectedBlockId == -1)
		{
			return true;
		}
		return PanelModel.InSelectedBlockId == id;
	}

	public void ItemBlockClick(int id)
	{
		PanelModel.InSelectedBlockId = id;
		PanelModel.IsInSelectState = true;
		InSelectItemBlock = GetItemBlockById(id);
		LastLeftTopPos = InSelectItemBlock.GetLeftTopPosRangeByPanel(DragRoot);
		DockyardPanelUtil.DeepCopyItemRangePos(AppropriatePos, LastLeftTopPos);
		InSelectItemBlock.SetItemBlockSelectState(value: true);
		InSelectItemBlock.SetUiParent(DragRoot);
		PanelModel.RefreshPanel(checkRangeChange: false);
	}

	public void RotateClick()
	{
		InSelectItemBlock.RotateBlock();
		PanelModel.RefreshPanel(checkRangeChange: false);
		TryHandleRotateFail();
		string sequenceName = (PanelModel.IsSetFail ? "Fail" : "Success");
		PlaySelectItemBlockGridSequence(sequenceName);
	}

	public bool CanConfirm()
	{
		return ((UUISelectableComponent)ConfirmBtn).IsSelfInteractive;
	}

	public bool IsOverlap()
	{
		return OverlapMap.Count == 1;
	}

	public void HandleOverlapConfirm()
	{
		PanelModel.IsInSelectState = false;
		InSelectItemBlock.SetItemBlockSelectState(value: false);
		InSelectItemBlock.SetUiParent(AttachItem);
		InSelectItemBlock.PlaySelectSequence("PutIn");
		PlaySelectItemBlockGridSequence("PutIn");
		RefreshBackpackGridState(InSelectItemBlock);
		int key = 0;
		using (Dictionary<int, List<DockyardBackpackGrid>>.KeyCollection.Enumerator enumerator = OverlapMap.Keys.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				key = enumerator.Current;
			}
		}
		foreach (DockyardBackpackGrid item in OverlapMap[key])
		{
			item.SetItemBlockId(PanelModel.InSelectedBlockId);
		}
		int id = 0;
		using (Dictionary<int, List<DockyardBackpackGrid>>.KeyCollection.Enumerator enumerator = OverlapMap.Keys.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				id = enumerator.Current;
			}
		}
		PanelModel.OnItemBlockClick(id);
		InSelectItemBlock.PlaySelectSequence("Grab");
		SetButtonsState(isInSelectState: true);
		TryRefreshQuicklySellPanel();
	}

	public void HandleFinishConfirm()
	{
		PanelModel.IsInSelectState = false;
		InSelectItemBlock.SetItemBlockSelectState(value: false);
		InSelectItemBlock.SetUiParent(AttachItem);
		InSelectItemBlock.PlaySelectSequence("PutIn");
		PlaySelectItemBlockGridSequence("PutIn");
		RefreshBackpackGridState(InSelectItemBlock);
		PanelModel.InSelectedBlockId = -1;
		InSelectItemBlock = null;
		TryRefreshQuicklySellPanel();
	}

	public List<FishingItemInfo> GetItemBlockDataList()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		List<FishingItemInfo> list = new List<FishingItemInfo>();
		foreach (DockyardItemBlock value in ItemBlockMap.Values)
		{
			DockyardItemBlockData data = value.GetData();
			FishingItemInfo item = DockyardPanelUtil.CreateFishingItemInfo(data.Data, data.Rotate, data.LeftTopPosInPanel);
			list.Add(item);
		}
		return list;
	}

	public DockyardItemBlockOriginalData? GetOriginalItemBlockDataByIncId(int incId)
	{
		foreach (DockyardItemBlock value in ItemBlockMap.Values)
		{
			DockyardItemBlockData data = value.GetData();
			if (data.Data.IncId == incId)
			{
				return data.Data;
			}
		}
		return null;
	}

	public List<FishingItemInfo> GetItemBlockDataListExcludeSelected()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		List<FishingItemInfo> list = new List<FishingItemInfo>();
		foreach (DockyardItemBlock value in ItemBlockMap.Values)
		{
			if (value.GetData().Data.IncId != PanelModel.InSelectedBlockId)
			{
				DockyardItemBlockData data = value.GetData();
				FishingItemInfo item = DockyardPanelUtil.CreateFishingItemInfo(data.Data, data.Rotate, data.LeftTopPosInPanel);
				list.Add(item);
			}
		}
		return list;
	}

	public List<int> GetQuicklySellItemIdList()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in PanelModel.TempQuicklySellIncIdSet)
		{
			DockyardItemBlock valueOrDefault = ItemBlockMap.GetValueOrDefault(item);
			if (valueOrDefault != null)
			{
				hashSet.Add(valueOrDefault.GetItemId());
			}
		}
		return new List<int>(hashSet);
	}

	public void SetConfirmInteractive(bool isInteractive)
	{
		if (ConfirmInteractive != isInteractive)
		{
			ConfirmInteractive = isInteractive;
			((UUISelectableComponent)ConfirmBtn).SetSelfInteractive(isInteractive);
		}
	}

	public void SetConfirmNiagaraActive(bool active)
	{
		GetItem(15).SetUIActive(active);
	}

	private void ItemBlockMove(float delta)
	{
		bool flag = LguiEventSystemManager.Instance.IsPressComponentIsValid(0);
		bool flag2 = LguiEventSystemManager.Instance.IsNowTriggerPressed(0);
		if (!flag && !flag2)
		{
			InSelectItemBlock?.OnDragEnd(null);
			RemoveItemDragTick();
		}
		else
		{
			ULGUIPointerEventData pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0, createIfNotExist: true);
			InSelectItemBlock?.OnDrag(pointerEventData);
		}
	}

	private void AddItemDragTick()
	{
		RemoveItemDragTick();
		ListDragTick = TickSystem.Instance.Add((Action<float>)ItemBlockMove, "CheckItemBlockMove", (ETickingGroup)0, true, 0, true)?.Id ?? (-1);
	}

	private void RemoveItemDragTick()
	{
		if (ListDragTick != -1)
		{
			TickSystem.Instance.Remove(ListDragTick);
			ListDragTick = -1;
		}
	}

	public void DestroyItemBlockById(int id)
	{
		DockyardItemBlock dockyardItemBlock = ItemBlockMap[id];
		ResetBackpackGridShowType(dockyardItemBlock.GetData().PanelRange, id);
		ItemBlockMap.Remove(id);
		PanelModel.BackpackData.DeleteItemBlockData(id);
		dockyardItemBlock.Destroy();
	}

	public void DestroySelectItemBlock()
	{
		ResetBackpackGridShowType(LastLeftTopPos, PanelModel.InSelectedBlockId);
		PanelModel.IsInSelectState = false;
		ItemBlockMap.Remove(PanelModel.InSelectedBlockId);
		PanelModel.BackpackData.DeleteItemBlockData(PanelModel.InSelectedBlockId);
		InSelectItemBlock?.Destroy();
		PanelModel.InSelectedBlockId = -1;
		InSelectItemBlock = null;
	}

	[AsyncStateMachine(typeof(_003CCreateItemBlockByView_003Ed__80))]
	public UniTask CreateItemBlockByView(DockyardItemBlockOriginalData itemData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateItemBlockByView_003Ed__80 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemData = itemData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateItemBlockByView_003Ed__80>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateItemBlockByViewAndFollow_003Ed__81))]
	public UniTask CreateItemBlockByViewAndFollow(DockyardItemBlockOriginalData itemData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateItemBlockByViewAndFollow_003Ed__81 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemData = itemData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateItemBlockByViewAndFollow_003Ed__81>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool IsWareHouseDragToBackpack()
	{
		return ListDragTick != -1;
	}

	public void ReplaceSelectItemBlock(DockyardItemBlockOriginalData itemData)
	{
		PanelModel.IsInSelectState = false;
		PanelModel.BackpackData.DeleteItemBlockData(PanelModel.InSelectedBlockId);
		ItemBlockMap.Remove(PanelModel.InSelectedBlockId);
		PanelModel.BackpackData.AddItemBlockData(itemData);
		ItemBlockMap.Add(itemData.IncId, InSelectItemBlock);
		InSelectItemBlock?.GetData().RefreshData(itemData);
		PanelModel?.OnItemBlockClick(itemData.IncId);
	}

	[AsyncStateMachine(typeof(_003CInitQuicklySellPanel_003Ed__86))]
	private UniTask InitQuicklySellPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitQuicklySellPanel_003Ed__86 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitQuicklySellPanel_003Ed__86>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ShowQuicklySellPanel()
	{
		HashSet<int> failIncIdSet = RefreshQuicklySellPanel();
		RefreshQuicklySellGridState(failIncIdSet);
		QuicklySellPanel?.SetPanelVisible(bVisible: true);
	}

	public void HideQuicklySellPanel()
	{
		ResetQuicklySellGridState();
		QuicklySellPanel?.SetPanelVisible(bVisible: false);
	}

	public void CloseQuicklySellPanel()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		PanelModel.RefreshBackpackQuicklySellData();
		ResetQuicklySellGridState();
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, true, false, false);
		}
		SetQuickSellToggleState();
		SetQuicklySellRedDotState(isActive: false);
	}

	private HashSet<int> RefreshQuicklySellPanel()
	{
		if (QuicklySellPanel == null)
		{
			return new HashSet<int>();
		}
		PanelModel.TempQuicklySellType = EBackpackQuicklySellType.Full;
		PanelModel.TempQuicklySellIncIdSet.Clear();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (DockyardBackpackGrid layoutItem in Layout.GetLayoutItemList())
		{
			int itemBlockId = layoutItem.GetItemBlockId();
			if (!layoutItem.IsQuicklySell())
			{
				continue;
			}
			if (itemBlockId == -1)
			{
				PanelModel.TempQuicklySellType = EBackpackQuicklySellType.RangeError;
				continue;
			}
			PanelModel.TempQuicklySellIncIdSet.Add(itemBlockId);
			if (PanelModel.TempQuicklySellType == EBackpackQuicklySellType.Full && !ItemBlockMap[itemBlockId].GetData().Data.IsCanSell)
			{
				PanelModel.TempQuicklySellType = EBackpackQuicklySellType.ItemError;
				hashSet.Add(itemBlockId);
			}
		}
		if (!PanelModel.IsInSelectState)
		{
			int allSellPrice = GetAllSellPrice(hashSet);
			QuicklySellPanel?.RefreshPanel(allSellPrice, PanelModel.TempQuicklySellType);
			Log.Instance.Info((ELogModule)253, (ELogAuthor)10, "快速出售总价格", new ReadOnlySpan<(string, object)>(("allSellPrice", (object)allSellPrice)));
		}
		SetQuicklySellRedDotState(PanelModel.TempQuicklySellType == EBackpackQuicklySellType.Full);
		return hashSet;
	}

	private int GetAllSellPrice(HashSet<int> failIncIdSet)
	{
		int num = 0;
		foreach (int item in PanelModel.TempQuicklySellIncIdSet)
		{
			if (!failIncIdSet.Contains(item))
			{
				int price = ItemBlockMap[item].GetData().Data.Price;
				num += price;
			}
		}
		float quicklySellRatio = DockyardModel.Instance.GetQuicklySellRatio();
		return num + (int)Math.Floor((double)((float)num * quicklySellRatio) / 100.0);
	}

	private void RefreshQuicklySellGridState(HashSet<int> failIncIdSet)
	{
		foreach (DockyardBackpackGrid item in QuicklySellGridSet)
		{
			int itemBlockId = item.GetItemBlockId();
			if (failIncIdSet.Contains(itemBlockId) || itemBlockId == -1)
			{
				item.RefreshQuicklySell(EFishingQuicklySellType.QuicklySellFailure);
			}
			else
			{
				item.RefreshQuicklySell(EFishingQuicklySellType.QuicklySellSuccess);
			}
		}
	}

	private void ResetQuicklySellGridState()
	{
		foreach (DockyardBackpackGrid item in QuicklySellGridSet)
		{
			item.ResetQuicklySell();
		}
	}

	private void TryRefreshQuicklySellPanel()
	{
		if (PanelModel.IsQuickSellOpen())
		{
			HashSet<int> failIncIdSet = RefreshQuicklySellPanel();
			DockyardQuicklySellPanel? quicklySellPanel = QuicklySellPanel;
			if (quicklySellPanel != null && quicklySellPanel.IsShowOrShowing)
			{
				RefreshQuicklySellGridState(failIncIdSet);
			}
		}
	}
}
