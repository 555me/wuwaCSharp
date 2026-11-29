namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowTextConfigT
{
	public string Text { get; set; }

	public string PlotLineKey { get; set; }

	public string StringKey { get; set; }

	public int FlowListId { get; set; }

	public bool IsNoPlotText { get; set; }

	public byte NullMask { get; set; }

	public IFlowTextConfigT()
	{
		Text = null;
		PlotLineKey = null;
		StringKey = null;
		FlowListId = 0;
		IsNoPlotText = false;
		NullMask = 0;
	}
}
