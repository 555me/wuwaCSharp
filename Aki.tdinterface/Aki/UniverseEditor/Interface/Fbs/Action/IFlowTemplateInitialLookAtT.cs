namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowTemplateInitialLookAtT
{
	public int ActorIndex { get; set; }

	public TActorLookAtDataUnion Target { get; set; }

	public IFlowTemplateInitialLookAtT()
	{
		ActorIndex = 0;
		Target = null;
	}
}
