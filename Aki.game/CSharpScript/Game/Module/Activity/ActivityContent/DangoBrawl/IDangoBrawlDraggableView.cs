using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public interface IDangoBrawlDraggableView
{
	int MyUid { get; }

	int MyConfigId { get; }

	EDangoBrawlTemplateType MyType { get; }

	DangoBrawlItemBase? MyItemData { get; }

	UUIItem GetDraggableRootItem();

	void SetDraggableRotation(EDangoBrawlRotate rotate);

	void SetDraggableActive(bool enabled);

	void OnMoving()
	{
	}

	void OnDragSourceBegin()
	{
	}

	void OnDragSourceEnd()
	{
	}
}
