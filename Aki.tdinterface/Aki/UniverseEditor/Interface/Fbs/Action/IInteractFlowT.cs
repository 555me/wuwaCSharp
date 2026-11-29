namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInteractFlowT
{
	public EInteractOption Type { get; set; }

	public IPlayFlowT Flow { get; set; }

	public IInteractFlowT()
	{
		Type = EInteractOption.Flow;
		Flow = null;
	}
}
