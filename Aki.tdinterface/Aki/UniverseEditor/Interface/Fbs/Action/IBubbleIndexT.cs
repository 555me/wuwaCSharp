namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBubbleIndexT
{
	public string FlowListName { get; set; }

	public int FlowId { get; set; }

	public int StateId { get; set; }

	public byte NullMask { get; set; }

	public IBubbleIndexT()
	{
		FlowListName = null;
		FlowId = 0;
		StateId = 0;
		NullMask = 0;
	}
}
