using CSharpScript.Game.Module.Plot.Sequence;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionOpenSystemBoard : FlowActionLevelAsyncAction
{
	private const string EnableSkipReason = "OpenSystemBoard";

	protected override void OnExecute()
	{
		if (SequenceModel.Instance.IsPlaying)
		{
			PlotController.Instance.PlotViewManager.EnableSkipPlotByReason(enable: false, "OpenSystemBoard");
		}
		base.OnExecute();
	}

	protected override void OnBackgroundExecute()
	{
		FinishExecute(isSuccess: true);
	}

	protected override void OnActionFinish(bool result)
	{
		if (SequenceModel.Instance.IsPlaying)
		{
			PlotController.Instance.PlotViewManager.EnableSkipPlotByReason(enable: true, "OpenSystemBoard");
		}
		FinishExecute(isSuccess: true);
	}
}
