namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRemoveFlowInteractOptionT
{
	public IFlowIndexT Flow { get; set; }

	public int EntityId { get; set; }

	public string InteractToken { get; set; }

	public IRemoveFlowInteractOptionT()
	{
		Flow = null;
		EntityId = 0;
		InteractToken = null;
	}
}
