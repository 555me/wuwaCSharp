namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionShowAllHidedGroupInFlow : FlowActionBase
{
	protected override void OnExecute()
	{
		PlotModel.Instance.PlotCleanRange.Close();
	}

	protected override void OnBackgroundExecute()
	{
		OnExecute();
	}
}
