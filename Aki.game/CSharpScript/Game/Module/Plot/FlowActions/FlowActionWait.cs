using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionWait : FlowActionBase
{
	private TimerHandle? TimerId;

	protected override void OnExecute()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		ActionParams val = ActionInfo.Params;
		Wait val2 = (Wait)(object)((val is Wait) ? val : null);
		TimerId = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float id) =>
		{
			TimerId = null;
			FinishExecute(isSuccess: true);
		}), val2.Time * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
	}

	protected override void OnInterruptExecute()
	{
		if (TimerSystem.GameplayTimeInstance.Has(TimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerId);
		}
		FinishExecute(isSuccess: true);
	}
}
