using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.AutoPilot;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventStopMotorCruise : LevelEventBase
{
	public LevelEventStopMotorCruise(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		AutoPilotController.Instance.ExitAutoPilot("LevelEvent");
		FinishExecute(value: true);
	}

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		FinishExecute(value: true);
	}
}
