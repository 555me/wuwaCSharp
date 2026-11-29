namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Interaction;

public class InteractionPayload
{
	public IDragSourceAdapter Adapter;

	public IDragVisual Visual;

	public IDangoBrawlDraggableView? SourceView;

	public ItemSucAnchor? LastSucAnchor;

	public DragTarget? LastTarget;
}
