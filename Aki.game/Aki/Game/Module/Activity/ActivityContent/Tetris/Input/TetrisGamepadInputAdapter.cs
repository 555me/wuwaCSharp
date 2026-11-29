using System;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.Input;

internal sealed class TetrisGamepadInputAdapter(ITetrisDragHost host, Func<UiNavigationViewHandle?> getNavigationHandle, Func<bool> canRouteInput) : TetrisNativeInputAdapter(host)
{
	private enum EConfirmPhase
	{
		None,
		Pick,
		Place
	}

	private UiNavigationViewHandle? LockedNavigationHandle;

	private bool OwnsNavigationLock;

	private long ActivationId;

	private TInputHandle<InputDistributeDefine.EActionType>? ConfirmActionHandler;

	private EConfirmPhase ConfirmPhase;

	private long ConfirmSessionId;

	private bool RequiresConfirmRelease;

	private long? PresentedSessionId;

	public override EInputControllerMainType InputMode => (EInputControllerMainType)2;

	public override void Start()
	{
		if (IsStarted)
		{
			return;
		}
		UiNavigationViewHandle uiNavigationViewHandle = getNavigationHandle();
		if (uiNavigationViewHandle == null)
		{
			return;
		}
		TsUiNavigationPanelConfig? mainPanel = uiNavigationViewHandle.MainPanel;
		if (mainPanel != null && ((UnrealObject)mainPanel).IsValid() && uiNavigationViewHandle.MainPanel.ViewHandle == uiNavigationViewHandle && UiNavigationViewManager.Instance.GetCurrentViewHandle() == uiNavigationViewHandle)
		{
			LockedNavigationHandle = uiNavigationViewHandle;
			uiNavigationViewHandle.SetLockUseDragState(value: true);
			OwnsNavigationLock = true;
			ConfirmPhase = EConfirmPhase.None;
			ConfirmSessionId = 0L;
			RequiresConfirmRelease = InputDistributeModel.Instance.IsActionInPress("UI键盘F手柄A");
			PresentedSessionId = null;
			base.Start();
			long activationId = ++ActivationId;
			ConfirmActionHandler = (string actionName, InputDistributeDefine.EActionType actionType, InputIdentification identification) =>
			{
				OnConfirmAction(activationId, actionType);
			};
			InputDistributeController.Instance.BindActionIgnoreLimit("UI键盘F手柄A", ConfirmActionHandler);
			SyncDragPresentation();
		}
	}

	public override void Stop()
	{
		if (!IsStarted)
		{
			return;
		}
		base.Stop();
		ActivationId++;
		TInputHandle<InputDistributeDefine.EActionType> confirmActionHandler = ConfirmActionHandler;
		if (confirmActionHandler != null)
		{
			ConfirmActionHandler = null;
			InputDistributeController.Instance.UnBindActionIgnoreLimit("UI键盘F手柄A", confirmActionHandler);
		}
		ConfirmPhase = EConfirmPhase.None;
		ConfirmSessionId = 0L;
		RequiresConfirmRelease = false;
		PresentedSessionId = null;
		if (IsOwnHandleValid())
		{
			LockedNavigationHandle.NotifyNavigationMousePositionDragState(state: false);
			if (UiNavigationViewManager.Instance.GetCurrentViewHandle() == LockedNavigationHandle)
			{
				LockedNavigationHandle.SetGamepadMouseTrigger(isPress: false);
			}
			if (OwnsNavigationLock)
			{
				LockedNavigationHandle.SetLockUseDragState(value: false);
			}
		}
		OwnsNavigationLock = false;
		LockedNavigationHandle = null;
		Host.SetGamepadDragging(isDragging: false);
	}

	public override void OnDragCancelled()
	{
		bool flag = ConfirmPhase != EConfirmPhase.None;
		RequiresConfirmRelease |= flag || InputDistributeModel.Instance.IsActionInPress("UI键盘F手柄A");
		ConfirmPhase = EConfirmPhase.None;
		ConfirmSessionId = 0L;
	}

	public override long OnBeginDrag(in TetrisPointerSnapshot pointer, BlockInstance? shape)
	{
		return 0L;
	}

	public override bool OnDrag(long sessionId, in TetrisPointerSnapshot pointer)
	{
		return false;
	}

	public override bool OnEndDrag(long sessionId, in TetrisPointerSnapshot pointer)
	{
		return false;
	}

	public override void OnTick(float delta)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (!CanAcceptInput())
		{
			return;
		}
		bool flag = InputDistributeModel.Instance.IsActionInPress("UI键盘F手柄A");
		if (ConfirmPhase != EConfirmPhase.None && (!flag || (ConfirmSessionId != 0L && Host.ActiveDragSessionId != ConfirmSessionId)))
		{
			OnDragCancelled();
		}
		if (!flag)
		{
			RequiresConfirmRelease = false;
		}
		long? activeDragSessionId = Host.ActiveDragSessionId;
		if (activeDragSessionId.HasValue)
		{
			long valueOrDefault = activeDragSessionId.GetValueOrDefault();
			if (!TryGetPointerPosition(out var pointerPosition, out var reason))
			{
				CancelSession(valueOrDefault, reason);
				return;
			}
			if (!Host.UpdateDrag(valueOrDefault, pointerPosition))
			{
				OnDragCancelled();
			}
		}
		SyncDragPresentation();
	}

	public override void OnPickShape(int handIndex)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (!CanAcceptInput() || Host.CurrentDragHandIndex == handIndex || !Host.TryGetHandPointer(handIndex, out TetrisPointerSnapshot pointer, out BlockInstance shape) || pointer.InputMode != InputMode || (int)pointer.PointerInputType != 1)
		{
			return;
		}
		long? activeDragSessionId = Host.ActiveDragSessionId;
		if (activeDragSessionId.HasValue)
		{
			long valueOrDefault = activeDragSessionId.GetValueOrDefault();
			if (Host.TryReplaceDragShape(valueOrDefault, handIndex))
			{
				Host.UpdateDrag(valueOrDefault, pointer.PointerPosition);
			}
		}
		else
		{
			Host.TryBeginDrag(in pointer, shape, out var _);
		}
		SyncDragPresentation();
	}

	private void OnConfirmAction(long activationId, InputDistributeDefine.EActionType actionType)
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		if (activationId != ActivationId || !CanAcceptInput() || activationId != ActivationId)
		{
			return;
		}
		switch (actionType)
		{
		case InputDistributeDefine.EActionType.Press:
		{
			if (RequiresConfirmRelease || ConfirmPhase != EConfirmPhase.None)
			{
				break;
			}
			RequiresConfirmRelease = true;
			long? activeDragSessionId = Host.ActiveDragSessionId;
			if (activeDragSessionId.HasValue)
			{
				long valueOrDefault = activeDragSessionId.GetValueOrDefault();
				ConfirmPhase = EConfirmPhase.Place;
				ConfirmSessionId = valueOrDefault;
			}
			else
			{
				ConfirmPhase = EConfirmPhase.Pick;
				ConfirmSessionId = 0L;
				if (Host.TryGetHitHandPointer(out TetrisPointerSnapshot pointer, out BlockInstance shape) && Host.TryBeginDrag(in pointer, shape, out var sessionId))
				{
					ConfirmSessionId = sessionId;
				}
			}
			SyncDragPresentation();
			break;
		}
		case InputDistributeDefine.EActionType.Release:
		{
			EConfirmPhase confirmPhase = ConfirmPhase;
			long confirmSessionId = ConfirmSessionId;
			ConfirmPhase = EConfirmPhase.None;
			ConfirmSessionId = 0L;
			RequiresConfirmRelease = false;
			if (confirmPhase == EConfirmPhase.Place && confirmSessionId != 0L && Host.ActiveDragSessionId == confirmSessionId)
			{
				if (TryGetPointerPosition(out var pointerPosition, out var reason))
				{
					Host.CompleteDrag(confirmSessionId, pointerPosition);
				}
				else
				{
					CancelSession(confirmSessionId, reason);
				}
			}
			SyncDragPresentation();
			break;
		}
		}
	}

	private bool CanAcceptInput()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (IsStarted && canRouteInput() && IsStarted && Host.CanHandleDragInput && Info.Instance.InputControllerMainType == InputMode && OwnsNavigationLock && IsOwnHandleValid() && getNavigationHandle() == LockedNavigationHandle)
		{
			return UiNavigationViewManager.Instance.GetCurrentViewHandle() == LockedNavigationHandle;
		}
		return false;
	}

	private bool IsOwnHandleValid()
	{
		UiNavigationViewHandle? lockedNavigationHandle = LockedNavigationHandle;
		if (lockedNavigationHandle != null)
		{
			TsUiNavigationPanelConfig? mainPanel = lockedNavigationHandle.MainPanel;
			if (((mainPanel != null) ? new bool?(((UnrealObject)mainPanel).IsValid()) : ((bool?)null)) == true)
			{
				return LockedNavigationHandle.MainPanel.ViewHandle == LockedNavigationHandle;
			}
		}
		return false;
	}

	private static bool TryGetPointerPosition(out FVector pointerPosition, out ETetrisDragCancelReason reason)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		pointerPosition = default;
		reason = ETetrisDragCancelReason.MissingPointerPosition;
		TsLguiEventSystemActor lguiEventSystemActor = LguiEventSystemManager.Instance.LguiEventSystemActor;
		if (lguiEventSystemActor != null && ((UnrealObject)lguiEventSystemActor).IsValid())
		{
			ULGUIPointerEventData pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0);
			if (pointerEventData != null)
			{
				if ((int)pointerEventData.inputType != 1)
				{
					reason = ETetrisDragCancelReason.InputOwnershipLost;
					return false;
				}
				pointerPosition = pointerEventData.pointerPosition;
				if (!float.IsFinite(pointerPosition.X) || !float.IsFinite(pointerPosition.Y))
				{
					reason = ETetrisDragCancelReason.InvalidPointerPosition;
					return false;
				}
				return true;
			}
		}
		return false;
	}

	private void CancelSession(long sessionId, ETetrisDragCancelReason reason)
	{
		OnDragCancelled();
		Host.CancelDrag(reason, sessionId);
		SyncDragPresentation();
	}

	private void SyncDragPresentation()
	{
		if (!IsOwnHandleValid())
		{
			return;
		}
		long? activeDragSessionId = Host.ActiveDragSessionId;
		bool hasValue = activeDragSessionId.HasValue;
		bool flag = PresentedSessionId != activeDragSessionId;
		if (flag || LockedNavigationHandle.IsNavigationMousePositionDragging() != hasValue)
		{
			LockedNavigationHandle.NotifyNavigationMousePositionDragState(hasValue);
			if (UiNavigationViewManager.Instance.GetCurrentViewHandle() == LockedNavigationHandle)
			{
				LockedNavigationHandle.SetGamepadMouseTrigger(hasValue);
			}
		}
		if (flag)
		{
			Host.SetGamepadDragging(hasValue);
		}
		PresentedSessionId = activeDragSessionId;
	}
}
