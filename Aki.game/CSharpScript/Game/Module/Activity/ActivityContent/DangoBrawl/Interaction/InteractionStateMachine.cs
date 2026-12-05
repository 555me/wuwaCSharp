using System;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction;

public class InteractionStateMachine
{
	private InteractionSnapshot Current = new InteractionSnapshot
	{
		State = EInteractionState.Idle
	};

	public InteractionSnapshot Snapshot()
	{
		return Current;
	}

	public bool IsIdle()
	{
		return Current.State == EInteractionState.Idle;
	}

	public bool IsHolding()
	{
		return Current.State == EInteractionState.Holding;
	}

	public bool IsSticky()
	{
		return Current.State == EInteractionState.Sticky;
	}

	public bool IsBlocking()
	{
		if (Current.State != EInteractionState.Holding)
		{
			return Current.State == EInteractionState.Sticky;
		}
		return true;
	}

	public InteractionPayload? GetPayLoad()
	{
		return Current.PayLoad;
	}

	public bool IsBlockingOwnedBy(EDragSourceKind source, int sourceUid)
	{
		InteractionPayload payLoad = Current.PayLoad;
		if (payLoad == null)
		{
			return false;
		}
		if (payLoad.Visual.Source == source)
		{
			return payLoad.Visual.SourceUid == sourceUid;
		}
		return false;
	}

	public bool CheckIsInState(int sourceUid, EInteractionState state)
	{
		InteractionPayload payLoad = Current.PayLoad;
		if (payLoad == null)
		{
			return false;
		}
		if (payLoad.Visual.SourceUid == sourceUid)
		{
			return Current.State == state;
		}
		return false;
	}

	public void EnterHolding(IDragSourceAdapter adapter, IDragVisual visual, ItemSucAnchor? anchor, DragTarget? lastTarget, IDangoBrawlDraggableView? sourceView = null)
	{
		if (Current.State != EInteractionState.Idle)
		{
			Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[InteractionFSM] EnterHolding 时已在 {Current.State}，先取消旧 entry", default(ReadOnlySpan<(string, object)>));
			CancelCurrent();
		}
		Current = new InteractionSnapshot
		{
			State = EInteractionState.Holding,
			PayLoad = new InteractionPayload
			{
				Adapter = adapter,
				Visual = visual,
				LastSucAnchor = anchor,
				LastTarget = lastTarget,
				SourceView = sourceView
			}
		};
		EmitStateChanged();
	}

	public void EnterSticky(IDragSourceAdapter adapter, IDragVisual visual, ItemSucAnchor? anchor, DragTarget? lastTarget, IDangoBrawlDraggableView? sourceView = null)
	{
		if (Current.State != EInteractionState.Idle)
		{
			Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, $"[InteractionFSM] EnterSticky 时已在 {Current.State}，先取消旧 entry", default(ReadOnlySpan<(string, object)>));
			CancelCurrent();
		}
		Current = new InteractionSnapshot
		{
			State = EInteractionState.Sticky,
			PayLoad = new InteractionPayload
			{
				Adapter = adapter,
				Visual = visual,
				LastSucAnchor = anchor,
				LastTarget = lastTarget,
				SourceView = sourceView
			}
		};
		EmitStateChanged();
	}

	public InteractionPayload? ExitBlocking()
	{
		if (Current.State == EInteractionState.Idle)
		{
			return null;
		}
		InteractionPayload? payLoad = Current.PayLoad;
		Current = new InteractionSnapshot
		{
			State = EInteractionState.Idle
		};
		EmitStateChanged();
		return payLoad;
	}

	public void StickyToHolding(DragTarget? newLastTarget = null)
	{
		if (Current.State == EInteractionState.Sticky && Current.PayLoad != null)
		{
			if (newLastTarget != null)
			{
				Current.PayLoad.LastTarget = newLastTarget;
			}
			Current = new InteractionSnapshot
			{
				State = EInteractionState.Holding,
				PayLoad = Current.PayLoad
			};
			EmitStateChanged();
		}
	}

	public void CancelCurrent()
	{
		if (Current.State != EInteractionState.Idle && Current.PayLoad != null)
		{
			InteractionPayload payLoad = Current.PayLoad;
			Current = new InteractionSnapshot
			{
				State = EInteractionState.Idle
			};
			payLoad.Adapter.Cancel(payLoad.Visual, payLoad.LastSucAnchor);
			payLoad.SourceView?.OnDragSourceEnd();
			EmitStateChanged();
		}
	}

	private void EmitStateChanged()
	{
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlInteractionStateChanged, Current.State);
	}
}
