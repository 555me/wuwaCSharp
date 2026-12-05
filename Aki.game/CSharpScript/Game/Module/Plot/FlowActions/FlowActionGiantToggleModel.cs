using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Giant;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionGiantToggleModel : FlowActionBase
{
	protected override void OnExecute()
	{
		ActionParams val = ActionInfo.Params;
		GiantToggleModel val2 = (GiantToggleModel)(object)((val is GiantToggleModel) ? val : null);
		if (val2 == null)
		{
			FinishExecute(isSuccess: false);
			return;
		}
		GiantController.Instance.SetBodyVisible(val2.IsEnabled);
		FinishExecute(isSuccess: true);
	}

	protected override void OnBackgroundExecute()
	{
		ActionParams val = ActionInfo.Params;
		GiantToggleModel val2 = (GiantToggleModel)(object)((val is GiantToggleModel) ? val : null);
		if (val2 == null)
		{
			FinishExecute(isSuccess: true);
			return;
		}
		GiantController.Instance.SetBodyVisible(val2.IsEnabled);
		FinishExecute(isSuccess: true);
	}
}
