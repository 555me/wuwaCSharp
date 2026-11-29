namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICheckFlowLookAtConfigT
{
	public IPlayFlowT Flow { get; set; }

	public TCheckFlowLookAtTargetUnion Target { get; set; }

	public IEntityLookAtPerformT EntityLookAtPerform { get; set; }

	public ICheckFlowLookAtConfigT()
	{
		Flow = null;
		Target = null;
		EntityLookAtPerform = null;
	}
}
