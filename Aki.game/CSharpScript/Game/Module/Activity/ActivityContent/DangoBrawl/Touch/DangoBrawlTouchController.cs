using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Commit;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Mode;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Platform;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Presenter;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction.Sticky;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;

public class DangoBrawlTouchController
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPointerBeginDrag_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlTouchController _003C_003E4__this;

		public EDragSourceKind source;

		public IDangoBrawlDraggableView view;

		public FVector pointerPos;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlTouchController dangoBrawlTouchController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dangoBrawlTouchController.PlatformAdapters.Current.OnPointerBeginDrag(source, view, pointerPos);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPointerBeginDrag_003Ed__53>(ref val2, ref this);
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
	private struct _003COnPointerClick_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlTouchController _003C_003E4__this;

		public EDragSourceKind source;

		public IDangoBrawlDraggableView view;

		public FVector pointerPos;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlTouchController dangoBrawlTouchController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dangoBrawlTouchController.PlatformAdapters.Current.OnPointerClick(source, view, pointerPos);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPointerClick_003Ed__52>(ref val2, ref this);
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
	private struct _003COnPointerEndDrag_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlTouchController _003C_003E4__this;

		public FVector pointerPos;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlTouchController dangoBrawlTouchController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = dangoBrawlTouchController.PlatformAdapters.Current.OnPointerEndDrag(pointerPos);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPointerEndDrag_003Ed__55>(ref val2, ref this);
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

	public readonly ActivityDangoBrawlData Data;

	private readonly DragContext Context;

	private readonly DropResolver Resolver;

	private readonly InteractionStateMachine InteractionFsm;

	private readonly DangoBrawlPlatformState PlatformState;

	private readonly BagHighlightPresenter Highlight;

	private readonly DangoBrawlSourceAdapterRegistry SourceAdapters;

	private readonly DangoBrawlPlatformAdapterRegistry PlatformAdapters;

	private readonly DangoBrawlInteractionModeCtrl ModesCtrl;

	private readonly DangoBrawlDragCtrl DragCtrl;

	private readonly DangoBrawlStickyCtrl StickyCtrl;

	private TimerHandle? TickHandle;

	public bool IsFsmBlocking => InteractionFsm.IsBlocking();

	public bool IsFsmHolding => InteractionFsm.IsHolding();

	public int? FsmSourceUid => InteractionFsm.GetPayLoad()?.Visual.SourceUid;

	public EDragSourceKind? FsmPayLoadSource => InteractionFsm.GetPayLoad()?.Visual.Source;

	public int? DraggingUid => DragCtrl.DraggingUid;

	public bool IsDragging => DragCtrl.IsDragging;

	public IDragVisual? DraggingVisual => DragCtrl.ActiveVisual;

	public bool IsLayerMode => ModesCtrl.Layer.IsActive;

	public IInteractionMode CurrentMode => ModesCtrl.Current;

	public ICommitStrategy CurrentCommitStrategy => CurrentMode.CommitStrategy;

	public DangoBrawlTouchController(ActivityDangoBrawlData data)
	{
		Data = data;
		Context = new DragContext();
		Resolver = new DropResolver();
		InteractionFsm = new InteractionStateMachine();
		PlatformState = new DangoBrawlPlatformState();
		Highlight = new BagHighlightPresenter(data, Resolver);
		SourceAdapters = new DangoBrawlSourceAdapterRegistry(data, Context, PlatformState);
		ModesCtrl = new DangoBrawlInteractionModeCtrl(data, Resolver, InteractionFsm);
		DragCtrl = new DangoBrawlDragCtrl(data, Context, Resolver, InteractionFsm, SourceAdapters, Highlight, ModesCtrl);
		StickyCtrl = new DangoBrawlStickyCtrl(data, Resolver, InteractionFsm, PlatformState, ModesCtrl, SourceAdapters, Highlight);
		PlatformAdapters = new DangoBrawlPlatformAdapterRegistry(InteractionFsm, PlatformState, DragCtrl, StickyCtrl);
	}

	public void Start()
	{
		Resolver.Start();
		Context.Start();
		PlatformAdapters.Start();
		EventSystem.Instance.Add(EEventName.OnDangoBrawlShopSold, (Delegate)new Action<int>(OnShopSold));
		EventSystem.Instance.Add(EEventName.OnDangoBrawlBagUpdated, (Action)OnBagUpdated);
		EventSystem.Instance.Add(EEventName.OnDangoBrawlShopRefreshed, (Action)OnShopRefreshed);
		EventSystem.Instance.Add(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnInputControllerChange));
		InitStickyTickHandle();
	}

	public void Stop()
	{
		ClearStickyTickHandle();
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlShopSold, (Delegate)new Action<int>(OnShopSold));
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlBagUpdated, (Action)OnBagUpdated);
		EventSystem.Instance.Remove(EEventName.OnDangoBrawlShopRefreshed, (Action)OnShopRefreshed);
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnInputControllerChange));
		ModesCtrl.Layer.Discard();
		Resolver.Stop();
		Context.Stop();
		PlatformAdapters.Stop();
		Highlight.Clear();
		CancelInteractionIfAny();
	}

	private void InitStickyTickHandle()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		ClearStickyTickHandle();
		TickHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnTick, 20f, 1f, (Stat)null, (string)null, true);
	}

	private void ClearStickyTickHandle()
	{
		if (TickHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TickHandle);
			TickHandle = null;
		}
	}

	public DragContext GetContext()
	{
		return Context;
	}

	public InteractionStateMachine GetInteractionFsm()
	{
		return InteractionFsm;
	}

	public IDragSourceAdapter? GetSourceAdapter(EDragSourceKind source)
	{
		return SourceAdapters.Get(source);
	}

	public BagSourceAdapter? GetBagSourceAdapter()
	{
		return SourceAdapters.Get(EDragSourceKind.Bag) as BagSourceAdapter;
	}

	public IInteractionMode GetLayerMode()
	{
		return ModesCtrl.Layer;
	}

	public IInteractionMode GetCurrentLayerMode()
	{
		return CurrentMode;
	}

	public void ClearSelection()
	{
		Context.ClearSelection();
	}

	public void SetDragLayer(UUIItem? layer)
	{
		Context.DragLayer = layer;
	}

	public IDangoBrawlBagDropZoneExtra? GetBagDropZoneExtra()
	{
		return Resolver.GetZone(EDragTargetKind.Bag)?.BagExtra;
	}

	public IDangoBrawlBenchDropZoneExtra? GetBenchDropZoneExtra()
	{
		return Resolver.GetBenchDropZoneExtra();
	}

	public void RegisterDropZone(DangoBrawlDropZone zone)
	{
		Resolver.RegisterZone(zone);
	}

	public void UnregisterDropZone(EDragTargetKind kind)
	{
		Resolver.UnregisterZone(kind);
	}

	public BagHighlightPresenter GetHighlight()
	{
		return Highlight;
	}

	public DangoBrawlPlatformState GetPlatformState()
	{
		return PlatformState;
	}

	public EInputPlatform GetInputPlatform()
	{
		return PlatformState.Current;
	}

	[AsyncStateMachine(typeof(_003COnPointerClick_003Ed__52))]
	public UniTask OnPointerClick(EDragSourceKind source, IDangoBrawlDraggableView view, FVector pointerPos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003COnPointerClick_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.source = source;
		obj.view = view;
		obj.pointerPos = pointerPos;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPointerClick_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPointerBeginDrag_003Ed__53))]
	public UniTask OnPointerBeginDrag(EDragSourceKind source, IDangoBrawlDraggableView view, FVector pointerPos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003COnPointerBeginDrag_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.source = source;
		obj.view = view;
		obj.pointerPos = pointerPos;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPointerBeginDrag_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnPointerDrag(FVector pointerPos)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PlatformAdapters.Current.OnPointerDrag(pointerPos);
	}

	[AsyncStateMachine(typeof(_003COnPointerEndDrag_003Ed__55))]
	public UniTask OnPointerEndDrag(FVector pointerPos)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnPointerEndDrag_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.pointerPos = pointerPos;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPointerEndDrag_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void TryCancelInteraction()
	{
		if (!IsDragging && !IsFsmBlocking)
		{
			CancelInteractionIfAny();
		}
	}

	public void CancelInteractionIfAny()
	{
		CancelDragInAny();
		CancelBlockingInAny();
	}

	public void CancelDragInAny()
	{
		DragCtrl.CancelCurrent();
	}

	public void CancelBlockingInAny()
	{
		InteractionFsm.CancelCurrent();
		Highlight.Clear();
		Context.ClearSelection();
	}

	public void ReleaseHoldingSourceView(IDangoBrawlDraggableView? sourceView = null)
	{
		DragCtrl.ReleaseHoldingSourceView(sourceView);
	}

	public UniTask<EPlaceResult> TryCommit(IDragSourceAdapter adapter, IDragVisual visual, DragTarget target, ItemSucAnchor? anchor)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return CurrentCommitStrategy.Commit(adapter, visual, target, anchor);
	}

	public void EnqueueLayerBagToBench(int uid)
	{
		ModesCtrl.Layer.EnqueueBagToBench(uid);
	}

	public void TryEnterReplaceSticky(List<DangoBrawlBackpackItemData>? abandonedFollowers, List<DangoBrawlBackpackItemData>? replacedItems)
	{
		StickyCtrl.TryEnterReplaceSticky(abandonedFollowers, replacedItems);
	}

	public void RotateDrag()
	{
		DragCtrl.RepositionAfterRotate();
	}

	public void RotateSticky()
	{
		StickyCtrl.RotateVisual();
	}

	private void OnTick(float delta)
	{
		PlatformAdapters.Current.OnTick(delta);
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		PlatformState.UpdatePlatform();
		PlatformAdapters.UpdatePlatform();
		CancelInteractionIfAny();
	}

	private void OnShopSold(int uid)
	{
		CancelInteractionIfAny();
	}

	private void OnBagUpdated()
	{
		Context.ClearSelection();
		Highlight.Clear();
	}

	private void OnShopRefreshed()
	{
		Context.ClearSelection();
	}
}
