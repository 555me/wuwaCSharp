using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionSetTime : FlowActionBase
{
	protected override void OnExecute()
	{
		ActionParams val = ActionInfo.Params;
		AdjustTodTime val2 = (AdjustTodTime)(object)((val is AdjustTodTime) ? val : null);
		double num = TodDayTime.ConvertFromHourMinute(val2.Hour, val2.Min);
		if (!(num < 0.0))
		{
			PlotModel.Instance.PlotTimeOfDay.SetTime((int)num);
		}
	}

	protected override void OnBackgroundExecute()
	{
		OnExecute();
	}
}
