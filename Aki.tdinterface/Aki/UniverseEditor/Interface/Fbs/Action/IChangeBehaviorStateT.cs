namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeBehaviorStateT
{
	public int StateId { get; set; }

	public bool IsInstant { get; set; }

	public IChangeBehaviorStateT()
	{
		StateId = 0;
		IsInstant = false;
	}
}
