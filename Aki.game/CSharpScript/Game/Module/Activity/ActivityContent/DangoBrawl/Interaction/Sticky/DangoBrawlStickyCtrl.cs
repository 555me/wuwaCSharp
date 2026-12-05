using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Mode;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Platform;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Presenter;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Sticky;

public class DangoBrawlStickyCtrl
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBeginStickyCore_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int uid;

		public IDragSourceAdapter adapter;

		public EDangoBrawlRotate? forceRotate;

		public DangoBrawlStickyCtrl _003C_003E4__this;

		public FVector pointerPos;

		private DangoBrawlItemViewRegistry _003Cregistry_003E5__2;

		private IDangoBrawlDraggableView _003CsourceView_003E5__3;

		private int _003Ci_003E5__4;

		private Awaiter _003C_003Eu__1;

		private Awaiter<BuildResult?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlStickyCtrl dangoBrawlStickyCtrl = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<BuildResult> val;
				if (num != 0)
				{
					if (num != 1)
					{
						_003Cregistry_003E5__2 = DangoBrawlModel.Instance.GetViewRegistry();
						_003CsourceView_003E5__3 = null;
						_003Ci_003E5__4 = 0;
						goto IL_00d7;
					}
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0161;
				}
				Awaiter val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00be;
				IL_00be:
				val2.GetResult();
				goto IL_00c5;
				IL_00d7:
				if (_003Ci_003E5__4 < 10 && _003CsourceView_003E5__3 == null)
				{
					_003CsourceView_003E5__3 = _003Cregistry_003E5__2?.GetView(uid);
					if (_003CsourceView_003E5__3 == null)
					{
						YieldAwaitable val3 = UniTask.Yield();
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBeginStickyCore_003Ed__13>(ref val2, ref this);
							return;
						}
						goto IL_00be;
					}
					goto IL_00c5;
				}
				if (_003CsourceView_003E5__3 != null)
				{
					val = adapter.Build(_003CsourceView_003E5__3).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BuildResult>, _003CBeginStickyCore_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0161;
				}
				result = false;
				goto end_IL_000e;
				IL_0161:
				BuildResult result2 = val.GetResult();
				if (result2 == null)
				{
					result = false;
				}
				else
				{
					var (dragVisual2, _) = result2;
					if (forceRotate.HasValue)
					{
						dragVisual2.Rotate = forceRotate.Value;
						dragVisual2.DraggableItem?.SetDraggableRotation(forceRotate.Value);
					}
					dangoBrawlStickyCtrl.Fsm.EnterSticky(adapter, dragVisual2, null, null, _003CsourceView_003E5__3);
					_003CsourceView_003E5__3.OnDragSourceBegin();
					dragVisual2.MoveTo(DangoBrawlUtil.PointerToLgui(pointerPos));
					result = true;
				}
				goto end_IL_000e;
				IL_00c5:
				_003Ci_003E5__4++;
				goto IL_00d7;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cregistry_003E5__2 = null;
				_003CsourceView_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cregistry_003E5__2 = null;
			_003CsourceView_003E5__3 = null;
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
	private struct _003CPlace_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlStickyCtrl _003C_003E4__this;

		public FVector pointerPos;

		private IDangoBrawlDraggableView _003CstickySourceView_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlStickyCtrl dangoBrawlStickyCtrl = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0048;
				}
				if (dangoBrawlStickyCtrl.Fsm.IsSticky())
				{
					_003CstickySourceView_003E5__2 = dangoBrawlStickyCtrl.Fsm.GetPayLoad()?.SourceView;
					dangoBrawlStickyCtrl.Placing = true;
					goto IL_0048;
				}
				goto end_IL_000e;
				IL_0048:
				bool result;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = dangoBrawlStickyCtrl.PlaceAtPointer(pointerPos).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlace_003Ed__11>(ref val, ref this);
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
				finally
				{
					if (num < 0)
					{
						dangoBrawlStickyCtrl.Placing = false;
					}
				}
				if (result)
				{
					_003CstickySourceView_003E5__2?.OnDragSourceEnd();
					dangoBrawlStickyCtrl.Highlight.Clear();
				}
				else if (dangoBrawlStickyCtrl.Fsm.IsHolding())
				{
					InteractionPayload payLoad = dangoBrawlStickyCtrl.Fsm.GetPayLoad();
					if (payLoad != null)
					{
						dangoBrawlStickyCtrl.SnapHoldingVisualToGrid(payLoad.Visual, DangoBrawlUtil.PointerToLgui(pointerPos));
						if (payLoad.LastTarget != null)
						{
							dangoBrawlStickyCtrl.Highlight.Update(payLoad.Visual, payLoad.LastTarget);
						}
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CstickySourceView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CstickySourceView_003E5__2 = null;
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
	private struct _003CPlaceAtPointer_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DangoBrawlStickyCtrl _003C_003E4__this;

		public FVector pointerPos;

		private DragTarget _003Ctarget_003E5__2;

		private Awaiter<EPlaceResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlStickyCtrl dangoBrawlStickyCtrl = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<EPlaceResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d1;
				}
				InteractionPayload payLoad = dangoBrawlStickyCtrl.Fsm.GetPayLoad();
				if (payLoad != null)
				{
					IDragVisual visual = payLoad.Visual;
					IDragSourceAdapter adapter = payLoad.Adapter;
					ItemSucAnchor lastSucAnchor = payLoad.LastSucAnchor;
					_003Ctarget_003E5__2 = dangoBrawlStickyCtrl.Resolver.Resolve(visual, pointerPos);
					val = dangoBrawlStickyCtrl.Modes.Current.CommitStrategy.Commit(adapter, visual, _003Ctarget_003E5__2, lastSucAnchor).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EPlaceResult>, _003CPlaceAtPointer_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_00d1;
				}
				result = false;
				goto end_IL_000e;
				IL_00d1:
				switch (val.GetResult())
				{
				case EPlaceResult.Success:
					dangoBrawlStickyCtrl.Fsm.ExitBlocking();
					result = true;
					goto end_IL_000e;
				case EPlaceResult.Holding:
					dangoBrawlStickyCtrl.Fsm.StickyToHolding(_003Ctarget_003E5__2);
					break;
				}
				result = false;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctarget_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctarget_003E5__2 = null;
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

	private readonly InteractionStateMachine Fsm;

	private readonly DropResolver Resolver;

	private readonly DangoBrawlSourceAdapterRegistry DangoBrawlSourceAdapters;

	private readonly ActivityDangoBrawlData Data;

	private readonly BagHighlightPresenter Highlight;

	private readonly DangoBrawlInteractionModeCtrl Modes;

	private readonly DangoBrawlPlatformState PlatformState;

	private bool Placing;

	public DangoBrawlStickyCtrl(ActivityDangoBrawlData data, DropResolver resolver, InteractionStateMachine fsm, DangoBrawlPlatformState platformState, DangoBrawlInteractionModeCtrl modes, DangoBrawlSourceAdapterRegistry dangoBrawlSourceAdapters, BagHighlightPresenter highlight)
	{
		Fsm = fsm;
		Resolver = resolver;
		DangoBrawlSourceAdapters = dangoBrawlSourceAdapters;
		Data = data;
		Highlight = highlight;
		Modes = modes;
		PlatformState = platformState;
	}

	public void TryEnterReplaceSticky(List<DangoBrawlBackpackItemData>? abandonedFollowers, List<DangoBrawlBackpackItemData>? replacedItems)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (!PlatformState.SupportsSticky)
		{
			return;
		}
		DangoBrawlBackpackItemData dangoBrawlBackpackItemData = DangoBrawlStickyUtil.PickReplaceCandidate(abandonedFollowers, replacedItems, Modes.Layer.IsActive);
		if (dangoBrawlBackpackItemData != null && dangoBrawlBackpackItemData.MyUid > 0 && Data.BenchData?.GetItem(dangoBrawlBackpackItemData.MyUid) != null)
		{
			IDragSourceAdapter dragSourceAdapter = DangoBrawlSourceAdapters.Get(EDragSourceKind.Bench);
			if (dragSourceAdapter != null)
			{
				FVector currentPointerPos = GetCurrentPointerPos();
				UniTaskExtensions.Forget<bool>(BeginStickyCore(dragSourceAdapter, dangoBrawlBackpackItemData.MyUid, currentPointerPos, dangoBrawlBackpackItemData.MyRotation));
			}
		}
	}

	public void UpdateMove(FVector pointerPos)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (Fsm.IsSticky() && !Placing)
		{
			InteractionPayload payLoad = Fsm.GetPayLoad();
			if (payLoad != null)
			{
				payLoad.Visual.MoveTo(DangoBrawlUtil.PointerToLgui(pointerPos));
				Highlight.UpdateFromPointer(payLoad.Visual, pointerPos);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlace_003Ed__11))]
	public UniTask Place(FVector pointerPos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlace_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.pointerPos = pointerPos;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlace_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RotateVisual()
	{
		if (Fsm.IsSticky())
		{
			InteractionPayload payLoad = Fsm.GetPayLoad();
			if (payLoad != null)
			{
				EDangoBrawlRotate eDangoBrawlRotate = DangoBrawlUtil.NextRotate(payLoad.Visual.Rotate);
				payLoad.Visual.Rotate = eDangoBrawlRotate;
				payLoad.Visual.DraggableItem?.SetDraggableRotation(eDangoBrawlRotate);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CBeginStickyCore_003Ed__13))]
	private UniTask<bool> BeginStickyCore(IDragSourceAdapter adapter, int uid, FVector pointerPos, EDangoBrawlRotate? forceRotate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CBeginStickyCore_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.adapter = adapter;
		obj.uid = uid;
		obj.pointerPos = pointerPos;
		obj.forceRotate = forceRotate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBeginStickyCore_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlaceAtPointer_003Ed__14))]
	private UniTask<bool> PlaceAtPointer(FVector pointerPos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaceAtPointer_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.pointerPos = pointerPos;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaceAtPointer_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SnapHoldingVisualToGrid(IDragVisual visual, FVector2D pointerLguiPos)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlDropZone zone = Resolver.GetZone(EDragTargetKind.Bag);
		if (zone?.BagExtra != null)
		{
			UUIItem gridContainer = zone.BagExtra.GetGridContainer();
			if (gridContainer != null && ((UnrealObject)gridContainer).IsValid())
			{
				int gridSize = 136;
				visual.MoveTo(DangoBrawlUtil.CalcGridSnapByPointer(gridContainer, visual, pointerLguiPos, gridSize).CorrectedPointer);
			}
		}
	}

	private static FVector GetCurrentPointerPos()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		ULGUIPointerEventData? pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0);
		Nullable val = ((pointerEventData != null) ? new Nullable(pointerEventData.pointerPosition) : ((Nullable)null));
		if (val.HasValue)
		{
			FVector valueOrDefault = val.GetValueOrDefault();
			return new FVector(valueOrDefault.X, valueOrDefault.Y, 0f);
		}
		Vector2D val2 = Global.CharacterController?.GetCursorPosition();
		if (val2 == null)
		{
			return new FVector(0f, 0f, 0f);
		}
		return new FVector((float)val2.X, (float)val2.Y, 0f);
	}
}
