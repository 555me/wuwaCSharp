using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Mode;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Presenter;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;

public class DangoBrawlDragCtrl
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBeginDrag_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IDangoBrawlDraggableView view;

		public EDragSourceKind source;

		public DangoBrawlDragCtrl _003C_003E4__this;

		public FVector pointerPos;

		private int _003Cuid_003E5__2;

		private int _003CconfigId_003E5__3;

		private IDragSourceAdapter _003Cadapter_003E5__4;

		private Awaiter<BuildResult?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Unknown result type (might be due to invalid IL or missing references)
			//IL_037a: Unknown result type (might be due to invalid IL or missing references)
			//IL_038b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0390: Unknown result type (might be due to invalid IL or missing references)
			//IL_0397: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlDragCtrl dangoBrawlDragCtrl = _003C_003E4__this;
			try
			{
				Awaiter<BuildResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02b6;
				}
				_003Cuid_003E5__2 = view.MyUid;
				_003CconfigId_003E5__3 = view.MyConfigId;
				if (_003Cuid_003E5__2 <= 0 || _003CconfigId_003E5__3 <= 0)
				{
					Log.Instance.Warn((ELogModule)348, (ELogAuthor)107, $"[DragCtrl] BeginDrag 非法入参 uid={_003Cuid_003E5__2} configId={_003CconfigId_003E5__3} source={source}", default(ReadOnlySpan<(string, object)>));
				}
				else if (dangoBrawlDragCtrl.Modes.Current.AllowInteract(_003CconfigId_003E5__3))
				{
					if (dangoBrawlDragCtrl.Session != null)
					{
						Log.Instance.Warn((ELogModule)348, (ELogAuthor)107, $"[DragCtrl] BeginDrag 重入，已存在 Session（uid={_003Cuid_003E5__2} source={source}）", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						EventSystem.Instance.Emit(EEventName.OnDangoBrawlDragWillBegin, source, _003Cuid_003E5__2);
						dangoBrawlDragCtrl.Context.ClearSelection();
						if (dangoBrawlDragCtrl.InteractionFsm.IsBlocking())
						{
							if (dangoBrawlDragCtrl.InteractionFsm.IsBlockingOwnedBy(source, _003Cuid_003E5__2))
							{
								dangoBrawlDragCtrl.ResumeBlockingSession(pointerPos);
							}
							if (dangoBrawlDragCtrl.Session == null)
							{
								DangoBrawlViewManager.TryBlockIfHolding();
							}
						}
						else
						{
							_003Cadapter_003E5__4 = dangoBrawlDragCtrl.SourceAdapters.Get(source);
							if (_003Cadapter_003E5__4 != null)
							{
								val = _003Cadapter_003E5__4.Build(view).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<BuildResult>, _003CBeginDrag_003Ed__15>(ref val, ref this);
									return;
								}
								goto IL_02b6;
							}
							Log.Instance.Error((ELogModule)348, (ELogAuthor)107, $"[DragCtrl] BeginDrag 取不到源适配器 source={source} uid={_003Cuid_003E5__2}", default(ReadOnlySpan<(string, object)>));
						}
					}
				}
				goto end_IL_000e;
				IL_02b6:
				BuildResult result = val.GetResult();
				if (result == null)
				{
					Log.Instance.Warn((ELogModule)348, (ELogAuthor)107, $"[DragCtrl] BeginDrag adapter.Build 返回 null source={source} uid={_003Cuid_003E5__2} configId={_003CconfigId_003E5__3}", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					var (dragVisual2, _) = result;
					dangoBrawlDragCtrl.Session = new DragSession(_003Cadapter_003E5__4, dragVisual2, view);
					view.OnDragSourceBegin();
					dragVisual2.MoveTo(DangoBrawlUtil.PointerToLgui(pointerPos));
					dangoBrawlDragCtrl.Session.LastPointerPos = pointerPos;
					dangoBrawlDragCtrl.UpdateHighlightFromPointer(pointerPos);
					EventSystem.Instance.Emit(EEventName.OnDangoBrawlDragBegin, source, _003CconfigId_003E5__3);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cadapter_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cadapter_003E5__4 = null;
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
	private struct _003CEndDrag_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlDragCtrl _003C_003E4__this;

		public FVector pointerPos;

		private DragSession _003Csession_003E5__2;

		private DragTarget _003Ctarget_003E5__3;

		private ItemSucAnchor _003Canchor_003E5__4;

		private Awaiter<EPlaceResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlDragCtrl dangoBrawlDragCtrl = _003C_003E4__this;
			try
			{
				Awaiter<EPlaceResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0106;
				}
				_003Csession_003E5__2 = dangoBrawlDragCtrl.Session;
				if (_003Csession_003E5__2 != null)
				{
					dangoBrawlDragCtrl.Session = null;
					_003Ctarget_003E5__3 = dangoBrawlDragCtrl.Resolver.Resolve(_003Csession_003E5__2.Visual, pointerPos);
					_003Canchor_003E5__4 = dangoBrawlDragCtrl.GetAnchor(_003Csession_003E5__2.Visual);
					val = dangoBrawlDragCtrl.Modes.Current.CommitStrategy.Commit(_003Csession_003E5__2.Adapter, _003Csession_003E5__2.Visual, _003Ctarget_003E5__3, _003Canchor_003E5__4).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EPlaceResult>, _003CEndDrag_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_0106;
				}
				EventSystem.Instance.Emit(EEventName.OnDangoBrawlDragEndAnyWay);
				goto end_IL_000e;
				IL_0106:
				switch (val.GetResult())
				{
				case EPlaceResult.Holding:
					dangoBrawlDragCtrl.InteractionFsm.EnterHolding(_003Csession_003E5__2.Adapter, _003Csession_003E5__2.Visual, _003Canchor_003E5__4, _003Ctarget_003E5__3, _003Csession_003E5__2.SourceView);
					dangoBrawlDragCtrl.SnapHoldingVisualToGrid(_003Csession_003E5__2.Visual, DangoBrawlUtil.PointerToLgui(pointerPos));
					if (_003Ctarget_003E5__3 != null)
					{
						dangoBrawlDragCtrl.Highlight.Update(_003Csession_003E5__2.Visual, _003Ctarget_003E5__3);
					}
					EventSystem.Instance.Emit(EEventName.OnDangoBrawlDragEndAnyWay);
					goto end_IL_000e;
				default:
					_003Csession_003E5__2.Adapter.Cancel(_003Csession_003E5__2.Visual, _003Canchor_003E5__4);
					break;
				case EPlaceResult.Success:
					break;
				}
				_003Csession_003E5__2.SourceView?.OnDragSourceEnd();
				dangoBrawlDragCtrl.Highlight.Clear();
				EventSystem.Instance.Emit(EEventName.OnDangoBrawlDragEnd);
				EventSystem.Instance.Emit(EEventName.OnDangoBrawlDragEndAnyWay);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Csession_003E5__2 = null;
				_003Ctarget_003E5__3 = null;
				_003Canchor_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Csession_003E5__2 = null;
			_003Ctarget_003E5__3 = null;
			_003Canchor_003E5__4 = null;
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

	private readonly ActivityDangoBrawlData Data;

	private readonly DragContext Context;

	private readonly DangoBrawlSourceAdapterRegistry SourceAdapters;

	private readonly InteractionStateMachine InteractionFsm;

	private readonly DropResolver Resolver;

	private readonly BagHighlightPresenter Highlight;

	private readonly DangoBrawlInteractionModeCtrl Modes;

	private DragSession? Session;

	public bool IsDragging => Session != null;

	public int? DraggingUid => Session?.Visual.SourceUid;

	public IDragVisual? ActiveVisual => Session?.Visual;

	public DangoBrawlDragCtrl(ActivityDangoBrawlData data, DragContext context, DropResolver resolver, InteractionStateMachine fsm, DangoBrawlSourceAdapterRegistry sourceAdapters, BagHighlightPresenter highlight, DangoBrawlInteractionModeCtrl modes)
	{
		Data = data;
		Context = context;
		SourceAdapters = sourceAdapters;
		InteractionFsm = fsm;
		Resolver = resolver;
		Highlight = highlight;
		Modes = modes;
	}

	[AsyncStateMachine(typeof(_003CBeginDrag_003Ed__15))]
	public UniTask BeginDrag(EDragSourceKind source, IDangoBrawlDraggableView view, FVector pointerPos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CBeginDrag_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.source = source;
		obj.view = view;
		obj.pointerPos = pointerPos;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBeginDrag_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void UpdateDrag(FVector pointerPos)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (Session != null)
		{
			Session.LastPointerPos = pointerPos;
			Session.Visual.MoveTo(DangoBrawlUtil.PointerToLgui(pointerPos));
			UpdateHighlightFromPointer(pointerPos);
		}
	}

	[AsyncStateMachine(typeof(_003CEndDrag_003Ed__17))]
	public UniTask EndDrag(FVector pointerPos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CEndDrag_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.pointerPos = pointerPos;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEndDrag_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ResumeBlockingSession(FVector pointerPos)
	{
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		if (Session == null && InteractionFsm.IsBlocking())
		{
			InteractionPayload payLoad = InteractionFsm.GetPayLoad();
			if (payLoad?.SourceView == null)
			{
				Log.Instance.Warn((ELogModule)348, (ELogAuthor)107, $"[DragCtrl] ResumeBlockingSession no-op：SourceView 为 null（payLoad={((payLoad == null) ? "null" : "非null")} uid={payLoad?.Visual.SourceUid ?? (-1)}）", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				IDangoBrawlDraggableView sourceView = payLoad.SourceView;
				EventSystem.Instance.Emit(EEventName.OnDangoBrawlDragWillBegin, payLoad.Visual.Source, payLoad.Visual.SourceUid);
				Session = new DragSession(payLoad.Adapter, payLoad.Visual, sourceView);
				sourceView.OnDragSourceBegin();
				payLoad.Visual.MoveTo(DangoBrawlUtil.PointerToLgui(pointerPos));
				Session.LastPointerPos = pointerPos;
				UpdateHighlightFromPointer(pointerPos);
				InteractionFsm.ExitBlocking();
				EventSystem.Instance.Emit(EEventName.OnDangoBrawlDragBegin, payLoad.Visual.Source, payLoad.Visual.ConfigId);
			}
		}
	}

	public bool IsHoveringBlockingItem()
	{
		InteractionPayload payLoad = InteractionFsm.GetPayLoad();
		if (payLoad != null)
		{
			return Context.IsHovered(payLoad.Visual.Source, payLoad.Visual.SourceUid);
		}
		return false;
	}

	public void CancelCurrent()
	{
		DragSession session = Session;
		if (session != null)
		{
			Session = null;
			ItemSucAnchor anchor = GetAnchor(session.Visual);
			session.Adapter.Cancel(session.Visual, anchor);
			session.SourceView?.OnDragSourceEnd();
			Highlight.Clear();
			Context.ClearSelection();
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlDragEnd);
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlDragEndAnyWay);
		}
	}

	public void ReleaseHoldingSourceView(IDangoBrawlDraggableView? sourceView = null)
	{
		sourceView?.OnDragSourceEnd();
		Highlight.Clear();
	}

	public void RepositionAfterRotate()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (Session != null)
		{
			Session.Visual.MoveTo(DangoBrawlUtil.PointerToLgui(Session.LastPointerPos));
			UpdateHighlightFromPointer(Session.LastPointerPos);
		}
	}

	private void UpdateHighlightFromPointer(FVector pointerPos)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (Session != null)
		{
			Highlight.UpdateFromPointer(Session.Visual, pointerPos);
		}
	}

	private ItemSucAnchor? GetAnchor(IDragVisual visual)
	{
		ActivityDangoBrawlData data = Data;
		if (visual.Source == EDragSourceKind.Bag)
		{
			return data.BagpackData?.GetItem(visual.SourceUid)?.MyLastAnchor;
		}
		if (visual.Source == EDragSourceKind.Bench)
		{
			return data.BenchData?.GetItem(visual.SourceUid)?.MyLastAnchor;
		}
		return null;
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
}
