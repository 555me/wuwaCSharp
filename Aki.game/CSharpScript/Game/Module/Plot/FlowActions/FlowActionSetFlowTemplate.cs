using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionSetFlowTemplate : FlowActionBase
{
	protected override void OnExecute()
	{
		if (PlotModel.Instance.PlotConfig.PlotLevel != EPlotLevel.LevelC)
		{
			FinishExecute(isSuccess: true);
			return;
		}
		PlotModel instance = PlotModel.Instance;
		ActionParams val = ActionInfo.Params;
		instance.SetPlotTemplate((SetFlowTemplate)(object)((val is SetFlowTemplate) ? val : null), () =>
		{
			FinishExecute(isSuccess: true);
		});
	}

	protected override void OnBackgroundExecute()
	{
		OnExecute();
	}
}
