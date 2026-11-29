using UnrealEngine;

namespace CSharpScript.Game.Ui;

public interface IUiModelInputData
{
	UUIDraggableComponent DragComponent { get; set; }

	UiModelBase ModelBase { get; set; }
}
