using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventTriggerSystemRandomPlot : LevelEventBase
{
	public LevelEventTriggerSystemRandomPlot(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		TriggerSystemRandomPlot val = (TriggerSystemRandomPlot)(object)((inParams is TriggerSystemRandomPlot) ? inParams : null);
		RandomPlotController.Instance.PlayRandomPlot(val.Id);
	}
}
