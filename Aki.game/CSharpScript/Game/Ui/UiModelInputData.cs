using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class UiModelInputData : IUiModelInputData
{
	public UUIDraggableComponent DragComponent { get; set; }

	public UiModelBase ModelBase { get; set; }
}
