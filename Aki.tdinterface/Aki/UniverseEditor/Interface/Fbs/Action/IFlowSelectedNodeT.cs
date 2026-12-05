namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowSelectedNodeT
{
	public int FlowId { get; set; }

	public int StateId { get; set; }

	public byte NullMask { get; set; }

	public IFlowSelectedNodeT()
	{
		FlowId = 0;
		StateId = 0;
		NullMask = 0;
	}
}
