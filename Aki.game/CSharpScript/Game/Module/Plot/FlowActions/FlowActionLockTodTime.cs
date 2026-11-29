using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionLockTodTime : FlowActionBase
{
	protected override void OnExecute()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		ActionParams val = ActionInfo.Params;
		SetTimeLockState val2 = (SetTimeLockState)(object)((val is SetTimeLockState) ? val : null);
		if (val2 == null)
		{
			FinishExecute(isSuccess: false);
			return;
		}
		ELockState lockState = val2.LockState;
		if ((int)lockState != 0)
		{
			if ((int)lockState == 1)
			{
				PlotModel.Instance.PlotTimeOfDay.ResumeTime();
			}
		}
		else
		{
			PlotModel.Instance.PlotTimeOfDay.PauseTime();
		}
	}

	protected override void OnBackgroundExecute()
	{
		OnExecute();
		FinishExecute(isSuccess: true);
	}
}
