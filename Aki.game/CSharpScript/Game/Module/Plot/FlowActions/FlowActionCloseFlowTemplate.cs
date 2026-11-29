using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionCloseFlowTemplate : FlowActionBase
{
	protected override void OnExecute()
	{
		if (PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelD)
		{
			PlotModel.Instance.EndLevelDMouthBinding();
			FinishExecute(isSuccess: true);
			return;
		}
		if (PlotModel.Instance.PlotConfig.PlotLevel != EPlotLevel.LevelC)
		{
			FinishExecute(isSuccess: true);
			return;
		}
		PlotModel instance = PlotModel.Instance;
		ActionParams val = ActionInfo.Params;
		instance.EndPlotTemplate((CloseFlowTemplate)(object)((val is CloseFlowTemplate) ? val : null), () =>
		{
			FinishExecute(isSuccess: true);
		});
	}

	protected override void OnBackgroundExecute()
	{
		OnExecute();
	}
}
