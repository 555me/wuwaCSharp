namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBubbleDataT
{
	public IBubbleIndexT FlowIndex { get; set; }

	public int WaitTime { get; set; }

	public IBubbleDataT()
	{
		FlowIndex = null;
		WaitTime = 0;
	}
}
