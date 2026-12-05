using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Giant;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventGiantToggleModel : LevelEventBase
{
	public LevelEventGiantToggleModel(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		GiantToggleModel val = (GiantToggleModel)(object)((inParams is GiantToggleModel) ? inParams : null);
		if (val == null)
		{
			FinishExecute(value: false);
			return;
		}
		GiantController.Instance.SetBodyVisible(val.IsEnabled);
		FinishExecute(value: true);
	}
}
