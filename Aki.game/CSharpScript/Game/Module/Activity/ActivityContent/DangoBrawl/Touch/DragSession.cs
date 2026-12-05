using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Touch;

internal class DragSession
{
	public readonly IDragSourceAdapter Adapter;

	public readonly IDragVisual Visual;

	public readonly IDangoBrawlDraggableView? SourceView;

	public FVector LastPointerPos;

	public DragSession(IDragSourceAdapter adapter, IDragVisual visual, IDangoBrawlDraggableView? sourceView = null)
	{
		Adapter = adapter;
		Visual = visual;
		SourceView = sourceView;
	}
}
