using UnrealEngine;

namespace CSharpScript.Game.InputSetting;

public interface ITouchUiEditItem
{
	ITouchUiEditData? Data { get; }

	UUIItem RootItem { get; }

	void SetData(ITouchUiEditData? data);

	void SetOffset(float offsetX, float offsetY);

	void SetScale(float scale);

	void SetAlpha(float alpha);

	void SetHierarchyIndex(int index);

	void OnViewDestroy();

	void OnDrag(ULGUIPointerEventData? eventData);

	void OnDragBegin(ULGUIPointerEventData? eventData);

	void OnDragEnd(ULGUIPointerEventData? eventData);

	void OnButtonPress(ULGUIPointerEventData? eventData);

	void OnButtonRelease(ULGUIPointerEventData? eventData);

	void OnExtendToggleStateChanged(EToggleState state);

	bool OnCheckCanExecuteChange();

	bool IsEdited();
}
