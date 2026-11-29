namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDragInteractPointInteractionT
{
	public EInteractPointInteractionType Type { get; set; }

	public int DragItemTag { get; set; }

	public float CheckDistance { get; set; }

	public byte NullMask { get; set; }

	public IDragInteractPointInteractionT()
	{
		Type = EInteractPointInteractionType.Drag;
		DragItemTag = 0;
		CheckDistance = 0f;
		NullMask = 0;
	}
}
