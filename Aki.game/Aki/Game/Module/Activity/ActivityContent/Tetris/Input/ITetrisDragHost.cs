using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.Input;

internal interface ITetrisDragHost
{
	long? ActiveDragSessionId { get; }

	int CurrentDragHandIndex { get; }

	bool CanHandleDragInput { get; }

	bool MatchesNativeDrag(long sessionId, in TetrisPointerSnapshot pointer);

	bool TryGetHitHandPointer(out TetrisPointerSnapshot pointer, out BlockInstance? shape);

	bool TryGetHandPointer(int handIndex, out TetrisPointerSnapshot pointer, out BlockInstance? shape);

	void SetGamepadDragging(bool isDragging);

	bool TryBeginDrag(in TetrisPointerSnapshot pointer, BlockInstance? shape, out long sessionId);

	bool UpdateDrag(long sessionId, FVector pointerPosition);

	ETetrisDragCompleteResult CompleteDrag(long sessionId, FVector pointerPosition);

	bool CancelDrag(ETetrisDragCancelReason reason, long? expectedSessionId = null);

	bool TryReplaceDragShape(long sessionId, int handIndex);
}
