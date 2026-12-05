namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInteractPointInteractionT
{
	public EInteractPointInteractionType Type { get; set; }

	public IInteractPointInteractionT()
	{
		Type = EInteractPointInteractionType.Drag;
	}
}
