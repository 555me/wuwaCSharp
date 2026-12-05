using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionHideByRangeInFlow : FlowActionBase
{
	protected override void OnExecute()
	{
		ActionParams val = ActionInfo.Params;
		HideByRangeInFlow param = (HideByRangeInFlow)(object)((val is HideByRangeInFlow) ? val : null);
		PlotModel.Instance.PlotCleanRange.Open(param);
	}

	protected override void OnBackgroundExecute()
	{
	}
}
