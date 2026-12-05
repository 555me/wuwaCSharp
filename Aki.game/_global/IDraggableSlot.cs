using UnrealEngine;

public interface IDraggableSlot
{
	int? GetConfigId();

	int GetPlayerId();

	UUIItem GetRootItem();

	void RefreshLockItemState(bool isDrag);

	void ShowOtherItemUpState();

	void EndShowDragItem();

	void MouseCancelDrag();

	void GamePadPress();

	void GamePadRelease();

	void GamePadUp(bool isCancel = false);

	void Reset();
}
