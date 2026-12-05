using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionBeginFlowTemplate : FlowActionBase
{
	protected override void OnExecute()
	{
		EPlotLevel? plotLevel = PlotModel.Instance.PlotConfig.PlotLevel;
		if (plotLevel == EPlotLevel.LevelD)
		{
			ActionParams val = ActionInfo.Params;
			BeginFlowTemplate val2 = (BeginFlowTemplate)(object)((val is BeginFlowTemplate) ? val : null);
			PlotModel.Instance.StartLevelDMouthBinding((val2 != null) ? val2.Actors : null);
			FinishExecute(isSuccess: true);
		}
		else if (plotLevel != EPlotLevel.LevelC)
		{
			FinishExecute(isSuccess: true);
		}
		else if (PlotModel.Instance.IsInTemplate())
		{
			FinishExecute(isSuccess: true);
		}
		else
		{
			PlotModel instance = PlotModel.Instance;
			ActionParams val3 = ActionInfo.Params;
			instance.StartPlotTemplate((BeginFlowTemplate)(object)((val3 is BeginFlowTemplate) ? val3 : null), Context, () =>
			{
				FinishExecute(isSuccess: true);
			});
		}
	}

	protected override void OnBackgroundExecute()
	{
		OnExecute();
	}
}
