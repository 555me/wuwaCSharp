using System;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.Input;

internal sealed class TetrisInputController
{
	private readonly ITetrisDragHost Host;

	private readonly Func<UiNavigationViewHandle?> GetNavigationHandle;

	private readonly TetrisPcInputAdapter PcAdapter;

	private readonly TetrisGamepadInputAdapter GamepadAdapter;

	private readonly TetrisTouchInputAdapter TouchAdapter;

	private ITetrisInputAdapter? ActiveAdapter;

	private bool IsStarted;

	private bool IsRouteEnabled;

	private bool IsChangingInput;

	private bool IsApplicationActive = true;

	private EInputControllerMainType InputMode;

	private UiNavigationViewHandle? NavigationHandle;

	private long NativeDragSessionId;

	private TetrisPointerSnapshot NativeDragOrigin;

	public bool CanRouteInput => RefreshInputState();

	public TetrisInputController(int viewId, ITetrisDragHost host, Func<UiNavigationViewHandle?> getNavigationHandle)
	{
		Host = host;
		GetNavigationHandle = getNavigationHandle;
		PcAdapter = new TetrisPcInputAdapter(host);
		TouchAdapter = new TetrisTouchInputAdapter(host, viewId);
		GamepadAdapter = new TetrisGamepadInputAdapter(host, getNavigationHandle, CanRouteGamepadInput);
	}

	public void Start()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (!IsStarted)
		{
			IsStarted = true;
			IsApplicationActive = Application.Instance.GetWindowActivationState() != false;
			InputMode = Info.Instance.InputControllerMainType;
			Application.Instance.AddWindowActivationHandler((Action<bool>)OnWindowActivationChanged);
			Application.Instance.AddApplicationHandler((EApplicationLifetimeDelegate)0, (Action)OnApplicationInactive);
			Application.Instance.AddApplicationHandler((EApplicationLifetimeDelegate)2, (Action)OnApplicationInactive);
			Application.Instance.AddApplicationHandler((EApplicationLifetimeDelegate)1, (Action)OnApplicationActive);
			Application.Instance.AddApplicationHandler((EApplicationLifetimeDelegate)3, (Action)OnApplicationActive);
			EventSystem.Instance.Add(EEventName.OnMotorMusicSortDragCancel, (Action)OnCancelInput);
			RefreshInputState();
		}
	}

	public void Stop(ETetrisDragCancelReason reason)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (IsStarted)
		{
			IsStarted = false;
			SuspendInput(reason);
			Application.Instance.RemoveWindowActivationHandler((Action<bool>)OnWindowActivationChanged);
			Application.Instance.RemoveApplicationHandler((EApplicationLifetimeDelegate)0, (Action)OnApplicationInactive);
			Application.Instance.RemoveApplicationHandler((EApplicationLifetimeDelegate)2, (Action)OnApplicationInactive);
			Application.Instance.RemoveApplicationHandler((EApplicationLifetimeDelegate)1, (Action)OnApplicationActive);
			Application.Instance.RemoveApplicationHandler((EApplicationLifetimeDelegate)3, (Action)OnApplicationActive);
			EventSystem.Instance.Remove(EEventName.OnMotorMusicSortDragCancel, (Action)OnCancelInput);
			InputMode = (EInputControllerMainType)0;
			NavigationHandle = null;
		}
	}

	public void OnInputControllerMainTypeChange(EInputControllerMainType inputMode)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (IsStarted && InputMode != inputMode)
		{
			SuspendInput(ETetrisDragCancelReason.InputModeChanged);
			InputMode = inputMode;
			NavigationHandle = null;
		}
	}

	public void OnTick(float delta)
	{
		if (RefreshInputState())
		{
			ActiveAdapter?.OnTick(delta);
		}
		ClearInactiveDragRoute();
	}

	public long OnBeginDrag(TetrisPointerSnapshot pointer, BlockInstance? shape)
	{
		if (!CanRoutePointer(in pointer) || Host.ActiveDragSessionId.HasValue)
		{
			return 0L;
		}
		long num = ActiveAdapter.OnBeginDrag(in pointer, shape);
		CaptureDragRoute(num, in pointer);
		return num;
	}

	public bool OnDrag(long sessionId, TetrisPointerSnapshot pointer)
	{
		if (!CanRoutePointer(in pointer) || !MatchesDragRoute(sessionId, in pointer))
		{
			return false;
		}
		bool result = ActiveAdapter.OnDrag(sessionId, in pointer);
		ClearInactiveDragRoute();
		return result;
	}

	public bool OnEndDrag(long sessionId, TetrisPointerSnapshot pointer)
	{
		if (!CanRoutePointer(in pointer) || !MatchesDragRoute(sessionId, in pointer))
		{
			return false;
		}
		bool result = ActiveAdapter.OnEndDrag(sessionId, in pointer);
		ClearInactiveDragRoute();
		return result;
	}

	public bool OnCancelDrag(long sessionId, ETetrisDragCancelReason reason)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		if (!IsStarted || Host.ActiveDragSessionId != sessionId || (reason == ETetrisDragCancelReason.MissingPointerPosition && (int)InputMode == 2))
		{
			return false;
		}
		CancelDrag(reason);
		return true;
	}

	public void OnPointerDown(TetrisPointerSnapshot pointer, BlockInstance? shape)
	{
		if (!CanRoutePointer(in pointer))
		{
			return;
		}
		long? activeDragSessionId = Host.ActiveDragSessionId;
		if (activeDragSessionId.HasValue)
		{
			long valueOrDefault = activeDragSessionId.GetValueOrDefault();
			if (!MatchesDragRoute(valueOrDefault, in pointer))
			{
				return;
			}
		}
		ActiveAdapter.OnPointerDown(in pointer, shape);
		if (!activeDragSessionId.HasValue)
		{
			long? activeDragSessionId2 = Host.ActiveDragSessionId;
			if (activeDragSessionId2.HasValue)
			{
				long valueOrDefault2 = activeDragSessionId2.GetValueOrDefault();
				CaptureDragRoute(valueOrDefault2, in pointer);
			}
		}
		ClearInactiveDragRoute();
	}

	public void OnPointerUp(TetrisPointerSnapshot pointer)
	{
		if (CanRoutePointer(in pointer) && MatchesDragRoute(NativeDragSessionId, in pointer))
		{
			ActiveAdapter.OnPointerUp(in pointer);
			ClearInactiveDragRoute();
		}
	}

	public void OnPickShape(int handIndex)
	{
		if (RefreshInputState())
		{
			ActiveAdapter?.OnPickShape(handIndex);
		}
		ClearInactiveDragRoute();
	}

	public void CancelDrag(ETetrisDragCancelReason reason)
	{
		if (IsChangingInput)
		{
			return;
		}
		bool isRouteEnabled = IsRouteEnabled;
		IsChangingInput = true;
		try
		{
			IsRouteEnabled = false;
			NativeDragSessionId = 0L;
			NativeDragOrigin = default;
			ActiveAdapter?.OnDragCancelled();
			Host.CancelDrag(reason);
			ResetNavigationDrag();
			IsRouteEnabled = isRouteEnabled && IsStarted && ActiveAdapter != null;
		}
		finally
		{
			IsChangingInput = false;
		}
	}

	private bool RefreshInputState()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected I4, but got Unknown
		if (!IsStarted || IsChangingInput)
		{
			return false;
		}
		if (InputMode != Info.Instance.InputControllerMainType)
		{
			OnInputControllerMainTypeChange(Info.Instance.InputControllerMainType);
		}
		ClearInactiveDragRoute();
		bool flag = IsApplicationActive && Application.Instance.GetWindowActivationState() != false;
		if ((int)InputMode == 0 || !flag || !Host.CanHandleDragInput)
		{
			if (ActiveAdapter != null || Host.ActiveDragSessionId.HasValue)
			{
				SuspendInput(flag ? ETetrisDragCancelReason.InputOwnershipLost : ETetrisDragCancelReason.ApplicationInactive);
			}
			return false;
		}
		UiNavigationViewHandle uiNavigationViewHandle = GetNavigationHandle();
		if (!IsInputReady(uiNavigationViewHandle))
		{
			if (ActiveAdapter != null || Host.ActiveDragSessionId.HasValue)
			{
				SuspendInput(ETetrisDragCancelReason.InputOwnershipLost);
			}
			return false;
		}
		if (ActiveAdapter != null && (ActiveAdapter.InputMode != InputMode || NavigationHandle != uiNavigationViewHandle))
		{
			SuspendInput(ETetrisDragCancelReason.InputOwnershipLost);
		}
		if (ActiveAdapter == null)
		{
			NavigationHandle = uiNavigationViewHandle;
			EInputControllerMainType inputMode = InputMode;
			ActiveAdapter = (inputMode - 1) switch
			{
				0 => (ITetrisInputAdapter?)PcAdapter, 
				1 => GamepadAdapter, 
				2 => TouchAdapter, 
				_ => null, 
			};
			if (ActiveAdapter == null)
			{
				return false;
			}
			ActiveAdapter.Start();
			IsRouteEnabled = true;
		}
		return IsRouteEnabled;
	}

	private bool IsInputReady(UiNavigationViewHandle? navigationHandle)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		TsLguiEventSystemActor lguiEventSystemActor = LguiEventSystemManager.Instance.LguiEventSystemActor;
		if (lguiEventSystemActor == null || !((UnrealObject)lguiEventSystemActor).IsValid())
		{
			return false;
		}
		if ((int)InputMode == 3)
		{
			return true;
		}
		ULGUIPointerEventData pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0);
		if (pointerEventData == null || navigationHandle == null)
		{
			return false;
		}
		if ((int)InputMode != 2)
		{
			return (int)pointerEventData.inputType == 0;
		}
		if (navigationHandle.HasGamepadControlMouse())
		{
			return (int)pointerEventData.inputType == 1;
		}
		return false;
	}

	private bool CanRoutePointer(in TetrisPointerSnapshot pointer)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected I4, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		bool flag = RefreshInputState() && pointer.InputMode == InputMode;
		if (flag)
		{
			EInputControllerMainType inputMode = InputMode;
			flag = (inputMode - 1) switch
			{
				0 => (int)pointer.PointerInputType == 0, 
				1 => (int)pointer.PointerInputType == 1, 
				2 => true, 
				_ => false, 
			};
		}
		return flag;
	}

	private bool CanRouteGamepadInput()
	{
		if (RefreshInputState())
		{
			return ActiveAdapter == GamepadAdapter;
		}
		return false;
	}

	private bool MatchesDragRoute(long sessionId, in TetrisPointerSnapshot pointer)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (sessionId != 0L && NativeDragSessionId == sessionId && Host.ActiveDragSessionId == sessionId && NativeDragOrigin.InputMode == pointer.InputMode && NativeDragOrigin.PointerId == pointer.PointerId && NativeDragOrigin.SourceId == pointer.SourceId)
		{
			return NativeDragOrigin.SourceIndex == pointer.SourceIndex;
		}
		return false;
	}

	private void CaptureDragRoute(long sessionId, in TetrisPointerSnapshot pointer)
	{
		if (sessionId != 0L && Host.ActiveDragSessionId == sessionId)
		{
			NativeDragSessionId = sessionId;
			NativeDragOrigin = pointer;
		}
	}

	private void ClearInactiveDragRoute()
	{
		if (NativeDragSessionId != 0L && Host.ActiveDragSessionId != NativeDragSessionId)
		{
			NativeDragSessionId = 0L;
			NativeDragOrigin = default;
			ResetNavigationDrag();
		}
	}

	private void SuspendInput(ETetrisDragCancelReason reason)
	{
		if (IsChangingInput)
		{
			return;
		}
		IsChangingInput = true;
		try
		{
			IsRouteEnabled = false;
			NativeDragSessionId = 0L;
			NativeDragOrigin = default;
			ActiveAdapter?.OnDragCancelled();
			Host.CancelDrag(reason);
			ITetrisInputAdapter? activeAdapter = ActiveAdapter;
			ActiveAdapter = null;
			activeAdapter?.Stop();
			ResetNavigationDrag();
		}
		finally
		{
			IsChangingInput = false;
		}
	}

	private void ResetNavigationDrag()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)InputMode != 2)
		{
			return;
		}
		UiNavigationViewHandle navigationHandle = NavigationHandle;
		if (navigationHandle == null)
		{
			return;
		}
		TsUiNavigationPanelConfig? mainPanel = navigationHandle.MainPanel;
		if (mainPanel == null || !((UnrealObject)mainPanel).IsValid() || navigationHandle.MainPanel.ViewHandle != navigationHandle)
		{
			return;
		}
		navigationHandle.NotifyNavigationMousePositionDragState(state: false);
		if (UiNavigationViewManager.Instance.GetCurrentViewHandle() == navigationHandle)
		{
			navigationHandle.SetGamepadMouseTrigger(isPress: false);
			TsLguiEventSystemActor lguiEventSystemActor = LguiEventSystemManager.Instance.LguiEventSystemActor;
			if (lguiEventSystemActor != null && ((UnrealObject)lguiEventSystemActor).IsValid())
			{
				lguiEventSystemActor.SimulationPointerTrigger(0, isPress: false);
			}
		}
	}

	private void OnCancelInput()
	{
		if (CanRouteInput)
		{
			CancelDrag(ETetrisDragCancelReason.Explicit);
		}
	}

	private void OnWindowActivationChanged(bool isActive)
	{
		IsApplicationActive = isActive;
		if (!isActive)
		{
			SuspendInput(ETetrisDragCancelReason.ApplicationInactive);
		}
	}

	private void OnApplicationInactive()
	{
		IsApplicationActive = false;
		SuspendInput(ETetrisDragCancelReason.ApplicationInactive);
	}

	private void OnApplicationActive()
	{
		IsApplicationActive = true;
	}
}
