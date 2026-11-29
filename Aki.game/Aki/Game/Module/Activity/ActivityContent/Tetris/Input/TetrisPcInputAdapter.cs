using CSharpScript.Game;
using CSharpScript.Game.InputSetting;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.Input;

internal sealed class TetrisPcInputAdapter : TetrisNativeInputAdapter
{
	private long DragSessionId;

	private bool PrevLeftMouseDown;

	public override EInputControllerMainType InputMode => (EInputControllerMainType)1;

	public TetrisPcInputAdapter(ITetrisDragHost host)
		: base(host)
	{
	}

	public override void Stop()
	{
		ResetSession();
		base.Stop();
	}

	public override void OnDragCancelled()
	{
		ResetSession();
	}

	public override long OnBeginDrag(in TetrisPointerSnapshot pointer, BlockInstance? shape)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!IsStarted || pointer.InputMode != InputMode || Host.ActiveDragSessionId.HasValue)
		{
			return 0L;
		}
		if ((int)pointer.MouseButtonType != 0)
		{
			return 0L;
		}
		if (!TryGetPointerState(out var isLeftDown, out var _, out var _))
		{
			return 0L;
		}
		if (!isLeftDown)
		{
			return 0L;
		}
		long num = base.OnBeginDrag(in pointer, shape);
		if (num != 0L)
		{
			ResetSession();
			DragSessionId = num;
			PrevLeftMouseDown = true;
		}
		return num;
	}

	public override bool OnDrag(long sessionId, in TetrisPointerSnapshot pointer)
	{
		if (!MatchesSession(sessionId, in pointer))
		{
			return false;
		}
		if (!TryGetPointerState(out var isLeftDown, out var _, out var reason))
		{
			CancelSession(reason);
			return false;
		}
		if (isLeftDown)
		{
			return base.OnDrag(sessionId, in pointer);
		}
		return false;
	}

	public override bool OnEndDrag(long sessionId, in TetrisPointerSnapshot pointer)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (!MatchesSession(sessionId, in pointer))
		{
			return false;
		}
		if ((int)pointer.MouseButtonType != 0)
		{
			return false;
		}
		if (!TryGetPointerState(out var isLeftDown, out var pointerPosition, out var reason))
		{
			CancelSession(reason);
			return false;
		}
		if (isLeftDown)
		{
			return false;
		}
		ETetrisDragCompleteResult eTetrisDragCompleteResult = CompleteSession(pointerPosition);
		bool flag = ((eTetrisDragCompleteResult == ETetrisDragCompleteResult.Ignored || eTetrisDragCompleteResult == ETetrisDragCompleteResult.OutsideBoard) ? true : false);
		return !flag;
	}

	public override void OnTick(float delta)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (!IsStarted || DragSessionId == 0L)
		{
			return;
		}
		if (Host.ActiveDragSessionId != DragSessionId)
		{
			ResetSession();
			return;
		}
		if (!TryGetPointerState(out var isLeftDown, out var pointerPosition, out var reason))
		{
			CancelSession(reason);
			return;
		}
		bool flag = PrevLeftMouseDown && !isLeftDown;
		PrevLeftMouseDown = isLeftDown;
		if (!Host.UpdateDrag(DragSessionId, pointerPosition))
		{
			ResetSession();
		}
		else if (flag || !isLeftDown)
		{
			CompleteSession(pointerPosition);
		}
	}

	private bool MatchesSession(long sessionId, in TetrisPointerSnapshot pointer)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (IsStarted && sessionId != 0L && DragSessionId == sessionId && pointer.InputMode == InputMode)
		{
			return Host.MatchesNativeDrag(sessionId, in pointer);
		}
		return false;
	}

	private static bool TryGetPointerState(out bool isLeftDown, out FVector pointerPosition, out ETetrisDragCancelReason reason)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		isLeftDown = false;
		pointerPosition = default;
		reason = ETetrisDragCancelReason.MissingPointerPosition;
		if (Application.Instance.GetWindowActivationState() == false)
		{
			reason = ETetrisDragCancelReason.ApplicationInactive;
			return false;
		}
		APlayerController playerController = Global.PlayerController;
		if (playerController == null || !((UnrealObject)playerController).IsValid())
		{
			reason = ETetrisDragCancelReason.InputControllerUnavailable;
			return false;
		}
		isLeftDown = playerController.IsInputKeyDown(new FKey
		{
			KeyName = new FName((string)EKey.LeftMouseButton)
		});
		float num = 0f;
		float num2 = 0f;
		if (!playerController.GetMousePosition(ref num, ref num2))
		{
			return false;
		}
		pointerPosition = new FVector(num, num2, 0f);
		if (!float.IsFinite(pointerPosition.X) || !float.IsFinite(pointerPosition.Y))
		{
			reason = ETetrisDragCancelReason.InvalidPointerPosition;
			return false;
		}
		return true;
	}

	private ETetrisDragCompleteResult CompleteSession(FVector pointerPosition)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		long dragSessionId = DragSessionId;
		ResetSession();
		return Host.CompleteDrag(dragSessionId, pointerPosition);
	}

	private void CancelSession(ETetrisDragCancelReason reason)
	{
		long dragSessionId = DragSessionId;
		ResetSession();
		Host.CancelDrag(reason, dragSessionId);
	}

	private void ResetSession()
	{
		DragSessionId = 0L;
		PrevLeftMouseDown = false;
	}
}
